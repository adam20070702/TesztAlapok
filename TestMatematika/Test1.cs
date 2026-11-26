using System.Data;
using TesztAlapok;

namespace TestMatematika
{
    [TestClass]
    public sealed class Test1
    {
        Matematika m = null;
        [TestInitialize]
        public void TestIntitialize() 
        {
            m = new Matematika();
        }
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
        [TestMethod]
        [DataRow(int.MaxValue)]
        [DataRow(int.MinValue)]
        public void TestDuplaException(int input)
        {
            Matematika m = new Matematika();
            Assert.ThrowsException<OverflowException>(
                ()=>m.Dupla(input)
                );
        }
        
    }
}
