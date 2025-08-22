using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class Answer
    {
        public int AnswerID {  get; set; }
        public string AnswerText { get; set; }
        public Answer(int AnswerID, string AnswerText)
        {
            this.AnswerID = AnswerID;
            this.AnswerText = AnswerText;
        }
        public override string ToString()
        {
            return $"{AnswerID}=>  {AnswerText}";
        }
    }
}

