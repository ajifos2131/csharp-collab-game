using System;

class Gra{
    public int EnergiaPoczatkowa { get; }
    public int energia { get; private set; }
    public bool Karta { get; private set; }
    public bool Bezpiecznik { get; private set; }
    public bool Zasilanie { get; private set; }
    public bool Koniec { get; private set; }
    public bool Wygrana { get; private set; }
    public int liczbaRuchow;
    public int pokoj { get; private set; }



    //  ______ Konstruktory ______
    
    Gra(){
        EnergiaPoczatkowa = 10;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        Start();
    }


    Gra(int EnergiaPoczatkowa){
        if(EnergiaPoczatkowa < 1){EnergiaPoczatkowa=10;}
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        Start();
    }
    //  ______ Start ______

    void Start()
    {
        dziennikWyprawy.Reset();
        liczbaRuchow = 0;
        pokoj = 1;
        energia = EnergiaPoczatkowa;
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
        Console.WriteLine("UCIECZKA Z SERWEROWNI: PIATEK, 16:59.");
        Console.WriteLine("Administrator napisal: u mnie dziala. Drzwi twierdza inaczej.");
        Console.WriteLine("Masz " + EnergiaPoczatkowa + " energii. Wpisz pomoc. Koniec zamyka program.");
        Rozejrzyj();
    }

    //  ______ Status ______

    public void Status()
    {
        Console.WriteLine("Pokoj: " + NazwaPokoju(pokoj));
        Console.WriteLine("Energia: " + PasekEnergii());
        Console.WriteLine("Liczba ruchów: " + liczbaRuchow);
        Console.WriteLine("Karta: " + karta);
        Console.WriteLine("Bezpiecznik: " + bezpiecznik);
        Console.WriteLine("Zasilanie: " + zasilanie);

        if (!koniec)
        {
            Console.WriteLine("Wynik: Rozgrywka trwa");
        }
        else if (wygrana)
        {
            Console.WriteLine("Wynik: Zwycięstwo");
        }
        else
        {
            Console.WriteLine("Wynik: Przegrana");
        }

        if (koniec)
        {
            Console.WriteLine("Zuzyta energia: " + (EnergiaPoczatkowa - energia));
        }
    }

    //  ______ Zakoncz Ture ______

    public void ZakonczTure()
    {
        energia = energia - 1;
        if (wygrana)
        {
            koniec = true;
        }
        else if (energia <= 0)
        {
            koniec = true;
        }
    }

    //  ______ Idz ______

    public WynikOperacji Idz(string? kierunek)
    {
        int nastepnyPokoj = pokoj;
        if(koniec == true){
            return new WynikOperacji(false, "Zakonczono gre");
        }else{
            if (kierunek == "prawo"){
                if(pokoj == 4){
                    return new WynikOperacji(false, "Nieznany pokoj. Zostajesz na Wyjściu");
                }else{
                    nastepnyPokoj += 1;
                    liczbaRuchow +=1;
                }
            }else if(kierunek == "lewo"){
                if(pokoj == 1){
                    return new WynikOperacji(false, "Nieznany pokoj. Zostajesz na Recepcji");
                }else{
                    nastepnyPokoj -= 1;
                    liczbaRuchow +=1;
                }
            }

            pokoj = nastepnyPokoj;
            dziennikWyprawy.Odwiedz(pokoj);
            dziennikWyprawy.DodajWpis(
                "Przemieszczono się do pokoju: " + NazwaPokoju(pokoj)
            );
            
            ZakonczTure();
            if (!koniec)
            {
                Rozejrzyj();
            }

        }
        return new WynikOperacji(true, "Idało się pójść");
        Console.WriteLine("Wykonany ruch w " + kierunek);
    }

    // ___________ CzyMoznaIsc() ____________

    public bool CzyMoznaIsc(string? kierunek)
    {
        if(koniec){return false;}
        if(kierunek == "lewo")
        {
            if(pokoj == 1){return false;}
            else {return true;}
        }
        else if(kierunek == "prawo")
        {
            if(pokoj == 4){return false;}
            else{return true;}
        }

        return false;
    }

    // ___________ CzyMoznaWykonac() ____________

    public bool czyMoznaWykonac(string? akcja){
        if(akcja == "karta"){
            if(koniec == false && pokoj == 1 && karta == false){
                return true;
            }else{
                return false;
            }
        }

        if(akcja == "bezpiecznik"){
            if(koniec == false && pokoj == 2 && bezpiecznik == false && zasilanie == false){
                return true;
            }else{
                return false;
            }
        }

        if(akcja == "napraw"){
            if(koniec == false && pokoj == 3 && bezpiecznik == true && zasilanie == false){
                return true;
            }else{
                return false;
            }
        }

        if(akcja == "wyjdz"){
            if(koniec == false && pokoj == 4 && karta == true && zasilanie == true){
                return true;
            }else{
                return false;
            }
        }
        return false;
    }

    // ___________ Akcja() ____________

    public WynikOperacji Akcja(string? akcja){
        if(string.IsNullOrWhiteSpace(akcja)){
            return new WynikOperacji(false, "Nie podano akcji.");
        }

        if(koniec){
            return new WynikOperacji(false, "Gra juz jest zakonczona.");
        }

        if(akcja == "karta"){
            if(pokoj != 1) return new WynikOperacji(false, "W tym pokoju nie ma karty.");
            if(karta) return new WynikOperacji(false, "Juz posiadasz karte.");

            karta = true;
            ZakonczTure();
            return new WynikOperacji(true, "Karta zostala zabrana.");
        }

        if(akcja == "bezpiecznik"){
            if(pokoj != 2) return new WynikOperacji(false, "W tym pokoju nie ma bezpiecznika.");
            if(bezpiecznik) return new WynikOperacji(false, "Juz posiadasz bezpiecznik.");
            if(zasilanie) return new WynikOperacji(false, "Zasilanie juz dziala.");

            bezpiecznik = true;
            ZakonczTure();
            return new WynikOperacji(true, "Bezpiecznik zostal wzięty.");
        }

        if(akcja == "napraw"){
            if(pokoj != 3) return new WynikOperacji(false, "Nie ten pokoj.");
            if(!bezpiecznik) return new WynikOperacji(false, "Nie posiadasz bezpiecznika.");
            if(zasilanie) return new WynikOperacji(false, "Zasilanie juz dziala.");

            bezpiecznik = false;
            zasilanie = true;
            ZakonczTure();
            return new WynikOperacji(true, "Zasilanie zostalo przywrócone.");
        }

        if(akcja == "wyjdz"){
            if(pokoj != 4) return new WynikOperacji(false, "W tym pokoju nie ma wyjscia z budynku.");
            if(!karta || !zasilanie){
                if(!karta) return new WynikOperacji(false, "Nie masz karty.");
                if(!zasilanie) return new WynikOperacji(false, "Nie ma zasilania.");
                if(!karta && !zasilanie) return new WynikOperacji(false, "Nie masz ani karty ani zasilania.");
            }

            wygrana = true;
            ZakonczTure();
            return new WynikOperacji(true, "Udało ci się wyjść.");
        }

        return new WynikOperacji(false, "Nieznana akcja.");
    }
}
