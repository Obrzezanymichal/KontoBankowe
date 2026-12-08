namespace KontoNaMonety
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Tworzenie konta
            KontoBankowe kontoBankowe = new KontoBankowe();

            //Console.WriteLine("Numer konta: " + kontoBankowe.Numer);

            // Tworzenie automatu do wpłat
            KontoBankowe konto1 = new KontoBankowe();
            Wplatomat automat = new Wplatomat();

            KontoBankowe konto2 = new KontoBankowe();
            Console.WriteLine("Numer konta 1: " + konto1.Numer);
            Console.WriteLine("Numer konta 2: " + konto2.Numer);


            automat.Wrzucmonete("5", konto1);
            automat.Wrzucmonete("2", konto1);
            automat.Wrzucmonete("0.5", konto1);
            automat.Wrzucmonete("3", konto1);

            automat.Wrzucmonete("2", konto2);
            automat.Wrzucmonete("abc", konto2);
            automat.Wrzucmonete("2", konto2);
            automat.Wrzucmonete("2", konto2);
            automat.Wrzucmonete("2", konto2);
            automat.Wrzucmonete("2", konto2);



            // Wyświetlamy stan konta (jeszcze nie zrobione)
            Console.WriteLine("Stan konta1: " + konto1.StanKonta() + " zł");
            Console.WriteLine("Stan konta2: " + konto2.StanKonta() + " zł");
            Console.WriteLine("HISTORIA KONTA1");
            konto1.HistoriaWplat();
            Console.WriteLine("HISTORIA KONTA2");
            konto2.HistoriaWplat();
            //nie potrafie zrobic Main zdanie 2, ze automat zwraca monete gdy nie ma na nią miejsca.
            //MUSZE ZROBIC ETAP 3 (teraz tlumaczony jest 4)
        }
    }
}
