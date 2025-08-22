using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; } = new List<Question>();


        public Exam(int Time, int NumberOfQuestions)
        {
            this.Time = Time;
            this.NumberOfQuestions = NumberOfQuestions;
        }

        public void AddQuestion(Question q)
        {
            if (Questions.Count < NumberOfQuestions)
                Questions.Add(q);
        }
        public abstract void ShowExam();
     



    }
}
