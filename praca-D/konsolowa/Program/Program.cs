namespace Program
{
    public static class Program
    {
       public static int LiczSamagloski(string tekst)
        {
            int _suma = 0;
            if (tekst == null || tekst.Count() == 0)
            {
                return 0;
            }
            else
            {
                for (int i = 0; i < tekst.Length; i++)
                {
                    switch (tekst[i])
                    {
                        case 'a':
                            _suma++;
                            break;
                        case 'ą':
                            _suma++;
                            break;
                        case 'e':
                            _suma++;
                            break;
                        case 'ę':
                            _suma++;
                            break;
                        case 'i':
                            _suma++;
                            break;
                        case 'o':
                            _suma++;
                            break;
                        case 'u':
                            _suma++;
                            break;
                        case 'ó':
                            _suma++;
                            break;
                        case 'y':
                            _suma++;
                            break;
                        case 'A':
                            _suma++;
                            break;
                        case 'Ą':
                            _suma++;
                            break;
                        case 'E':
                            _suma++;
                            break;
                        case 'I':
                            _suma++;
                            break;
                        case 'O':
                            _suma++;
                            break;
                        case 'U':
                            _suma++;
                            break;
                        case 'Ó':
                            _suma++;
                            break;
                        case 'Y':
                            _suma++;
                            break;
                    }

                }
                return _suma;
            }
        }
       public static string UsunPowtorzenia(string tekst)
        {   string _tekstPoprawiony = "";
            if (tekst == null || tekst.Count() == 0)
            {
                return _tekstPoprawiony;
            }
            else
            {

                for (int i = 0; i + 1 < tekst.Length; i++)
                {
                    if (tekst[i] == tekst[i + 1])
                    {
                        tekst = tekst.Remove(i);
                    }
                    else
                    {
                        _tekstPoprawiony = (string)_tekstPoprawiony.Append(tekst[i]);
                    }
                }
                return _tekstPoprawiony;
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Podaj tekst w którym chcesz policzyć samogłoski");
            Console.WriteLine( LiczSamagloski(Console.ReadLine()));
            Console.WriteLine("Podaj tekst w którym chcesz usunąć powtórzenia");
            Console.WriteLine(UsunPowtorzenia(Console.ReadLine()));
        }

    }
}


