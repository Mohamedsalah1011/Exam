using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public List<Answer> Answers { get; set; } = new List<Answer>();
        public Answer CorrectAnswer { get; set; }

        protected Question(string header, string body, int mark)
        {
            Header = header ?? string.Empty;
            Body = body ?? string.Empty;
            Mark = Math.Max(0, mark);
        }

        public abstract void Print();
        public abstract Answer GetUserAnswer();

        protected int SafeReadChoice(int min, int max)
        {
            while (true)
            {
                Console.Write("Enter Yuor Choise : ");
                var input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Please Enter a Number Betwen {min}-{max}.");
            }
        }

        public bool IsCorrect(Answer userAnswer)
            => (userAnswer?.Id ?? -1) == (CorrectAnswer?.Id ?? int.MinValue);

        public virtual object Clone()
        {
            var clone = (Question)MemberwiseClone();
            clone.Answers = Answers.Select(a => (Answer)a.Clone()).ToList();
            clone.CorrectAnswer = clone.Answers.FirstOrDefault(a => a.Id == CorrectAnswer?.Id);
            return clone;
        }

        public int CompareTo(Question other)
        {
            if (other is null) return 1;
            int byMark = Mark.CompareTo(other.Mark);
            return byMark != 0 ? byMark : string.Compare(Body, other.Body, StringComparison.Ordinal);
        }

        public override string ToString() => $"{Header}: {Body} ({Mark} mark)";
    }

}
