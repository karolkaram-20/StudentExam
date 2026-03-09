using StudentExam.Models;
using System;
using System.Collections.Generic;

namespace StudentExam.Models
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public Guid Id { get; private set; }
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }

        protected Question(string body, int marks, string header) : this()
        {
            Body = body;
            Marks = marks;
            Header = header;
            Answers = new AnswerList();
        }

        protected Question() // base chaining constructor
        {
            Id = Guid.NewGuid();
        }

        public abstract void Display();

        public virtual object Clone()
        {
            // deep clone
            var cloned = (Question)MemberwiseClone();
            cloned.Answers = (AnswerList)Answers.Clone();
            cloned.Id = Guid.NewGuid();
            return cloned;
        }

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return Marks.CompareTo(other.Marks);
        }

        public override string ToString()
        {
            return $"[{Id}] {Header} - {Body} ({Marks} marks)";
        }

        public override bool Equals(object obj)
        {
            if (obj is Question q)
                return Id.Equals(q.Id);
            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}