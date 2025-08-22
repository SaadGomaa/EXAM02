using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class Q_TrueOrFalse : Question
    {
        private Answer CorrectAnswer { get; set; }

        public Q_TrueOrFalse(string Header, string Body, double Mark, bool correctBool)
            : base(Header, Body, Mark)
        {
            CorrectAnswer = new Answer(correctBool ? 1 : 2, correctBool ? "True" : "False");
        }

        public override void Display()
        {
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Mark: {Mark}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }

        public bool IsCorrect(int studentAnswer)
        {
            return studentAnswer == CorrectAnswer.AnswerID;
        }
    }
}
