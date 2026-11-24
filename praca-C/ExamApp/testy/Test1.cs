using AppKonsolowa;
namespace testy
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void CzyLiczy()
        {
            string tekst = "aaa";
            Assert.IsTrue(Kosci.LicznikSamoglosek(tekst) == 3);
        }
        [TestMethod]
        public void CzyPuste()
        {
            string tekst = "";
            Assert.IsTrue(Kosci.LicznikSamoglosek(tekst) == 0);
        }
        [TestMethod]
        public void CzyPuste2()
        {
            string tekst = "";
            Assert.IsTrue(Kosci.UsuwaniePowtorzen(tekst) == "");
        }
    }
}
