using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class FinalExam : Exam
    {
        public FinalExam(int timeInMinutes, Subject subject) : base(timeInMinutes, subject) { }


        public override void ShowExamSummary(List<UserAnswer> answers)
        {
            Console.WriteLine("===== Final Exam Summary =====");
            int i = 1;
            foreach (var ua in answers)
            {
                Console.WriteLine($"Q{i}: {ua.Question?.Body}");
                Console.WriteLine($" Your Answer: {ua.Selected?.Text ?? "(No answer)"}");
                Console.WriteLine($" Correct : {ua.Question?.CorrectAnswer?.Text}");
                Console.WriteLine($" Result : {(ua.IsRight ? "✔" : "✘")}\n");
                i++;
            }
        }
    }
}
