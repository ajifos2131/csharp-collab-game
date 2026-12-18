using System;
using static DziennikWyprawy;
using static WynikOperacji;
class Gra{
    public int EnergiaPoczatkowa { get; }
    public int energia { get; private set; }
    public bool karta { get; private set; }
    public bool bezpiecznik { get; private set; }
    public bool zasilanie { get; private set; }
    public bool koniec { get; private set; }
    public bool wygrana { get; private set; }
    public int liczbaRuchow;
    public int pokoj { get; private set; }
    public DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
    public string[] pokoje = { "Recepcja", "Magazyn", "Serwerownia", "Wyjście" };

    //  ______ Konstruktory ______

    public Gra(){
        EnergiaPoczatkowa = 10;
        // DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        Start();
    }


    public Gra(int EnergiaStart){
        if(EnergiaStart < 1){EnergiaPoczatkowa=10;}else{EnergiaPoczatkowa = EnergiaStart;}
        // DziennikWyprawy dziennikWyprawy = new DziennikWyprawy();
        Start();
    }
    //  ______ Start ______

    public void Start()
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

        }else if(string.IsNullOrWhiteSpace(kierunek)){
            return new WynikOperacji(false, "nie wskazaleś kierunku");;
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
            }else{
                return new WynikOperacji(false, "Nieznany kierunek.");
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
        return new WynikOperacji(true, "Udało się pójść");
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
                if(!karta && !zasilanie) return new WynikOperacji(false, "Nie masz ani karty ani zasilania.");
                if(!karta) return new WynikOperacji(false, "Nie masz karty.");
                if(!zasilanie) return new WynikOperacji(false, "Nie ma zasilania.");
            }

            wygrana = true;
            ZakonczTure();
            return new WynikOperacji(true, "Udało ci się wyjść.");
        }

        return new WynikOperacji(false, "Nieznana akcja.");
    }

    // ___________ METODY POMOCNICZE ____________

    public string PasekEnergii(){
        string pasek = "";
        int miejsca = EnergiaPoczatkowa;
        for (int i = 0; i < energia; i ++){
            pasek += "#";
            miejsca -= 1;
        }

        for (int i = 0; i < miejsca; i ++){
            pasek += ".";
        }

        return pasek;
    }

    public string NazwaPokoju(int numer){
        string Nazwapokoju = "";
        if(numer >= 1 && numer <= 4){
            Nazwapokoju = pokoje[numer-1];
        }else{
            Nazwapokoju = "Nieznane pomieszczenie";
        }

        return Nazwapokoju;
    }

    public void Rozejrzyj(){
        Console.WriteLine("Jestes w: " + NazwaPokoju(pokoj));

        if(NazwaPokoju(pokoj) == "Recepcja"){
            if(karta == false){
                Console.WriteLine("karta jest na biurku");
                
            }else{
                Console.WriteLine("jest biurko");
            }
            Console.WriteLine("W lewo nie ma nic");
            Console.WriteLine("Nastepny pokoj po skręceniu w prawo to "+NazwaPokoju(pokoj+1));
        }else if((NazwaPokoju(pokoj) == "Magazyn")){
            if(bezpiecznik == false && zasilanie == false){
                Console.WriteLine("Bezpiecznik jest na półce");
                
            }else{
                Console.WriteLine("Półki");
            }
            Console.WriteLine("Nastepny pokoj po skręceniu w lewo to "+NazwaPokoju(pokoj-1));
            Console.WriteLine("Nastepny pokoj po skręceniu w prawo to "+NazwaPokoju(pokoj+1));
        }else if((NazwaPokoju(pokoj) == "Serwerownia")){
            if(zasilanie){
                Console.WriteLine("Zasialnie przywrócone");
                
            }else{
                Console.WriteLine("Brak zasilania");
            }
            Console.WriteLine("Nastepny pokoj po skręceniu w lewo to "+NazwaPokoju(pokoj-1));
            Console.WriteLine("Nastepny pokoj po skręceniu w prawo to "+NazwaPokoju(pokoj+1));
        }else if ((NazwaPokoju(pokoj) == "Wyjście"))
        {
            Console.WriteLine("Nastepny pokoj po skręceniu w lewo to "+NazwaPokoju(pokoj-1));
            Console.WriteLine("W prawo nie ma nic");
        }
    }

    public void Mapa()
    {
        // TODO A3: petla for, numery 1..4, jeden znacznik aktualnego pokoju.
        Console.WriteLine("Mapa:");
    
        for(int numer=1; numer<=4; numer++){
            string czyOdkryty = dziennikWyprawy.CzyOdwiedzono(numer) == true
                ? " (odkryty) "
                : " (nieodkryty) ";
            if(pokoj == numer){
                Console.WriteLine("Pokój " + numer + ": " + NazwaPokoju(numer) + czyOdkryty + " <-- jesteś tutaj");
            }else{
                Console.WriteLine("Pokój " + numer + ": " + NazwaPokoju(numer) + czyOdkryty);
            }
        }
    }
    
    public void PokazDziennik()
    {
        if (dziennikWyprawy.LiczbaWpisow == 0)
        {
            Console.WriteLine("Dziennik jest pusty.");
            return;
        }

        Console.WriteLine("----- DZIENNIK -----");

        for (int i = 0; i < dziennikWyprawy.LiczbaWpisow; i++)
        {
            Console.WriteLine(
                (i + 1) + ". " + dziennikWyprawy.PobierzWpis(i)
            );
        }
    }

    public void PokazOdkrycia()
    {
        for (int i = 1; i <= 4; i++)
        {
            if (dziennikWyprawy.CzyOdwiedzono(i) == true)
            {
                Console.WriteLine("Odkryty pokój: " + pokoje[i - 1]);
            }
        }

        Console.WriteLine("Odkryto: " +
            dziennikWyprawy.LiczbaOdwiedzonych + "/4 Pokoi");
    }
    public void mozliwe(){
        if(energia<=0 || koniec){Console.WriteLine("Brak dostępnych czynności.");}
        else{
            if(CzyMoznaIsc("prawo")){Console.WriteLine("Można iść w prawo");}
            else if(CzyMoznaIsc("lewo")){Console.WriteLine("Można iść w lewo");}
            
            if(czyMoznaWykonac("karta")){Console.WriteLine("Możesz wziac karte");}
            if(czyMoznaWykonac("bezpiecznik")){Console.WriteLine("Możesz wziac bezpiecznik");}
            if(czyMoznaWykonac("napraw")){Console.WriteLine("Możesz naprawic");}
            if(czyMoznaWykonac("wyjdz")){Console.WriteLine("Możesz wyjsc");}
        }
    }
}
