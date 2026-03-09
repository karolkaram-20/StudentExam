using System;
using System.Collections.Generic;

namespace StudentExam.Models
{
    public class AnswerList : List<Answer>, ICloneable
    {
        public object Clone()
        {
            var copy = new AnswerList();
            foreach (var a in this)
                copy.Add((Answer)a.Clone());
            return copy;
        }
    }
}