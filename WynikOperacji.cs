using System;

public class WynikOperacji{
    public bool CzyUdana { get; }
    public string? Komunikat { get; }

    public WynikOperacji(bool czyUdana, string? komunikat){
        CzyUdana = czyUdana;
        Komunikat = komunikat;
    }
}
