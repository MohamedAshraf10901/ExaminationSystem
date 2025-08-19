namespace ExaminationSystem.Test
{
    class Answer
    {
        public int AnswerId { get; set; }
        public string StudentAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public string[] AllAnswer { get; set; } = new string[3];


    }

}
