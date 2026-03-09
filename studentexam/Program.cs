using StudentExam.Models;
using StudentExam.Utils; // Add this to use Logger

namespace StudentExam
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Exam System ===");

            // Create a student (fix unused Student class)
            var student = new Student("Karol"); // Use your name or prompt for it

            var subject = new Subject("Software Engineering", "SE101");

            // QuestionList with separate log file
            var questions = new QuestionList("question_log.txt");

            // Always add hardcoded questions (remove file check to avoid empty list bug)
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

            var q3 = new ChooseAllQuestion(
                "Which are OOP principles?",
                4,
                "Select all that apply",
                new AnswerList
                {
                    new Answer("Encapsulation", true),
                    new Answer("Inheritance", true),
                    new Answer("Polymorphism", true),
                    new Answer("Compilation", false)
                });

            questions.Add(q1);
            questions.Add(q2);
            questions.Add(q3);

            // Exams
            var practice = new PracticeExam(subject, questions, TimeSpan.FromMinutes(30))
            {
                Title = "Practice Exam"
            };

            var finalExam = new FinalExam(subject, questions, TimeSpan.FromMinutes(60))
            {
                Title = "Final Exam"
            };

            // Subscribe to event (fix unused event)
            practice.ExamStarted += student.OnExamStarted;
            finalExam.ExamStarted += student.OnExamStarted;

            // Menu (unchanged)
            Console.WriteLine("\nChoose Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");
            Console.Write("Your choice: ");

            string? choice = Console.ReadLine();

            Exam selectedExam = choice == "1" ? practice : (choice == "2" ? finalExam : practice);

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("Invalid choice. Defaulting to Practice Exam.");
            }

            selectedExam.Mode = ExamMode.Starting;
            selectedExam.ShowExam();

            // Log completion (utilize Logger)
            Logger.Log("exam_log.txt", $"Exam '{selectedExam.Title}' completed for student {student.Name}.");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}