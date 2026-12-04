# Próby odbiorowe

Każdą próbę zaczynamy od start. Po sekwencji wpisujemy status. Komendy z tabeli wpisujemy osobno, każdą zatwierdzając Enterem. Oczekiwania odnoszą się do limitu 10.

| Nr | Próba i komendy po start | Oczekiwane | Otrzymane / osoba |
|---|---|---|---|
| 1 | mapa, pomoc, opis, status | 4 pokoje, 1 znacznik przy recepcji; energia 10 | Działa bez błędów |
| 2 | lewo, gora, pusty Enter | Pokój 1, energia 10 | wiadomosc nieznane brak ruchu: Poprawne działanie |
| 3 | prawo | Pokój 2, energia 9 | Poprawne działanie |
| 4 | prawo, prawo, prawo, prawo | Pokój 4, energia 7; ostatni ruch odrzucony | Poprawne działanie |
| 5 | karta, karta | Karta True, energia 9 | Poprawne zabranie karty i wiadomość o braku karty do zabrania |
| 6 | bezpiecznik | Bezpiecznik False, energia 10 | Poprawne działanie |
| 7 | prawo, prawo, napraw | Pokój 3, energia 8, zasilanie False | Poprawne działanie |
| 8 | karta, prawo, prawo, prawo, wyjdz | Brak zasilania; pokój 4, energia 6, koniec False | Poprawne działanie |
| 9 | prawo, bezpiecznik, prawo, napraw, prawo, wyjdz | Brak karty; pokój 4, energia 5, koniec False | Poprawne działanie |
| 10 | karta, prawo, bezpiecznik, prawo, napraw, lewo, bezpiecznik | Energia 4, zasilanie True, bezpiecznik False; nie odradza się | Poprawne działanie |
| 11 | Znajdźcie drogę zwycięską i zapiszcie ją poniżej | Jedna wygrana, bez jednoczesnej przegranej | karta, prawo, bezpiecznik, prawo, napraw, prawo, wyjdz |
| 12 | Pięć razy para prawo, lewo | Pokój 1, energia 0, koniec True, wygrana False | Poprawne działanie |
| 13 | Po próbie 12: prawo, karta, status | Stan nie zmienia się; informacje nadal działają | Poprawne działanie |
| 14 | Po końcu gry: start, status | Pokój 1, energia 10, wszystkie flagi False | Poprawne działanie |
| 15 | Wpisz spacje + PRAWO + spacje | Pokój 2, energia 9; wielkość liter i skrajne spacje nie przeszkadzają | Poprawne działanie |
| 16 | koniec | Aplikacja wraca do terminala | Poprawne działanie |

| ID | Próba — każda komenda osobno | Oczekiwanie |
|---|---|---|
| T2.1 | start, odkrycia, mapa, status | Odkryty tylko pokój 1; 1/4; energia 10; jeden znacznik bieżącej pozycji. | Poprawne działanie
| T2.2 | start, prawo, lewo, prawo, odkrycia, status | Odkryte 1 i 2; 2/4; pokój 2; energia 7. Powroty nie zwiększają liczby różnych pokojów. | Poprawne działanie
| T2.3 | start, prawo, prawo, prawo, odkrycia | 4/4; energia 7. Nazwy i znaczniki zgadzają się z pozycją. | Poprawne działanie
| T2.4 | start, lewo, gora, pusty Enter, odkrycia | 1/4; pokój 1; energia 10. | Poprawne działanie
| T2.5 | start, prawo, odkrycia, mapa, opis, status, odkrycia | Nadal 2/4 i energia 9; żadna informacja nie odkrywa nowego pokoju. | Poprawne działanie
| T2.6 | Po T2.3: start, odkrycia | Ponownie tylko pokój 1; energia 10. | Poprawne działanie
| T2.7 | start; pięć razy para prawo, lewo; prawo, odkrycia, status | Przegrana; pokój 1; energia 0; 2/4. Ruch po końcu nie działa, odczyt działa. | Poprawne działanie
| T2.8 | start, karta, prawo, bezpiecznik, prawo, napraw, prawo, wyjdz, odkrycia | Wygrana; energia 3; 4/4; odkrycia nie zmieniają wyniku. | Poprawne działanie
| T2.9 | Osobny test funkcji: nazwy dla 0 i 5; zliczenie pustej bool[] | Nieznane pomieszczenie dla obu numerów; wynik zliczenia 0; bez odwołania poza tablicę. | Poprawne działanie
| T2.10 | start, polecenie ODKRYCIA ze skrajnymi spacjami | Ten sam odczyt co odkrycia; energia 10. | Poprawne działanie

