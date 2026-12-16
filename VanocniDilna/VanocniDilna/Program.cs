namespace VanocniDilna
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Veselé Vánoce!");
            string nacteniDarku = "neco";
            List<string> darky = new List<string>();

            while (nacteniDarku.Length != 0)
            {
                
                    Console.WriteLine(" Co nadeli jezisek k vanocum: ");
                    nacteniDarku = Console.ReadLine();
                    darky.Add(nacteniDarku);
                
            }
            Console.WriteLine("Tohle jsou vsechny darky: ");
            foreach (string s in darky)
            {
                Console.WriteLine(s);
            }

            Console.WriteLine(darky.Count-1);
            Console.ReadLine();
            Console.WriteLine("Vesele vanoce!!");

        }
    }
}
