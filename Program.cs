namespace structured_coding
{
    internal class Program
    {
        static void procedureOne()
        {
            Console.WriteLine("This is procedure one.");
        }
        static void procedureTwo(int a, int b)
        {
            double power = Math.Pow(a, b);
            Console.WriteLine($"{a} to the power of {b} is {power}");
            Console.WriteLine(Convert.ToString(a) + " to the power of "+ Convert.ToString(b) + " is "+ Convert.ToString(power));
        }
        static string FuntionThree(string name,int age)
        {
            string result = "Hello " + name + " you are " + Convert.ToString(age) + " years old";
            return result;
        }
        static bool funtionFour(string name, string subject)
        {
            if (subject == "computing")
            {
                return true;
            }
            else if (name == "Tim")
            {
                 return true;
            }
            return false;
        }

        static void Main(string[] args)
        {
            procedureOne();
            procedureTwo(12,20);
            //power = 3.5;
            string sentance = FuntionThree("Alice",30);
            Console.WriteLine(FuntionThree("Bob",63));
            bool check = funtionFour("Alex","maths");
            Console.WriteLine($"The statment that you are cool is {check}");
        }

    }
}
