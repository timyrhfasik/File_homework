namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int positive = 0;
            int negative = 0;
            int twoDigit = 0;
            int fiveDigit = 0;
            
            Random random = new Random();
            using (StreamWriter sw = new StreamWriter("numbers.txt"))
                for (int i = 0; i < 100000; i++)
                {
                    sw.WriteLine(random.Next(-100, 501));
                }
            using (StreamReader sr = new StreamReader("numbers.txt"))
            using (StreamWriter s = new StreamWriter("n.txt"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    
                    int n = int.Parse(line);
                    if (n > 0)
                    {
                        positive++;
                        s.WriteLine(n);
                    }
                    else if (n < 0)
                    {
                        negative++;
                        s.WriteLine(n);
                    }
                    
                    if (n < 0 && n.ToString().Length == 3) 
                    {
                        twoDigit++;

                    }else if (n < 0 && n.ToString().Length == 6)
                    {
                        fiveDigit++;

                    }
                }
                    
            }
            Console.WriteLine($"Positive: {positive}");
            Console.WriteLine($"Negative: {negative}");
            Console.WriteLine($"twodigit: {twoDigit}");
            Console.WriteLine($"fivedigit: {fiveDigit}");
        }

    }
}
