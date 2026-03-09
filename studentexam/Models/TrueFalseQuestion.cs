using StudentExam.Models;
using System;

namespace StudentExam.Models
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string body, int marks, string header, bool correctAnswer)
            : base(body, marks, header)
        {
            CorrectAnswer = correctAnswer;
            // populate answers representation
            Answers.Add(new Answer("True", correctAnswer));
            Answers.Add(new Answer("False", !correctAnswer));
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }

        public override object Clone()
        {
            var cloned = (TrueFalseQuestion)base.Clone();
            cloned.CorrectAnswer = CorrectAnswer;
            return cloned;
        }
    }
}