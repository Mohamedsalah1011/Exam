using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class TFQuestion : Question
    {
        public TFQuestion(string header, string body, int mark, bool correctIsTrue)
            : base(header, body, mark)
        {
            Answers = new List<Answer>
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };
            CorrectAnswer = correctIsTrue ? Answers[0] : Answers[1];
        }

        public override void Print()
        {
            Console.WriteLine($"\n{Header} — {Body}  (Marks: {Mark})");
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }

        public override Answer GetUserAnswer()
        {
            int ch = SafeReadChoice(1, 2);
            return Answers[ch - 1];
        }
    }
}
