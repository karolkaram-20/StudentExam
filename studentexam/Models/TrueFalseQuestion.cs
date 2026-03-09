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
            Answers.Add(new Answer("True", correctAnswer));
            Answers.Add(new Answer("False", !correctAnswer));
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }

        public override bool IsUserAnswerCorrect(string userInput)
        {
            if (int.TryParse(userInput.Trim(), out int index) && index == 1 || index == 2)
            {
                return Answers[index - 1].IsCorrect;
            }
            return false; // Invalid input
        }

        public override object Clone()
        {
            var cloned = (TrueFalseQuestion)base.Clone();
            cloned.CorrectAnswer = CorrectAnswer;
            return cloned;
        }
    }
}