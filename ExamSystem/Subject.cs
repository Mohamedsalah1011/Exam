using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamSystem
{
    public class Subject : IComparable<Subject>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Exam Exam { get; private set; }


        public Subject(int id, string name)
        {
            Id = id;
            Name = name ?? string.Empty;
        }


        public void CreateExam(Exam exam)
        {
            Exam = exam;
        }


        public int CompareTo(Subject other)
        {
            if (other is null) return 1;
            int byName = string.Compare(Name, other.Name, StringComparison.Ordinal);
            return byName != 0 ? byName : Id.CompareTo(other.Id);
        }


        public override string ToString() => $"Subject[{Id}] {Name}";
    }


  
    public record UserAnswer(Question Question, Answer Selected, bool IsRight);
}

