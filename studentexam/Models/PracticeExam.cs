using System;
using System.Linq;

namespace StudentExam.Models
{
    public class PracticeExam : Exam
    {
        private QuestionList<Question> qList;
        private TimeSpan timeSpan;

        public PracticeExam(Subject subject, QuestionList questions, TimeSpan duration)
            : base(subject, questions, duration)
        {
        }

        public PracticeExam(Subject subject, QuestionList<Question> qList, TimeSpan timeSpan)
        {
            Subject = subject;
            this.qList = qList;
            this.timeSpan = timeSpan;
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== {Title} (Practice) ===");
            Console.WriteLine($"Subject: {Subject} | Duration: {Duration} | Questions: {NumberOfQuestions}");
            Console.WriteLine("Starting exam. You will see correct answers at the end.\n");

            foreach (var q in Questions)
            {
                Console.WriteLine(q.Header);
                q.Display();
                Console.Write("Your answer: ");
                var answer = Console.ReadLine() ?? string.Empty;
                StudentAnswers[q.Id] = answer;
                Console.WriteLine();
            }

            Mode = ExamMode.Finished;
            Console.WriteLine("Exam finished. Correct answers:");
            var corrections = BuildCorrectionDictionary();
            foreach (var q in Questions)
            {
                Console.WriteLine(q.ToString());
                Console.WriteLine($"Correct: {corrections[q.Id]}");
                Console.WriteLine($"Your answer: {StudentAnswers[q.Id]}");
                Console.WriteLine();
            }
        }
    }
}