using TesztAlapok;

namespace TestMatematika
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow(1, 2)]
        [DataRow(5, 10)]
        [DataRow(3, 6)]
        [DataRow(0, 0)]
        [DataRow(-4, -8)]
        public void TestDupla(int input, int expected)
        {
            Matematika m = new Matematika();

            int act = m.Dupla(input);
            Assert.AreEqual(expected, act);
        }
    }
}
