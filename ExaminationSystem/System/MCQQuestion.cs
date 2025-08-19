namespace ExaminationSystem.Test
{
    class MCQQuestion 
    {
       

        public static QuestionBase McqFunction()
        {
            
            QuestionBase quest = new QuestionBase();
            Console.WriteLine("\n Choose One Answer Question");
            string c;
            do
            {
                Console.Write("\n Please Enter The Body  of Question: ");
                c = Console.ReadLine();

            } while (string.IsNullOrEmpty(c));
            quest.Header = c;

            Console.Write("\n Please Enter The Marks of Question: ");
            int.TryParse(Console.ReadLine(), out int m);
            quest.Mark = m;

            Console.WriteLine("\n The Choices of Question: ");
            for (int i = 0; i < 3; i++)
            {
                do
                {
                    Console.Write($" Please Enter The Choice Number {i + 1} : ");
                    c = Console.ReadLine();

                } while (string.IsNullOrEmpty(c));

                quest.AllAnswer[i] = c+ "\n";
            }


            do
            {
                Console.Write("\n Please Specify The Right Choice of Question: ");
                c = Console.ReadLine();

            } while (string.IsNullOrEmpty(c) || c != "1" && c != "2" && c != "3");
            quest.CorrectAnswer = c;

            quest.Body = quest.AllAnswer.ToString();
            Console.Clear();    
            return quest;

        }
    }

}
