using System.Diagnostics.Metrics;

static public class Operation
{
    public static int CountVowels(string chain) {
        if (chain == null || chain == "")
        {
            return 0;
        }
        int counter = 0;
        string[] parts = chain.Split(' ');
       // parts = chain.
        string vowels = "aąeęiouóyAĄEĘIOUÓY";

        //foreach(string part in parts)


        for (int i = 0; i < chain.Length; i++) 
        {
          //  Console.WriteLine("foreach");
           // Console.WriteLine(chain[i]);
            if (vowels.Contains(chain[i]))
            {
                counter++;
                //Console.WriteLine(chain[i]);
                //Console.WriteLine(counter);
            }   
        }
        return counter;

    }
    public static string DeleteRepetitions(string chain)
    {
        if (chain == null || chain == "")
        {
            return "";
        }
        string[] parts = chain.Split(' ');
        string finalString = " ";
       int dlugosc = chain.Length;
        for (int i = 0; i < chain.Length - 1 ; i++)
        {
            //Console.WriteLine(i);
           // Console.WriteLine(chain[i]);
           // Console.WriteLine(chain[i + 1]);
           // Console.WriteLine(finalString);

            if (!((chain[i + 1]).Equals(chain[i])))
            {
                finalString += chain[i ];
            }

        }
        if (!((chain[dlugosc - 1]).Equals(chain[dlugosc - 2])))
        {
            finalString += chain[dlugosc - 1];

        }
        return finalString.Trim();

    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj łańcuch znaków z powtórzeniami do usunięica ");
        string input = Console.ReadLine();
        Console.WriteLine((Operation.DeleteRepetitions(input)));
        Console.WriteLine("Podaj łańcuch znaków z samogłoskami do policzenia ");
        input = Console.ReadLine();
        Console.WriteLine((Operation.CountVowels(input)));

    }
}
