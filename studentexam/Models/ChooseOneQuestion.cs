using StudentExam.Models;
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
            // ensure exactly one correct
            int correctCount = 0;
            foreach (var a in answers) if (a.IsCorrect) correctCount++;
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

        public override object Clone()
        {
            var cloned = (ChooseOneQuestion)base.Clone();
            return cloned;
        }
    }
}