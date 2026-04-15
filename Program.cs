namespace ConsoleApp14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            List<int> numbers = new List<int>();
            List<int> primes = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                numbers.Add(random.Next(1, 100));
            }
            foreach (int n in numbers)
            {
                if (IsPrime(n))
                    primes.Add(n);

            
            }
            using (StreamWriter sw = new StreamWriter("File.txt",false))
            {
                foreach (int c in primes)
                {
                    sw.WriteLine(c);
                }
            }
        }
        
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            if (n == 2) return true;
            if (n % 2 == 0) return false;

          

            return true;
        }
    }
}
