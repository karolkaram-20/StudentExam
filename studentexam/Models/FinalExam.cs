using System;

namespace StudentExam.Models
{
    public class FinalExam : Exam
    {
        private QuestionList<Question> qList;
        private TimeSpan timeSpan;

        public FinalExam(Subject subject, QuestionList questions, TimeSpan duration)
            : base(subject, questions, duration)
        {
        }

        public FinalExam(Subject subject, QuestionList<Question> qList, TimeSpan timeSpan)
        {
            Subject = subject;
            this.qList = qList;
            this.timeSpan = timeSpan;
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== {Title} (Final) ===");
            Console.WriteLine($"Subject: {Subject} | Duration: {Duration} | Questions: {NumberOfQuestions}");
            Console.WriteLine("Note: Final exam will not show correct answers now.\n");

            foreach (var q in Questions)
            {
                Console.WriteLine(q.Header);
                q.Display();
                Console.Write("Your answer (recorded): ");
                var answer = Console.ReadLine() ?? string.Empty;
                StudentAnswers[q.Id] = answer;
                Console.WriteLine();
            }

            Mode = ExamMode.Finished;
            Console.WriteLine("Exam finished. Answers recorded. (Correct answers withheld for Final exam.)");
        }
    }
}