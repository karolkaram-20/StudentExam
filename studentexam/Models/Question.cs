using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentExam.Models
{
    public abstract class Question : ICloneable
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Body { get; set; } = string.Empty;
        public int Marks { get; set; }
        public string Header { get; set; } = string.Empty;
        public AnswerList Answers { get; set; } = new AnswerList();

        protected Question(string body, int marks, string header)
        {
            Body = body;
            Marks = marks;
            Header = header;
        }

        public abstract void Display();

        // New: Check if user input (option numbers) is correct
        public abstract bool IsUserAnswerCorrect(string userInput);

        // New: Get awarded marks (full if correct, 0 otherwise)
        public int GetAwardedMarks(string userInput)
        {
            return IsUserAnswerCorrect(userInput) ? Marks : 0;
        }

        public override string ToString()
        {
            return $"{Header}\n{Body}\n{string.Join("\n", Answers.Select((a, i) => $"{i + 1}) {a.Text}"))}";
        }

        public virtual object Clone()
        {
            var cloned = (Question)MemberwiseClone();
            cloned.Answers = (AnswerList)Answers.Clone();
            return cloned;
        }
    }
}