using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, List<Answer> options, int correctAnswerId)
            : base(header, body, mark)
        {
            Answers = (options ?? new List<Answer>()).Select(a => (Answer)a.Clone()).ToList();
            CorrectAnswer = Answers.FirstOrDefault(a => a.Id == correctAnswerId) ?? Answers.FirstOrDefault();
        }

        public override void Print()
        {
            Console.WriteLine($"\n{Header} — {Body}  (Marks: {Mark})");
            for (int i = 0; i < Answers.Count; i++)
                Console.WriteLine($"{i + 1}) {Answers[i].Text}");
        }

        public override Answer GetUserAnswer()
        {
            if (Answers.Count == 0) return null;
            int ch = SafeReadChoice(1, Answers.Count);
            return Answers[ch - 1];
        }
    }

}
