using System;
using StudentExam.Utils; // For logging if needed

namespace StudentExam.Models
{
    public class PracticeExam : Exam
    {
        public PracticeExam(Subject subject, QuestionList questions, TimeSpan duration)
            : base(subject, questions, duration)
        {
            // Removed unused second constructor and private fields
        }

        public override void ShowExam()
        {
            Console.WriteLine($"=== {Title} (Practice) ===");
            Console.WriteLine($"Subject: {Subject} | Duration: {Duration} | Questions: {NumberOfQuestions}");
            Console.WriteLine("Starting exam. You will see correct answers and score at the end.\n");

            // Stub for timer (future enhancement)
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

            // New: Compute score
            int totalScore = 0;
            int maxScore = Questions.Sum(q => q.Marks);
            Console.WriteLine("Exam finished. Results:");
            var corrections = BuildCorrectionDictionary();
            foreach (var q in Questions)
            {
                var userAns = StudentAnswers[q.Id];
                bool isCorrect = q.IsUserAnswerCorrect(userAns);
                totalScore += q.GetAwardedMarks(userAns);

                Console.WriteLine(q.ToString());
                Console.WriteLine($"Correct: {corrections[q.Id]}");
                Console.WriteLine($"Your answer: {userAns}");
                Console.WriteLine($"This question: {(isCorrect ? "Correct" : "Incorrect")} ({q.GetAwardedMarks(userAns)}/{q.Marks} marks)");
                Console.WriteLine();
            }

            Console.WriteLine($"Total Score: {totalScore}/{maxScore}");

            // Log score (utilize Logger)
            Logger.Log("exam_log.txt", $"Practice Exam score: {totalScore}/{maxScore}");
        }
    }
}