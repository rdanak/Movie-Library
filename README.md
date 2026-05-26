# Biblioteka Filmów (Movie Library)

Aplikacja webowa zbudowana w architekturze ASP.NET Core MVC, służąca do zarządzania bazą filmów. Projekt łączy lokalną bazę danych z zewnętrznym źródłem informacji (OMDb API) oraz udostępnia własne, zabezpieczone usługi sieciowe REST API.

---

## Główne funkcjonalności

### Dla Użytkownika
* **Katalog filmów:** Przeglądanie bazy z opcją dynamicznego sortowania (po roku wydania oraz ocenie).
* **Autoryzacja:** Rejestracja i logowanie oparte na zaszyfrowanych ciasteczkach z bezpiecznym hashowaniem haseł (SHA256).
* **Moja Watchlista:** Prywatna lista "Do Obejrzenia" dla zalogowanych użytkowników z możliwością swobodnego dodawania i usuwania tytułów.
* **Integracja z OMDb API:** Wyszukiwarka z podpowiedziami na żywo (Autocomplete) generowanymi w tle bez przeładowywania strony.

### Dla Administratora (Role oparte na Claims)
* **Zarządzanie bazą:** Dodawanie, edycja i usuwanie filmów z poziomu przeglądarki (wyróżnione specjalnym tłem aplikacji).
* **Automatyzacja:** Możliwość zautomatyzowanego pobrania szczegółów (rok, ocena) bezpośrednio z serwerów OMDb na podstawie samego tytułu lub ręcznego wpisania danych.

### REST API
* **Niezależny endpoint:** `api/ApiFilms` obsługujący `GET`, `POST`, `PUT`, `DELETE`.
* **Zabezpieczenie:** Dostęp do API wymaga przekazania w nagłówku zapytania indywidualnego klucza `X-Api-Token` (generowanego przy rejestracji).
* **Moduł testowy:** Osobna aplikacja konsolowa w rozwiązaniu służąca do weryfikacji i demonstracji działania interfejsu API.

---

## Wykorzystane technologie

* **Backend:** C#, ASP.NET Core 8 MVC
* **Baza danych:** SQLite, Entity Framework Core (ORM)
* **Frontend:** HTML5, CSS3 (Bootstrap), Razor Pages, JavaScript (Fetch API)
* **Zewnętrzne API:** [OMDb API](https://www.omdbapi.com/)

---

## Instrukcja uruchomienia lokalnego

Aby uruchomić projekt na swoim komputerze, postępuj zgodnie z poniższymi krokami:

### 1. Wymagania wstępne
Upewnij się, że masz zainstalowany:
* [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
* Dowolne IDE (np. VSCode).
* Komputer :|

### 2. Klonowanie repozytorium
```bash
git clone [https://github.com/rdanak/Movie-Library.git](https://github.com/rdanak/Movie-Library.git)
cd Movie-Library
```

> Udanego korzystania!
