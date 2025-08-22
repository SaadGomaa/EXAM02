using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class Q_MCQ : Question
    {
        public Answer[] AnswerList { get; set; }
        public Answer CorrectAnswer { get; set; }

        public Q_MCQ(string Header, string Body, double Mark, Answer[] AnswerList, int correctAnswerIndex)
            : base(Header, Body, Mark)
        {
            this.AnswerList = AnswerList;
            CorrectAnswer = AnswerList[correctAnswerIndex - 1]; 
        }

        public override void Display()
        {
            Console.WriteLine($"Question: {Body}");
            Console.WriteLine($"Mark: {Mark}");
            for (int i = 0; i < AnswerList.Length; i++)
            {
                Console.WriteLine($"{AnswerList[i]}");
            }
        }

        public bool IsCorrect(int studentAnswerIndex)
        {
            if (studentAnswerIndex < 1 || studentAnswerIndex > AnswerList.Length)
                return false;

            return AnswerList[studentAnswerIndex - 1].AnswerID == CorrectAnswer.AnswerID;
        }
    }

}
