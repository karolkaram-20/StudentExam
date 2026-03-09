using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentExam.Models
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string body, int marks, string header, AnswerList answers)
            : base(body, marks, header)
        {
            if (answers == null) throw new ArgumentNullException(nameof(answers));
            Answers = answers; // Allow multiple corrects
        }

        public override void Display()
        {
            Console.WriteLine(Body + " (Select all that apply, e.g., 1,3)");
            int i = 1;
            foreach (var a in Answers)
            {
                Console.WriteLine($"{i++}) {a.Text}");
            }
        }

        public override bool IsUserAnswerCorrect(string userInput)
        {
            var selectedStr = userInput.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var selected = new HashSet<int>();
            foreach (var s in selectedStr)
            {
                if (!int.TryParse(s, out int idx) || idx < 1 || idx > Answers.Count || !selected.Add(idx))
                    return false; // Invalid or duplicate
            }

            var correctIndices = Answers.Select((a, i) => a.IsCorrect ? i + 1 : 0).Where(x => x > 0).ToHashSet();

            // Check exact match: all correct selected, no extras
            return selected.SetEquals(correctIndices);
        }

        public override object Clone()
        {
            return (ChooseAllQuestion)base.Clone();
        }
    }
}