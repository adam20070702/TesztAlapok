using System.Threading.Channels;

namespace TesztAlapok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Matematika m = new Matematika();
            Console.WriteLine(int.MaxValue);

            try
            {
                Console.WriteLine(m.Dupla(int.MaxValue));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine(m.Szamolas(10));
        }
    }
}
