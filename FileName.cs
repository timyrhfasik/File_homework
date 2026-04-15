namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string line;
            bool found = false;
            string word = Console.ReadLine();
            
            using (StreamReader sr = new StreamReader("text.txt"))
            using(StreamWriter sw = new StreamWriter("temp.txt"))
            {
                while ((line = sr.ReadLine()) != null)
                {
                    if (line == word)
                    {
                        sw.WriteLine("*");
                        found = true;
                    }
                    else
                    {
                        sw.WriteLine(line);
                    }
                }
            }

        }

    }
}
