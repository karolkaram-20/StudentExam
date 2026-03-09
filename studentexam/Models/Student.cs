using System;

namespace StudentExam.Models
{
    public class Student
    {
        public string Name { get; set; }

        public Student(string name)
        {
            Name = name;
        }

        // method to be used as delegate subscriber
        public void OnExamStarted(Exam exam, Student s)
        {
            // if the event passes a specific student, it could be used; here we just notify
            Console.WriteLine($"[Notification to {Name}] Exam '{exam.Title}' for subject {exam.Subject} is starting now.");
        }
    }
}