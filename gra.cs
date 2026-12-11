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

}
