using System;

namespace StudentExam.Models
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string body, int marks, string header, AnswerList answers)
            : base(body, marks, header)
        {
            if (answers == null) throw new ArgumentNullException(nameof(answers));
            Answers = answers;
            // Ensure exactly one correct
            int correctCount = Answers.Count(a => a.IsCorrect);
            if (correctCount != 1)
                throw new ArgumentException("ChooseOneQuestion must have exactly one correct answer.");
        }

        public override void Display()
        {
            Console.WriteLine(Body);
            int i = 1;
            foreach (var a in Answers)
            {
                Console.WriteLine($"{i++}) {a.Text}");
            }
        }

        public override bool IsUserAnswerCorrect(string userInput)
        {
            if (int.TryParse(userInput.Trim(), out int index) && index > 0 && index <= Answers.Count)
            {
                return Answers[index - 1].IsCorrect;
            }
            return false; // Invalid input
        }

        public override object Clone()
        {
            return (ChooseOneQuestion)base.Clone();
        }
    }
}