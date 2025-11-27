internal class Program
{
    private static void Main(string[] args)
    {
        PreferredCoustomer klient1 = new PreferredCoustomer(6400, "Maria", "Nowak");
        klient1.Dane();
    }
}

public abstract class CustomerData
{
    public string imie;
    public string nazwisko;

    public CustomerData(string imie, string nazwisko)
    {
       this.imie = imie;
       this.nazwisko = nazwisko;
    }


    public virtual void Dane()
    {
        Console.WriteLine("Dane klienta to: ");

    }

    public virtual void Komunikat(string komunikat)
    {
        Console.WriteLine(komunikat);
    }

}

public class PreferredCoustomer:CustomerData
{
    private double wartosc_zakupow;
    private double rabat;

  

    public PreferredCoustomer(double wartosc_zakupow, string imie,string nazwisko):base(imie, nazwisko)
    {
       Setwartosc_zakupow = wartosc_zakupow;
        SetRabat= rabat;


    }

    public double Setwartosc_zakupow
    {
        get { return wartosc_zakupow; }
        set
        {
            if (value > 0)
            {
                wartosc_zakupow = value;

                if (value > 8000)
                {
                    Komunikat("otrzymujesz -10% na kolejne zakupy!!");
                    rabat = 10;
                }
                else if (value   > 6000)
                {
                    Komunikat("otrzymujesz -7% na kolejne zakupy!!");
                    rabat = 7;
                }
                else if (value > 4000)
                {
                    Komunikat("otrzymujesz -6% na kolejne zakupy!!");
                    rabat = 6;
                }
                else if (value > 2000)
                {
                    Komunikat("otrzymujesz -5% na kolejne zakupy!!");
                    rabat = 5;
                }
            }
            else
            {
                Console.WriteLine("Wartosc zakupow nie moze byc ujemna!");
            }


        }
    }
    public double SetRabat
    {
        get { return rabat; }
        set { rabat = value; }

    }

    public override void Dane()
    {
        Console.WriteLine($"Dane klienta to: imie: {imie} , nazwisko {nazwisko}, wartość zakupów: {wartosc_zakupow}, rabat: {rabat}%");
    }

}