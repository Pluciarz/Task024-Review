using Egzamin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Testy
{
    [TestClass]
    public class BibliotekaTests
    {
        [TestMethod]
        public void LiczenieSamoglosek_PoprawneDane_ZwracaPoprawnaIloscSamoglosek()
        {
            int expected = 4;
            string tekst = "Przykład tekstu";

            int wynik = Biblioteka.LiczenieSamoglosek(tekst);

            Assert.AreEqual(expected, wynik);
        }

        [TestMethod]
        public void LiczenieSamoglosek_PustyString_Zwraca0()
        {
            int expected = 0;
            string tekst = "";

            int wynik = Biblioteka.LiczenieSamoglosek(tekst);

            Assert.AreEqual(expected, wynik);
        }

        [TestMethod]
        [DataRow("Przykład  tekstu", "Przykład tekstu")]
        [DataRow("Abba;;;to zespół", "Aba;to zespół")]
        public void UsuwaniePowtorzen_PoprawneDane_ZwracaStringBezPowtorzen(string tekst, string expected)
        {

            string wynik = Biblioteka.UsuwaniePowtorzen(tekst);
            Assert.AreEqual(expected, wynik);
        }
        [TestMethod]
        [DataRow("", "")]
        [DataRow(null, "")]
        public void UsuwaniePowtorzen_PustyString_ZwracaPustyString(string tekst, string expected)
        {

            string wynik = Biblioteka.UsuwaniePowtorzen(tekst);
            Assert.AreEqual(expected, wynik);
        }
    }
}
