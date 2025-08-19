namespace ExaminationSystem.Test
{
    class Exam
    {
        public int TimeOfExam { get; set; }
        public int NumberOfQuestions { get; set; }

        static List<QuestionBase> questions= new List<QuestionBase>();
            
        public static string result;

        public static void ShowExam()
        {
            string s;
            bool flag = false;

            do
            {
                Console.Write("Please Enter the Type of Exam You Want To Create( 1 for Practical and 2 for Final ): ");
                 s = Console.ReadLine();

            } while (string.IsNullOrEmpty(s) || s != "1" && s != "2" );
 
            do
            {
                Console.Write("\nPlease Enter the Time of Exam in Minutes : ");             
                flag = int.TryParse(Console.ReadLine(), out int TimeOfExam);
            } while (!flag);

            Console.Write("\nPlease Enter the Number of Questions You Wanted To Create : ");
            int NumberOfQuestions = int.Parse(Console.ReadLine());


            if (s == "2")
            {
                for (int i = 0; i < NumberOfQuestions; i++)
                {
                    string c;
                    bool flagc = false;

                    do
                    {
                        Console.Write($"\nPlease Choose The Type of Question Number ({i+1})   ( 1 for True or False || 2 for MCQ ): ");
                        c = Console.ReadLine();

                    } while (string.IsNullOrEmpty(c) || c != "1" && c != "2");
            
                    if (c == "1")
                    {
                        Console.Clear();
                        questions.Add( TrueFalseQuestion.TFFunction());
                    }
                    else if (c == "2")
                    {
                        Console.Clear();
                        questions.Add(MCQQuestion.McqFunction());

                    }
                }
            }
            else if (s == "1")
            {
                for (int i = 0; i < NumberOfQuestions; i++)
                    questions.Add(MCQQuestion.McqFunction());
            }

        }
   
        public static void CreateExam()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            string c;

            int marks =0,totalmarks=0;
            for (int i = 0; i < questions.Count; i++)
            {
                if (questions[i].Body.Contains("true",StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\n" + questions[i].Body);
                    Console.WriteLine("\n" + questions[i].Header);
                    Console.WriteLine("\n1. True                2. False");
                    Console.WriteLine("---------------------------------");

                    do
                    {
                        Console.Write("\n Enter Your Answer: ");
                        c = Console.ReadLine();

                    } while (string.IsNullOrEmpty(c) || c != "1" && c != "2");                   
                    questions[i].StudentAnswer = c;

                }
                else
                {
                    Console.WriteLine("\n Choose One Answer Question");
                    
                    Console.WriteLine("\n" + questions[i].Header);

                    for (int j = 0; j < 3; j++)
                    {
                        Console.Write($"\n"+$"{j+1}. " +questions[i].AllAnswer[j]  );
                    }
                    Console.WriteLine("\n------------------------------");


                    do
                    {
                        Console.Write("\n Enter Your Answer: ");
                        c = Console.ReadLine();

                    } while (string.IsNullOrEmpty(c) || c != "1" && c != "2" && c != "3");
                    questions[i].StudentAnswer = c;
                    if (c=="1")
                    {
                        result = "True";
                    }else if (c == "2")
                    {
                        result="False";
                    }
                }

                Console.Clear();

            }
            Console.ForegroundColor = ConsoleColor.Blue;

            for (int i = 0; i < questions.Count; i++)
            {
                totalmarks+= questions[i].Mark;

                if (questions[i].StudentAnswer==questions[i].CorrectAnswer)
                {
                    marks += questions[i].Mark;

                }
                else
                {
                    if (questions[i].CorrectAnswer == "1")
                    {
                        result = questions[i].AllAnswer[0];
                    }
                    else if (questions[i].CorrectAnswer == "2")
                    {
                        result = questions[i].AllAnswer[1];
                    }
                    else if (questions[i].CorrectAnswer == "3")
                    {
                        result = questions[i].AllAnswer[2];
                    }
                    Console.Write($"\nRight Answer for Question Number {i + 1} is: {questions[i].CorrectAnswer}) {result}");
                    Console.WriteLine();
                    marks += 0;
                }
            }
            Console.WriteLine("\n ********Your Answer******** ");
            for (int i = 0;i < questions.Count;i++)
            {

                if (questions[i].StudentAnswer == questions[i].CorrectAnswer)
                {
                    if (questions[i].StudentAnswer=="1")
                    {
                        result = questions[i].AllAnswer[0];
                    }else if (questions[i].StudentAnswer == "2")
                    {
                        result = questions[i].AllAnswer[1];
                    }else if (questions[i].StudentAnswer == "3")
                    {
                        result = questions[i].AllAnswer[2];
                    }

                }
                else
                {
                    if (questions[i].StudentAnswer == "1")
                    {
                        result = questions[i].AllAnswer[0];
                    }
                    else if (questions[i].StudentAnswer == "2")
                    {
                        result = questions[i].AllAnswer[1];
                    }
                    else if (questions[i].StudentAnswer == "3")
                    {
                        result = questions[i].AllAnswer[2];
                    }
                }

                Console.WriteLine($"\nQ{i+1})  {questions[i].Header} : {result}");
            }
            Console.WriteLine("\nYour Exam Grade is "+marks+" From "+totalmarks);

        }
    }

}
