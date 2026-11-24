
namespace UnitTests
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void OdpowiedniaLiczbaSamoglosek()
        {
            Assert.AreEqual(5, Operation.CountVowels("Abba;;;to zespół"));
        }
        [TestMethod]
        public void SprawdzaniePustegoLancuchaPrzyLiczeniuSamoglosekGdyJestPusty()
        {
            Assert.AreEqual(0, Operation.CountVowels(""));
        }
        [TestMethod]
        public void SprawdzaniePustegoLancuchaPrzyLiczeniuSamoglosekGdyJestNull()
        {
            Assert.AreEqual(0, Operation.CountVowels(null));
        }
        [TestMethod]
        public void SprawdzanieUsunieciaPowtorzen()
        {
            Assert.AreEqual("Aba;to zespół", Operation.DeleteRepetitions("Abba;;;to zespół"));
        }
        [TestMethod]
        public void SprawdzaniePustegoLancuchaPrzyUsuwaniuDuplikatowGdyJestPusty()
        {
            Assert.AreEqual("", Operation.DeleteRepetitions(""));
        }
        [TestMethod]
        public void SprawdzaniePustegoLancuchaPrzyUsuwaniuDuplikatowGdyJestNull()
        {
            Assert.AreEqual("", Operation.DeleteRepetitions(null));
        }
    }
}
