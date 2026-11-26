using TesztAlapok;

namespace TestSzamolas
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow(50, 10)]
        [DataRow(2, 2)]

        public void TestNemEgyenlo(double input, double expected)
        {
            Matematika m = new Matematika();
            double act = m.Szamolas(input);
            Assert.AreNotEqual(input, act);
        }

        [TestMethod]
        [DataRow(10,5.477225575051661)]
        public void TestMethod1(double input, double expected)
        {
            Matematika m = new Matematika();
            double act = m.Szamolas(input);
            Assert.AreNotEqual(input, act);
        }
    }
}
