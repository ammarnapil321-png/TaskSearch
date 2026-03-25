
 ////////////////////// (search1) Duplicate number////////////////////////

namespace Search_task
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                List<int> a = new List<int>();
                while (true)
                {
                    Console.WriteLine("Enter the number: ");
                    int n = Convert.ToInt32(Console.ReadLine());
                    if (a.Contains(n))
                    {
                        throw new Exception("Duplicate number ");
                    }
                    a.Add(n);
                }

            }
        }
    }

    ////////////////////(search2) string contain a vowel chars  ////////////////////////////
    namespace Search_task
    {
        internal class program
        {
            static void Main(string[] args)
            {
                string vowels = "aeiouAEIOU";

            }
        }
    }



