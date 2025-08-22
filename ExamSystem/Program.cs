namespace ExamSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
           



            Console.OutputEncoding = System.Text.Encoding.UTF8;
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Console.WriteLine("\nAn unexpected error occurred, but the program will continue without stopping.");
            };

            var subject = new Subject(101, "OOP");

            Console.WriteLine("===== Examination System =====");
            Console.WriteLine("1) Final Exam");
            Console.WriteLine("2) Practical Exam");

            int choice = Helper.SafeReadInt("Choose the exam type(1-2): ", 1, 2);

            Exam exam = Helper.BuildExamFromInput(subject, choice == 1);
            subject.CreateExam(exam);

            Console.WriteLine($"\nAn exam has been created for the subject: {subject.Name}\nTime IN Minutes): {exam.TimeInMinutes},Number of Questions : {exam.QuestionCount}\n");

            var score = exam.Conduct(out var userAnswers);
            Console.WriteLine($"\nFinal grade: {score}/{exam.Questions.Sum(q => q.Mark)}\n");

            exam.ShowExamSummary(userAnswers);

            Console.WriteLine("\nDone. Press any key to exit....");
            Console.ReadKey();
        }
    }
}