| ID | Próba | Oczekiwanie |
|---|---|---|
| T3.1 | start, dziennik, odkrycia, status | Brak wpisów; 1/4; energia 10. | Poprawne działanie
| T3.2 | start, karta, karta, lewo, mapa, dziennik | Jeden wpis o udanym zabraniu karty; odmowy i mapa nic nie dopisują; energia 9. | Poprawne działanie
| T3.3 | start, karta, prawo, bezpiecznik, prawo, dziennik | Trzy wpisy: ruch do 2, zabranie bezpiecznika, ruch do 3. Najstarszy wpis o karcie zniknął; energia 6. | Poprawne działanie
| T3.4 | Po T3.3: start, dziennik, odkrycia | Pusto i tylko pokój 1; brak starych wpisów po ponownym dodawaniu. | Poprawne działanie
| T3.5 | start; powtórz parę (prawo, lewo) dokładnie 5 razy; następnie karta, prawo, dziennik, status | Energia 0, przegrana; ostatnie trzy wpisy odpowiadają lewo/prawo/lewo; odmowy po końcu nie zmieniają dziennika. | Poprawne działanie
| T3.6 | start, karta, prawo, bezpiecznik, prawo, napraw, prawo, wyjdz, dziennik | Wygrana, energia 3; trzy ostatnie wpisy: naprawa, ruch do 4, udane wyjście. | Poprawne działanie
| T3.7 | Osobny projekt prób: dwa nowe obiekty a i b; a.Odwiedz(2), a.DodajWpis("A") | a: 2 odkrycia, 1 wpis; b: 1 odkrycie, 0 wpisów. | Poprawne działanie
| T3.8 | Osobny obiekt: DodajWpis(null), DodajWpis(""), DodajWpis("   "), potem DodajWpis("  A  ") | Pierwsze trzy wywołania nic nie zapisują; jeden wpis dokładnie A po ostatnim. | Poprawne działanie
| T3.9 | Osobny obiekt: Odwiedz(0), Odwiedz(5), CzyOdwiedzono(0), PobierzWpis(-1), PobierzWpis(0) | Odkrycia nadal 1; odczyt false, oba odczyty wpisu puste; bez awarii. | Poprawne działanie
| T3.10 | Osobny obiekt: wpisy A, B, C, D, E; odczyt; Reset; wpis X; odczyt | Najpierw C, D, E; potem tylko X, liczba 1; bez starych tekstów. | Poprawne działanie
| T3.11 | start, komenda DZIENNIK ze skrajnymi spacjami, dziennik | Dwa identyczne puste odczyty, energia 10. | Poprawne działanie
| T3.12 | Całe T2.1–T2.10 oraz stare TESTY.md | Te same wyniki odkryć i reguł gry po zmianie struktury. W T2.9 zachowaj próby nazw dla 0 i 5. Próbę pustej tablicy zastąp odczytem LiczbaOdwiedzonych nowego obiektu i po Reset: oba wyniki 1; po dwukrotnym Odwiedz(2) wynik 2. | Poprawne działanie

- Dodatkowo wykonajcie całe dotychczasowe TESTY.md. Nie zastępujcie tych prób tylko nowymi przypadkami.

## Nasza droga zwycięska

…

## Znaleziony błąd

- Wersja/commit: brak
- Kroki od startu: 
- Oczekiwane: spełnione
- Rzeczywiste: spełnione 
- Poprawka i ponowna próba: brak
