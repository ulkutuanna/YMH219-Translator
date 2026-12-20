namespace YMH219_Translator.Models;

public class Dil
{
    public string Ad { get; }
    public string Kod { get; }

    public Dil(string ad, string kod)
    {
        Ad = ad;
        Kod = kod;
    }

    public override string ToString() => Ad;
}