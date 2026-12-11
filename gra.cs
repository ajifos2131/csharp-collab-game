using System;

class Gra{
    public int EnergiaPoczatkowa { get; };
    public int energia { get; private set; };
    public bool Karta { get; private set; };
    public bool Bezpiecznik { get; private set; };
    public bool Zasilanie { get; private set; };
    public bool Koniec { get; private set; };
    public bool Wygrana { get; private set; };
    public int liczbaRuchow;
    public int pokoj { get; private set; };
    public int Energia { get; private set; };


    Gra(){
        pokoj = 1;
        energia = 10;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
    }

    //  ______ Konstruktor ______

    Gra(int EnergiaPoczatkowa){
        if(EnergiaPoczatkowa < 1){EnergiaPoczatkowa=10}
        pokoj = 1;
        energia = EnergiaPoczatkowa;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
    }
    //  ______ Start ______
    void Start()
    {
        dziennikWyprawy.Reset();
        liczbaRuchow = 0;
        pokoj = 1;
        energia = MAKS_ENERGIA;
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
        Console.WriteLine("UCIECZKA Z SERWEROWNI: PIATEK, 16:59.");
        Console.WriteLine("Administrator napisal: u mnie dziala. Drzwi twierdza inaczej.");
        Console.WriteLine("Masz " + MAKS_ENERGIA + " energii. Wpisz pomoc. Koniec zamyka program.");
        Rozejrzyj();
    }

    //  ______ Status ______
    void Status()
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
            Console.WriteLine("Zuzyta energia: " + (MAKS_ENERGIA - energia));
        }
    }

    //  ______ Zakoncz Ture ______

    public void ZakonczTure()
    {
        energia = energia - 1;
        Console.WriteLine("Pozostala energia: " + energia);
        if (wygrana)
        {
            koniec = true;
            Console.WriteLine("WYGRANA! Drzwi otwarte. Weekend uratowany.");
        }
        else if (energia <= 0)
        {
            koniec = true;
            Console.WriteLine("PRZEGRANA. Energia sie skonczyla. Wpisz start albo koniec.");
        }
    }

    //  ______ Idz ______

    public void Idz(string kierunek)
    {
        int nastepnyPokoj = pokoj;
        // TODO B1: odrzuc ruch po zakonczeniu gry (return).
        if(koniec == true){
            return;
        }else{
        // TODO B2: policz nastepnyPokoj, nie zmieniaj jeszcze wspolnego pokoj.
        // TODO B3: odrzuc nieznany kierunek i ruch poza pokoje 1..4.
            if (kierunek == "prawo"){
                if(pokoj == 4){
                    Console.WriteLine("Nieznany pokoj. Zostajesz na Wyjściu.");
                    return;
                }else{
                    nastepnyPokoj += 1;
                    liczbaRuchow +=1;
                }
            }else if(kierunek == "lewo"){
                if(pokoj == 1){
                    Console.WriteLine("Nieznany pokoj. Zostajesz na Recepcji.");
                    return;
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
        Console.WriteLine("Wykonany ruch w " + kierunek);
    }
    public bool CzyMoznaIsc(string? kierunek)
    {
        if(kierunek == 'lewo')
        {
            if(Pokoj == 1){return false}
            else {return true}
        }
        else if(kierunek == 'prawo')
        {
            if(Pokoj == 4){return false}
            else{return true}
        }
    }

}
