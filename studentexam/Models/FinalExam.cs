using System;
using StudentExam.Utils; // For logging

namespace StudentExam.Models
{
    public class FinalExam : Exam
    {
        public FinalExam(Subject subject, QuestionList questions, TimeSpan duration)
            : base(subject, questions, duration)
        {
            // Removed unused second constructor and private fields
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== {Title} (Final) ===");
            Console.WriteLine($"Subject: {Subject} | Duration: {Duration} | Questions: {NumberOfQuestions}");
            Console.WriteLine("Note: Final exam will not show correct answers or score now.\n");

            // Stub for timer
            var startTime = DateTime.Now;

            foreach (var q in Questions)
            {
                Console.WriteLine(q.Header);
                q.Display();
                Console.Write("Your answer (enter number(s)): "); // Clarified prompt
                var answer = Console.ReadLine() ?? string.Empty;
                StudentAnswers[q.Id] = answer;
                Console.WriteLine();
            }

            if (DateTime.Now - startTime > Duration)
            {
                Console.WriteLine("Warning: Time exceeded!");
            }

            Mode = ExamMode.Finished;

            // New: Compute score internally but don't show; log it instead
            int totalScore = 0;
            int maxScore = Questions.Sum(q => q.Marks);
            foreach (var q in Questions)
            {
                totalScore += q.GetAwardedMarks(StudentAnswers[q.Id]);
            }

            Console.WriteLine("Exam finished. Answers recorded. (Results withheld for Final exam.)");

            // Log score (utilize Logger)
            Logger.Log("exam_log.txt", $"Final Exam score: {totalScore}/{maxScore} (withheld from user)");
        }
    }
}