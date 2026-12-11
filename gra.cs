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
