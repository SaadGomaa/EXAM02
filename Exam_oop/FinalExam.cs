using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal class FinalExam:Exam
    {


        public FinalExam(int Time, int NumberOfQuestions) : base(Time, NumberOfQuestions)
        {
        }

        public override void ShowExam()
        {
            List<(Question question, int studentAnswer)> studentAnswers = new();

            double totalMarks = 0;
            double studentScore = 0;

            DateTime startTime = DateTime.Now;

            foreach (var question in Questions)
            {
                question.Display();
                Console.Write("Your Answer (enter the number): ");
                string? input = Console.ReadLine();

                int studentAnswer;
                if (!int.TryParse(input, out studentAnswer))
                {
                    Console.WriteLine("Invalid answer. Skipping question.\n");
                    studentAnswers.Add((question, -1));
                    continue;
                }

                studentAnswers.Add((question, studentAnswer));
                Console.WriteLine();
            }

            DateTime endTime = DateTime.Now;
            TimeSpan duration = endTime - startTime;
            Console.Clear();
            Console.WriteLine($"Time Taken: {duration.Minutes} minutes and {duration.Seconds} seconds\n");
            Console.WriteLine("Correct Answers and Evaluation:");

            foreach (var (question, studentAnswer) in studentAnswers)
            {
                Console.WriteLine($"\nQuestion: {question.Body}");
                Console.WriteLine($"Mark: {question.Mark}");

                string studentAnswerText = "Invalid";
                string correctAnswerText = "Unknown";
                bool isCorrect = false;

                if (question is Q_TrueOrFalse tf)
                {
                    correctAnswerText = tf.IsCorrect(1) ? "True" : "False";
                    studentAnswerText = studentAnswer == 1 ? "True" : studentAnswer == 2 ? "False" : "Invalid";
                    isCorrect = tf.IsCorrect(studentAnswer);
                }
                else if (question is Q_MCQ mcq)
                {
                    correctAnswerText = mcq.CorrectAnswer.AnswerText;
                    if (studentAnswer >= 1 && studentAnswer <= mcq.AnswerList.Length)
                        studentAnswerText = mcq.AnswerList[studentAnswer - 1].AnswerText;

                    isCorrect = mcq.IsCorrect(studentAnswer);
                }

                Console.WriteLine($"Your Answer: {studentAnswerText}");
                Console.WriteLine($"Correct Answer: {correctAnswerText}");
                Console.WriteLine($"Result: {(isCorrect ? " Correct" : "Wrong")}");

                totalMarks += question.Mark;
                if (isCorrect)
                    studentScore += question.Mark;
            }

            Console.WriteLine($"\nYour Final Score: {studentScore} / {totalMarks}");
        }



    }
}
