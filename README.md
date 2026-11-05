# ofertownia-notifications

Usługa powiadomień Ofertowni. Wysyła e-maile po zdarzeniach z innych usług i zapisuje wynik każdej
wysyłki w dzienniku.

| Zdarzenie (usługa) | Szablon | Odbiorca | Kolejka w RabbitMQ |
|---|---|---|---|
| `ApplicationSubmitted` (aplikacje) | `application-submitted` | kandydat | `notifications-application-submitted` |
| `OfferExpired` (ogłoszenia) | `offer-expired` | adres kontaktowy pracodawcy | `notifications-offer-expired` |

- Adres kandydata usługa pobiera z usługi kandydatów (`GET /internal/candidates/{id}/contact`) w chwili
  wysyłki. Usługa kandydatów zwraca adres tylko przy aktywnej zgodzie na udział w bieżącej rekrutacji.
  Bez adresu e-mail nie jest wysyłany, a w dzienniku pojawia się wpis `skipped` z powodem `no_consent`.
- Tytuł ogłoszenia, nazwę i adres kontaktowy pracodawcy usługa pobiera z usługi ogłoszeń
  (`GET /internal/offers/{id}`).
- Gdy serwer poczty nie przyjmie wiadomości, wpis w dzienniku ma wynik `failed` i powód `smtp_error`,
  a zdarzenie jest uznane za obsłużone.
- Gdy usługa ogłoszeń albo kandydatów nie odpowie albo zwróci błąd, obsługa zdarzenia kończy się wyjątkiem i MassTransit
  przenosi wiadomość do kolejki z końcówką `_error` (np. `notifications-application-submitted_error`).
- Treść e-maili pochodzi z tabeli `templates`, którą wypełnia migracja. Wartości wstawiane są w miejsca
  `{{nazwa}}` (`TemplateRenderer`).
- Dziennik (`notification_log`) zawiera identyfikatory aplikacji i ogłoszenia, szablon, wynik, powód
  i czas. Nie ma w nim adresów ani treści wiadomości.

Stos: .NET 10, ASP.NET Core (minimal API), PostgreSQL (Dapper, FluentMigrator),
RabbitMQ (MassTransit 8), MailKit.

## Endpointy

| Metoda | Ścieżka | Opis |
|---|---|---|
| GET | `/health` | Stan usługi: 200, gdy baza odpowiada, 503 w przeciwnym razie |
| GET | `/admin/notifications` | 50 ostatnich wpisów dziennika wysyłek, od najnowszego |
| POST | `/admin/notifications/test` | Wiadomość testowa z szablonu na adres `test@example.test`, odpowiedź 202 z wynikiem `sent` albo `failed`; nie trafia do dziennika |

Endpointy `/admin/...` są przeznaczone dla sieci wewnętrznej i nie wymagają nagłówków użytkownika demo.
Błędy mają format `application/problem+json` z polskim tytułem. Szczegóły:
`contracts/provided/openapi.yaml`.

## Struktura

| Katalog | Zawartość |
|---|---|
| `src/Ofertownia.Notifications.Api` | host, `Program.cs`, `Endpoints/` (mapowanie tras), `Handlers/` (logika endpointów) |
| `src/Ofertownia.Notifications` | konsumenci zdarzeń (`Consumers/`), szablony (`Templates/`), wysyłka e-maili (`Email/`), dziennik (`Log/`), klienci innych usług (`Clients/`), ładowanie danych demo (`Seeding/`) |
| `src/Ofertownia.Notifications.Database` | migracje FluentMigrator (`Migrations/`), w tym szablony e-maili |
| `src/Ofertownia.Notifications.Contracts` | DTO żądań i odpowiedzi, kopie klas zdarzeń (`Events/`, przestrzeń nazw `Ofertownia.Events`) |
| `tests/Ofertownia.Notifications.UnitTests` | testy czystej logiki (NUnit) |
| `tests/Ofertownia.Notifications.ApiTests` | testy API i konsumentów: `WebApplicationFactory` + Postgres w Testcontainers |
| `seed/notifications-seed.json` | dane demo dziennika (kopia z `ofertownia-platform`, nie edytujemy ręcznie) |

## Testy

```bash
dotnet test
```

Testy API uruchamiają Postgresa w kontenerze (Testcontainers), więc Docker musi działać. Cały stos
(`compose`) nie jest potrzebny:

- RabbitMQ zastępuje harness testowy MassTransit (`AddMassTransitTestHarness`),
- serwer poczty zastępuje skrzynka testowa `InMemoryEmailSender`,
- usługi ogłoszeń i kandydatów zastępują atrapy HTTP (`StubHttpHandler`, `FakeOffersApi`,
  `FakeCandidatesApi`),
- czas pochodzi z `FakeTimeProvider`.

