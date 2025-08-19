using ExaminationSystem.Test;
using System.Diagnostics;

namespace ExaminationSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Subject Sub1 = new Subject(10, "c#");

            Sub1.CreateExam();

            Console.Clear();




            Console.Write("Want to start Exam (y|n): ");


            if (char.Parse(Console.ReadLine()) == 'y')
            {
                Stopwatch sw = Stopwatch.StartNew();
                Sub1.StartExam();
                Console.WriteLine("=============================");
                Console.WriteLine($"The Elapsed Time = {sw.Elapsed}");
            }
            else { Console.WriteLine("You Are OUt Of The Exam"); }


        }
    }
}
