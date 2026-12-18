using System;

Gra gra = new Gra();

while (true)
{
    Console.Write("> ");
    string? wejscie = Console.ReadLine();
    if (wejscie == null)
    {
        Console.WriteLine("Koniec wejscia. Zamykam program.");
        break;
    }

    string polecenie = wejscie.Trim().ToLowerInvariant();
    if (polecenie == "koniec")
    {
        Console.WriteLine("Do zobaczenia!");
        break;
    }
    if (polecenie == "")
    {
        Console.WriteLine("Wpisz polecenie albo pomoc.");
        continue;
    }

    // Rozdzielacz dziala od poczatku, zeby zespoly mogly testowac niezaleznie.
    switch (polecenie)
    {
        case "start": gra.Start(); break;
        case "pomoc": Pomoc(); break;
        case "status": gra.Status(); break;
        case "mapa": gra.Mapa(); break;
        case "opis": gra.Rozejrzyj(); break;
        case "lewo": Console.WriteLine(gra.Idz("lewo").Komunikat); break;
        case "prawo": Console.WriteLine(gra.Idz("prawo").Komunikat); break;
        case "karta": Console.WriteLine(gra.Akcja("karta").Komunikat); break;
        case "bezpiecznik": Console.WriteLine(gra.Akcja("bezpiecznik").Komunikat); break;
        case "napraw": Console.WriteLine(gra.Akcja("napraw").Komunikat); break;
        case "wyjdz": Console.WriteLine(gra.Akcja("wyjdz").Komunikat); break;
        case "odkrycia": gra.PokazOdkrycia();break;
        case "dziennik": gra.PokazDziennik(); break;
        case "mozliwe": gra.mozliwe(); break;
        default: Console.WriteLine("Nieznane polecenie. Wpisz pomoc."); break;
    }
}



void Pomoc()
{
    // TODO A2: wypisz wszystkie komendy oraz koszt czynnosci.
    Console.WriteLine("----- Komendy i koszt -----");
    Console.WriteLine("\n--- Informacje ---");
    Console.WriteLine("pomoc - koszt: 0");
    Console.WriteLine("mozliwe - koszt: 0");
    Console.WriteLine("status - koszt: 0");
    Console.WriteLine("mapa - koszt: 0");
    Console.WriteLine("opis - koszt: 0");
    Console.WriteLine("\n--- Ruch ---");
    Console.WriteLine("lewo - koszt: 1");
    Console.WriteLine("prawo - koszt: 1");
    Console.WriteLine("wyjdz - wychodzi z budynku jeżeli ma taką opcje:  koszt: 1");
    Console.WriteLine("start - rozpoczyna rozgrywkę od początkowych ustawień: koszt: 1");
    Console.WriteLine("\n--- Przedmioty ---");
    Console.WriteLine("karta - koszt: 1");
    Console.WriteLine("bezpiecznik - koszt: 1");
    Console.WriteLine("\n--- Działanie ---");
    Console.WriteLine("napraw - koszt: 1");
    Console.WriteLine("koniec - Kończy program: koszt: 1");
    Console.WriteLine("odkrycia - Pokazuje odkryte pokoje");
    Console.WriteLine("dziennik - pokazuje ostatnie czynności: koszt 0");
}


