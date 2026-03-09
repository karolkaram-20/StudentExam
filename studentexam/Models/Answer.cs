using System;

namespace StudentExam.Models
{
    public class Answer : ICloneable
    {
        public string Text { get; set; }
        public bool IsCorrect { get; set; }

        public Answer(string text, bool isCorrect)
        {
            Text = text;
            IsCorrect = isCorrect;
        }

        public override string ToString()
        {
            return $"{Text} {(IsCorrect ? "(correct)" : "")}";
        }

        public object Clone()
        {
            return new Answer(Text, IsCorrect);
        }
    }
}