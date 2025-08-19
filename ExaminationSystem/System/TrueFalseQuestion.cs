namespace ExaminationSystem.Test
{
    class TrueFalseQuestion : QuestionBase
    {

        public static QuestionBase TFFunction()
        {
            QuestionBase quest = new QuestionBase();
            Console.WriteLine("\n True | False Questions ");
            string c;
            do
            {
                Console.Write("\n Please Enter The Body  of Question: ");
                 c = Console.ReadLine();

            } while (string.IsNullOrEmpty(c));
            quest.Header = c;
            Console.Write("\n Please Enter The Mark of Question: ");
            int.TryParse(Console.ReadLine(), out int m);

            quest.Mark = m;

            do
            {
                Console.Write("\n Please Enter The Right Answer of Question (1 for True and 2 for False): ");
                c = Console.ReadLine();

            } while (string.IsNullOrEmpty(c) || c != "1" && c != "2");
            quest.CorrectAnswer = c;
            quest.AllAnswer[0] = "True";
            quest.AllAnswer[1] = "False";


            quest.Body = "True | False Questions ";

            Console.Clear();

            return quest;


        }
    }

}