Wzorcowy test konsumenta: `tests/Ofertownia.Notifications.ApiTests/ApplicationSubmittedConsumerTests.cs`.
Test ustawia odpowiedzi atrap, publikuje zdarzenie (`Harness.Bus.Publish`), czeka na jego obsłużenie
(`Harness.Consumed.Any<ApplicationSubmitted>()`), a potem sprawdza skrzynkę testową (odbiorca, temat)
i wpis w dzienniku.

Szybki test dymny jednego endpointu:

```bash
dotnet test --filter Category=Smoke
```

Obraz Postgresa w testach można zmienić zmienną `OFERTOWNIA_TEST_POSTGRES_IMAGE`
(domyślnie `postgres:17-alpine`).

## Uruchomienie lokalne

Potrzebne są: Postgres z bazą `notifications`, RabbitMQ, serwer poczty (np. Mailpit) oraz usługi ogłoszeń
i kandydatów. Najprościej uruchomić stos z `ofertownia-platform`.

```bash
cp .env.example .env   # uzupełnij hasło
set -a; source .env; set +a
dotnet run --project src/Ofertownia.Notifications.Api
```

Wartość `ConnectionStrings__Database` w `.env` musi być w apostrofach, bo zawiera `;`, a bez nich
`source` potnie ją na osobne polecenia.

Usługa słucha na `http://localhost:5104`. W środowisku Development adresy innych usług to
`http://localhost:5101` (ogłoszenia) i `http://localhost:5103` (kandydaci), a serwer poczty to
`localhost:1025` (Mailpit; podgląd wiadomości w przeglądarce na porcie 8025). Migracje uruchamiają się
przy starcie. Dane demo ładują się tylko do pustej bazy i tylko po włączeniu:

```bash
Seed__Enabled=true Seed__DataDay=$(date -u +%F) dotnet run --project src/Ofertownia.Notifications.Api
```

Sprawdzenie szablonu i połączenia z serwerem poczty:

```bash
curl -X POST http://localhost:5104/admin/notifications/test \
  -H 'Content-Type: application/json' -d '{"template":"offer-expired"}'
```

Zdarzenia wymagają RabbitMQ (`RabbitMq__Host`, `RabbitMq__Username`, `RabbitMq__Password`).
Bez brokera usługa startuje, a `/health` zwraca 200; MassTransit łączy się z brokerem w tle.

## Konfiguracja

| Klucz (zmienna środowiskowa) | Znaczenie | Domyślnie |
|---|---|---|
| `ConnectionStrings__Database` | połączenie z Postgresem (Npgsql) | brak, wymagane |
| `RabbitMq__Host`, `RabbitMq__Username`, `RabbitMq__Password` | broker | `localhost`, `guest`, `guest` |
| `Services__Offers` | adres usługi ogłoszeń | brak, wymagane (Development: `http://localhost:5101`) |
| `Services__Candidates` | adres usługi kandydatów | brak, wymagane (Development: `http://localhost:5103`) |
| `Smtp__Host`, `Smtp__Port` | serwer poczty, bez szyfrowania i logowania | `localhost`, `1025` |
| `Seed__Enabled` | ładowanie danych demo do pustej bazy przy starcie | `false` |
| `Seed__DataDay` | dzień D (`yyyy-MM-dd`), względem którego liczone są daty w danych demo | brak, wymagane przy `Seed__Enabled=true` |
| `Seed__Path` | katalog z `notifications-seed.json` względem katalogu aplikacji | `seed` |
| `ASPNETCORE_HTTP_PORTS` | port HTTP w kontenerze | `8080` |

E-maile wychodzą z adresu `powiadomienia@ofertownia.example.test`. Zapytania do innych usług mają limit
czasu 5 s.

## Obraz Dockera

```bash
docker build -t ofertownia-notifications:local .
```

Obraz działa na `mcr.microsoft.com/dotnet/aspnet:10.0-alpine` jako użytkownik `app`, słucha na
porcie 8080 i zawiera katalog `seed/`. Workflow `.github/workflows/images.yml` buduje obraz dla
`linux/amd64` i `linux/arm64` i publikuje go w `ghcr.io/hculap/ofertownia-notifications`.

## Kontrakty

- `contracts/provided/openapi.yaml`: HTTP API tej usługi (OpenAPI 3.1). Usługa nie publikuje zdarzeń.
- `contracts/consumed/applications/events.yaml`: zdarzenie `ApplicationSubmitted`.
- `contracts/consumed/offers/events.yaml`: zdarzenie `OfferExpired`.
- `contracts/consumed/offers/openapi.yaml`: `GET /internal/offers/{id}`.
- `contracts/consumed/candidates/openapi.yaml`: `GET /internal/candidates/{id}/contact`.

Pliki w `contracts/consumed/` są kopiami kontraktów usług, które je udostępniają. Klasy zdarzeń
w `src/Ofertownia.Notifications.Contracts/Events/` mają tę samą przestrzeń nazw i nazwy co u wydawcy,
więc typy wiadomości MassTransit (`urn:message:Ofertownia.Events:<Nazwa>`) się zgadzają.

Mapa usług, zdarzeń i portów: repozytorium `ofertownia-platform`.
