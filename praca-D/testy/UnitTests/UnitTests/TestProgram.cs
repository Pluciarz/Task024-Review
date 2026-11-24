using Program;
namespace UnitTests
{
    [TestClass]
    public sealed class TestProgram
    {
        [TestMethod]
        public void Test_CzyLiczbaSamoglosekPoprawna()
        {
            string _przykladowytekst = "Mama";
            int _oczekiwanaLiczba = 2;
            Assert.AreEqual(_oczekiwanaLiczba, Program.Program.LiczSamagloski(_przykladowytekst));
            
        }
        [TestMethod]
        public void Test_CzyPustyLancuchRownyZero()
        {
            string _przykladowytekst = null;
            int _oczekiwanaLiczba = 0;
            Assert.AreEqual(_oczekiwanaLiczba, Program.Program.LiczSamagloski(_przykladowytekst));

        }
        [TestMethod]
        public void Test_CzyUsunPowtorzeniaDziala()
        {
            string _przykladowytekst = "Maaaama";
            string _oczekiwanyTekst = "Mama";
            Assert.AreEqual(_oczekiwanyTekst, Program.Program.UsunPowtorzenia(_przykladowytekst));

        }
        [TestMethod]
        public void Test_CzyUsunPowtorzeniaZwracaDobraWartoscDlaPustyLancuchLubNull()
        {
            string _przykladowytekst = null;
            string _oczekiwanyTekst = "";
            Assert.AreEqual(_oczekiwanyTekst, Program.Program.UsunPowtorzenia(_przykladowytekst));

        }



    }
}
