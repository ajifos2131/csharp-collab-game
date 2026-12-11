using System;

class Gra{
    

    Gra(){
        int pokoj = 1;
        int energia = 10;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        bool karta = false;
        bool bezpiecznik = false;
        bool zasilanie = false;
        bool koniec = false;
        bool wygrana = false;
        int liczbaRuchow;
    }

    //  ______ Konstruktor ______

    Gra(int MAKS_ENERGIA){
        if(MAKS_ENERGIA < 1){MAKS_ENERGIA=10}
        int pokoj = 1;
        int energia = MAKS_ENERGIA;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        bool karta = false;
        bool bezpiecznik = false;
        bool zasilanie = false;
        bool koniec = false;
        bool wygrana = false;
        int liczbaRuchow;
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
    public void CzyMoznaIsc(string kierunek)
    {
        if(kierunek == 'lewo')
        {

        }
        else if(kierunek == 'prawo')
        {

        }
    }

}
