using TesztAlapok;

namespace TestMatematika
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow(12, 2)]
        [DataRow(52, 10)]
        [DataRow(32, 6)]
        [DataRow(2, 0)]
        [DataRow(-2, -8)]
        public void TestFalseDupla(int input, int expected)
        {
            Matematika m = new Matematika();

            int act = m.Dupla(input);
            Assert.AreNotEqual(expected, act);
        }
    }
}
