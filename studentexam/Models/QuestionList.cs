using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace StudentExam.Models
{
    // Generic constraint: only allow Question derivatives
    public class QuestionList<T> : List<T> where T : Question
    {
        private readonly string _logFilePath;

        public QuestionList(string logFilePath)
        {
            _logFilePath = logFilePath ?? $"questions_{Guid.NewGuid()}.log";
            // ensure file exists
            try
            {
                using var sw = new StreamWriter(_logFilePath, true, Encoding.UTF8);
                sw.WriteLine($"--- QuestionList created at {DateTime.Now} ---");
            }
            catch { /* swallow for simplicity */ }
        }

        public new void Add(T item)
        {
            base.Add(item);
            LogQuestion(item);
        }

        private void LogQuestion(T q)
        {
            try
            {
                using var sw = new StreamWriter(_logFilePath, true, Encoding.UTF8);
                sw.WriteLine($"{DateTime.Now:u} | {q.ToString()}");
                foreach (var a in q.Answers)
                    sw.WriteLine($"    - {a.Text} | correct: {a.IsCorrect}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unable to log question: {ex.Message}");
            }
        }
    }

    // For simpler usage in Program
    public class QuestionList : QuestionList<Question>
    {
        public QuestionList(string logFilePath) : base(logFilePath) { }
    }
}