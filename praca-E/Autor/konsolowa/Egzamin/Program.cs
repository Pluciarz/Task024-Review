namespace Egzamin
{
    public class Program()
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Wpisz tekst: ");
            string tekst = Console.ReadLine();
            int liczbaSamoglosek = Biblioteka.LiczenieSamoglosek(tekst);
            Console.WriteLine($"Liczba samogłosek: {liczbaSamoglosek}");
            string nowyTekst = Biblioteka.UsuwaniePowtorzen(tekst);
            Console.WriteLine($"Tekst bez powtórzeń: {nowyTekst}");
        }
    }
}