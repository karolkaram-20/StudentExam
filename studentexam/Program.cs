using StudentExam.Models;

namespace StudentExam
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Exam System ===");

            var subject = new Subject("Software Engineering", "SE101");

            var questions = new QuestionList("questions.txt");

            // Questions
            var q1 = new ChooseOneQuestion(
                "What is C#?",
                5,
                "MCQ Question",
                new AnswerList
                {
                    new Answer("Programming Language", true),
                    new Answer("Database", false),
                    new Answer("Operating System", false)
                });

            var q2 = new TrueFalseQuestion(
                "C# supports multiple inheritance of classes",
                3,
                "True / False Question",
                false);

            questions.Add(q1);
            questions.Add(q2);

            // Exams
            var practice = new PracticeExam(subject, questions, TimeSpan.FromMinutes(30))
            {
                Title = "Practice Exam"
            };

            var finalExam = new FinalExam(subject, questions, TimeSpan.FromMinutes(60))
            {
                Title = "Final Exam"
            };

            // Menu
            Console.WriteLine("\nChoose Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");
            Console.Write("Your choice: ");

            string? choice = Console.ReadLine();

            Exam selectedExam;

            if (choice == "1")
            {
                selectedExam = practice;
            }
            else if (choice == "2")
            {
                selectedExam = finalExam;
            }
            else
            {
                Console.WriteLine("Invalid choice. Defaulting to Practice Exam.");
                selectedExam = practice;
            }

            selectedExam.Mode = ExamMode.Starting;

            selectedExam.ShowExam();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}