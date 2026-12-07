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
}
