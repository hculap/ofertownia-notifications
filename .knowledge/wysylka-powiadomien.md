# Wysyłka powiadomień

Notatka z 2026-10-13, po dodaniu dziennika wysyłek i wiadomości testowej.

- Każde zdarzenie ma własną kolejkę: `notifications-application-submitted` i `notifications-offer-expired`
  (formatter kebab-case z prefiksem `notifications`). Kolejki i ich powiązania z exchange'ami
  `Ofertownia.Events:<Nazwa>` MassTransit tworzy przy starcie usługi.
- Potwierdzenie aplikacji: adres kandydata pobieramy z usługi kandydatów dopiero przy wysyłce. Jeśli
  kandydat wycofał zgodę na udział w rekrutacji, usługa kandydatów zwraca `email: null`; wtedy nic nie
  wysyłamy i zapisujemy wpis `skipped` z powodem `no_consent`.
- `NotificationSender` wypełnia szablon, wysyła e-mail i zapisuje wynik. Błąd serwera poczty (np. wyłączony
  Mailpit) daje wpis `failed` z powodem `smtp_error`, a wiadomość z kolejki jest obsłużona.
- Przy błędzie SMTP logujemy tylko typ wyjątku, bo odpowiedź serwera poczty może zawierać adres odbiorcy.
- Wiadomość testowa (`POST /admin/notifications/test`) idzie na `test@example.test` i nie trafia do
  dziennika. Przydaje się po zmianie treści szablonu albo konfiguracji SMTP.
- W testach API skrzynką jest `InMemoryEmailSender`; `ServerUnavailable = true` udaje niedziałający
  serwer poczty.
