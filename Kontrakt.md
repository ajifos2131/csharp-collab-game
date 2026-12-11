# Podział

A - Julek
B - Sonia
C - Rafał

# nazwy zmiennych

Nazwy trzymamy się z nazewnictwem w C4

## Rola A

### gałęź

`feature/A`

1. Zrobienie clasy w `gra.cs`
2. zrobienie `Start()`
3. zrobienie `czyMoznaIsc()` (odczyt) - sprawdza kierunek, koniec i granicę 1–4.

### Z Brief

`Stan, konstruktor, Start, koszt, ruch i pytanie o ruch	Pola, reset, Idz, CzyMoznaIsc, ZakonczTure w Gra.cs`

 - [x] Stan
 - [x] konstruktor
 - [x] Idz
 - [ ] CzyMoznaIsc
 - [x] ZakonczTure


## Rola B

### gałęź

`feature/B`

1. Wynik operacji, akcje i pytanie o akcje `WynikOperacji.cs; Akcja, CzyMoznaWykonac w Gra.cs`
2. klasa WynikOperacji.cs: `WynikOperacji jest prostą publiczną klasą. Ma właściwości bool CzyUdana { get; } i string Komunikat { get; }. Konstruktor WynikOperacji(bool CzyUdana, string komunikat) ustawia te dwie wartości.`
3. metoda Akcja(string? co) w klasie gra:

   | czynnosc    | sukces gdy:                                          | zmiana przed naliczeniem kosztu              |
   | ----------- | ---------------------------------------------------- | -------------------------------------------- |
   | karta       | Gra trwa; pokój 1; nie ma karty                      | Karta zabrana, wpis                          |
   | bezpiecznik | Gra trwa; pokój 2; brak bezpiecznika; brak zasilania | Bezpiecznik zabrany, wpis                    |
   | napraw      | Gra trwa; pokój 3; jest bezpiecznik; brak zasilania  | Bezpiecznik zużyty, zasilanie włączone, wpis |
   | wyjdz       | Gra trwa; pokój 4; karta i zasilanie                 | Wygrana ustawiona, wpis wyjścia              |

   po zaakceptowaniu czynnosci w metodzie zastososwac `ZakonczTure()`

   w kazdej odmowie zwroc false i krotki powod

   null, pusty i nieznany argument dają false

**Sprawdz:** druga karta, naprawa bez bezpiecznika, wyjście bez karty i ponowne zbieranie bezpiecznika po naprawie.

## Rola C

### gałęź

`feature/C`

1. Odczyty dziennika i nazw
2. konsola; polecenie mozliwe `Odczyty w Gra.cs; Program.cs`
