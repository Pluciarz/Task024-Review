using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace AppKonsolowa
{
    public static class Kosci
    {
        public static int LicznikSamoglosek(string tekst)
        {
            int liczba = 0;
            string samogloski = "aąeęiouóyAĄEĘIOUÓY";
            if (string.IsNullOrEmpty(tekst))
            {
                return liczba = 0;
            }
            else
            {
                for (int i = 0; i < tekst.Length; i++)
                {
                    char Litera = tekst[i];
                    for (int j = 0; j < samogloski.Length; j++)
                    {
                        if (Litera == samogloski[j])
                        {
                            liczba++;
                        }
                    }
                }
                
            }
            return liczba;
            }
        public static string UsuwaniePowtorzen(string tekst)
        {
            string tekst_bez_powtorzen = tekst;
            if (string.IsNullOrEmpty(tekst))
            {
                return tekst_bez_powtorzen = "";
            }
            else
            {
                for (int i = 0; i < tekst_bez_powtorzen.Length; i++)
                {
                    char literka = tekst[i];
                    if (i + 1 < tekst.Length)
                    {
                    char literka2 = tekst[i + 1];
                    if (literka == literka2)
                    {
                            tekst_bez_powtorzen = tekst_bez_powtorzen.Remove(i, 1);
                            i--;
                    }
                    }

   
                }
                return tekst_bez_powtorzen;
            }
        }

        public static void Main()
            {
            Console.WriteLine("Podaj ciąg znaków");
            string teskt =Console.ReadLine();
            Console.WriteLine(UsuwaniePowtorzen(teskt));
            Console.WriteLine(LicznikSamoglosek(teskt));
            }
        }

    }
