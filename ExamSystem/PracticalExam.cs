using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int timeInMinutes, Subject subject) : base(timeInMinutes, subject) { }


        public override void ShowExamSummary(List<UserAnswer> answers)
        {
            Console.WriteLine("===== Practical Exam — Correct Answers =====");
            int i = 1;
            foreach (var ua in answers)
            {
                Console.WriteLine($"Q{i}: {ua.Question?.Body}");
                Console.WriteLine($" Correct Answer: {ua.Question?.CorrectAnswer?.Text}\n");
                i++;
            }
        }
    }
}
