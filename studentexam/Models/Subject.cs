using System;

namespace StudentExam.Models
{
    public class Subject
    {
        public string Name { get; set; }
        public string Code { get; set; }

        public Subject(string name, string code)
        {
            Name = name;
            Code = code;
        }

        public override string ToString()
        {
            return $"{Name} ({Code})";
        }
    }
}