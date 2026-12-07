using System;

class Gra{
    
    public int pokoj {get; private set;}
    public int energia {get; private set;}
    public bool karta {get; private set;}
    public bool bezpiecznik {get; private set;}
    public bool zasilanie {get; private set;}
    public bool koniec {get; private set;}
    public bool wygrana {get; private set;}
    public int liczbaRuchow;
    public DziennikWyprawy dziennikWyprawy;

    Gra(){
        pokoj = 1;
        energia = 10;
        DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        karta = false;
        bezpiecznik = false;
        zasilanie = false;
        koniec = false;
        wygrana = false;
        liczbaRuchow;
    }

    Gra(int MAKS_ENERGIA){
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
}
