# Dane demo i dzień D

Notatka z 2026-10-27, po pierwszym uruchomieniu obrazu na wspólnym środowisku demo.

- `seed/notifications-seed.json` jest kopią pliku z `ofertownia-platform` (`seed/out/`). Nie poprawiamy go
  ręcznie, tylko kopiujemy nową wersję.
- Plik zawiera wyłącznie wpisy dziennika: 708 wpisów z około 100 dni przed dniem D. Szablony e-maili
  pochodzą z migracji `AddEmailTemplatesMigration`, nie z danych demo.
- Daty w pliku mają postać `D<±dni>T<GG>:<MM>`, czyli dzień D o północy UTC plus przesunięcie. Dzień D
  podajemy przy starcie: `Seed__DataDay=yyyy-MM-dd`. Bez niego, przy `Seed__Enabled=true`, usługa nie
  wystartuje.
- Ładowanie działa tylko wtedy, gdy `notification_log` jest pusta, i odbywa się w jednej transakcji.
  Po restarcie w logu pojawia się `Seed skipped: database not empty`.
- Wpisy z danych demo to sama historia dziennika: w Mailpit nie ma odpowiadających im wiadomości.
