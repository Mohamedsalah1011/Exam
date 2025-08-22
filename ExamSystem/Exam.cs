using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public abstract class Exam
    {
        public int TimeInMinutes { get; set; }
        public int QuestionCount => Questions?.Count ?? 0;
        public List<Question> Questions { get; set; } = new();
        public Subject Subject { get; set; }


        protected Exam(int timeInMinutes, Subject subject)
        {
            TimeInMinutes = Math.Max(1, timeInMinutes);
            Subject = subject;
        }


        public int Conduct(out List<UserAnswer> answers)
        {
            answers = new List<UserAnswer>();
            int total = 0;


            foreach (var q in Questions)
            {
                q?.Print();
                var userAns = q?.GetUserAnswer();
                bool ok = q?.IsCorrect(userAns) ?? false;
                if (ok) total += q.Mark;
                answers.Add(new UserAnswer(q, userAns, ok));
            }
            return total;
        }


        public abstract void ShowExamSummary(List<UserAnswer> answers);
    }
}
