namespace ExaminationSystem.Test
{
    class FinalExam : Exam
    {
 
        public static void ShowFinalExam()
        {
            string s;
            bool flag = false;

            do
            {
                Console.Write($"\nPlease Choose The Type of Question ( 1 for True or False || 2 for MCQ ): ");
                 s = Console.ReadLine();

            } while (string.IsNullOrEmpty(s) || s != "1" && s != "2");

            if (s == "1")
                TrueFalseQuestion.TFFunction();
            if(s == "2")
                MCQQuestion.McqFunction();

        }
    }

}
