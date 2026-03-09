using StudentExam.Models;
using System;

namespace StudentExam.Models
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string body, int marks, string header, AnswerList answers)
            : base(body, marks, header)
        {
            if (answers == null) throw new ArgumentNullException(nameof(answers));
            Answers = answers;
            // allow multiple corrects
        }

        public override void Display()
        {
            Console.WriteLine(Body + " (Select all that apply)");
            int i = 1;
            foreach (var a in Answers)
            {
                Console.WriteLine($"{i++}) {a.Text}");
            }
        }

        public override object Clone()
        {
            var cloned = (ChooseAllQuestion)base.Clone();
            return cloned;
        }
    }
}