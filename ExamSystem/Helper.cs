namespace ExamSystem
{
    public static class Helper
    {
        public static Exam BuildExamFromInput(Subject subject, bool isFinal)
        {
            Console.Write("Enter the exam time in minutes: ");
            int time = SafeReadInt("", 1, 180);


            Exam exam = isFinal ? new FinalExam(time, subject) : new PracticalExam(time, subject);


            Console.Write("Enter the number of questions:");
            int count = SafeReadInt("", 1, 20);


            for (int i = 1; i <= count; i++)
            {
                Console.WriteLine($"\nQuestion Number {i}:");
                Console.Write("Question type (1 = True/False, 2 = MCQ): ");
                int type = SafeReadInt("", 1, 2);


                Console.Write("Question title: ");
                string header = Console.ReadLine();


                Console.Write("Question text: ");
                string body = Console.ReadLine();


                Console.Write("Degree: ");
                int mark = SafeReadInt("", 1, 50);


                if (type == 1)
                {
                    Console.Write("the right answer (1=True, 2=False): ");
                    int correct = SafeReadInt("", 1, 2);
                    exam.Questions.Add(new TFQuestion(header, body, mark, correct == 1));
                }
                else
                {
                    Console.Write("Number of choices: ");
                    int optCount = SafeReadInt("", 2, 10);
                    var options = new List<Answer>();
                    for (int j = 1; j <= optCount; j++)
                    {
                        Console.Write($"select a Text {j}: ");
                        string opt = Console.ReadLine();
                        options.Add(new Answer(j, opt));
                    }
                    Console.Write("Enter the correct answer number: ");
                    int correctId = SafeReadInt("", 1, optCount);
                    exam.Questions.Add(new MCQQuestion(header, body, mark, options, correctId));
                }
            }


            return exam;
        }


        public static int SafeReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.Write(prompt);

                string input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Please enter a valid number between {min} و {max}.");
            }
        }
    }
}
