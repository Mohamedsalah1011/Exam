using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class Answer : ICloneable
    {
        public int Id { get; set; }
        public string Text { get; set; }

        public Answer() : this(0, string.Empty) { }
        public Answer(int id, string text)
        {
            Id = id;
            Text = text ?? string.Empty;
        }
        public override string ToString() => $"[{Id}] {Text}";
        public object Clone() => new Answer(Id, Text);
    }
}
