using System;
using System.Collections.Generic;
using StudentExam.Utils; // Assume using Logger

namespace StudentExam.Models
{
    public class QuestionList : List<Question>
    {
        private readonly string _logFilePath;

        public QuestionList(string logFilePath)
        {
            _logFilePath = logFilePath;
        }

        public new void Add(Question question)
        {
            base.Add(question);
            // Log addition (existing)
            Logger.Log(_logFilePath, $"Added question: {question.Header}");
        }

        // Removed LoadFromFile() to avoid the empty list bug
    }
}