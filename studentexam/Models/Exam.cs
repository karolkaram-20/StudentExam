using System;
using System.Collections.Generic;

namespace StudentExam.Models
{
    public enum ExamMode { Queued, Starting, Finished }

    public abstract class Exam : ICloneable
    {
        public string Title { get; set; } = string.Empty;

        public Subject? Subject { get; set; }

        public TimeSpan Duration { get; set; }

        // Initialize to a default, non-null QuestionList to avoid null refs.
        public QuestionList Questions { get; set; } = new QuestionList("questions_default.txt");

        public int NumberOfQuestions => Questions?.Count ?? 0;

        public Dictionary<Guid, string> StudentAnswers { get; set; } = new();

        public event Action<Exam, Student?>? ExamStarted;

        private ExamMode _mode = ExamMode.Queued;
        public ExamMode Mode
        {
            get => _mode;
            set
            {
                _mode = value;
                if (_mode == ExamMode.Starting)
                {
                    OnExamStarted();
                }
            }
        }

        // Primary ctor - if 'questions' is null we default to a new list (prevents NRE).
        protected Exam(Subject subject, QuestionList? questions, TimeSpan duration)
        {
            Subject = subject ?? new Subject("Unknown", "N/A");
            Questions = questions ?? new QuestionList("questions_default.txt");
            Duration = duration;
        }

        protected Exam() { }

        protected virtual void OnExamStarted()
        {
            ExamStarted?.Invoke(this, null);
        }

        public abstract void ShowExam();

        public virtual object Clone()
        {
            var cloned = (Exam)MemberwiseClone();
            // shallow clone ok for now; StudentAnswers gets a new dictionary
            cloned.StudentAnswers = new Dictionary<Guid, string>();
            return cloned;
        }

        public virtual Dictionary<Guid, string> BuildCorrectionDictionary()
        {
            var dict = new Dictionary<Guid, string>();
            if (Questions == null) return dict;
            foreach (var q in Questions)
            {
                var corrects = new List<string>();
                foreach (var a in q.Answers)
                    if (a.IsCorrect) corrects.Add(a.Text);
                dict[q.Id] = string.Join(", ", corrects);
            }
            return dict;
        }
    }
}