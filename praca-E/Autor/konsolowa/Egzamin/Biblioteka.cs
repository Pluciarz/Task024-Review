using System;
using System.Collections.Generic;
using System.Text;

namespace Egzamin
{
    public static class Biblioteka
    {
        public static int LiczenieSamoglosek(string tekst)
        {
            string samogloski = "aąeęiouóyAĄEĘIOUÓY";
            int licznik = 0;

            if (String.IsNullOrEmpty(tekst))
            {
                return 0;
            }

            for (int i = 0; i < tekst.Length; i++)
            {
                if (samogloski.Contains(tekst[i]))
                {
                    licznik += 1;
                }
            }
            return licznik;
        }


        public static string UsuwaniePowtorzen(string tekst)
        {
            string tekstBezPowtorzen = "";

            if (String.IsNullOrEmpty(tekst))
            {
                return "";
            }
            int dlugoscTekstu = tekst.Length;
            for (int i = 0; i < dlugoscTekstu - 1; i++)
            {
                if (tekst[i] != tekst[i + 1])
                {
                    tekstBezPowtorzen += tekst[i];
                }
            }
            if (tekst[dlugoscTekstu - 1] != tekst[dlugoscTekstu - 2])
            {
                tekstBezPowtorzen += tekst[dlugoscTekstu - 1];
            }
        

            return tekstBezPowtorzen;

        }

    }
}
