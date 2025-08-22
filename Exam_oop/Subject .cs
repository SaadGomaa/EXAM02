using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exam_oop
{
    internal  class Subject
    {
        public string SubjectName { get; set; }
        public Exam Exam { get; set; }

        public Subject(string SubjectName, Exam Exam)
        {
            this.SubjectName = SubjectName;
            this.Exam = Exam;
        }
        public void CreateExam()
        {
            Console.WriteLine("Please Enter The Type of Exam You Want To Create(1 For Practical or 2 For Final)");
            int examType;
            while (!int.TryParse(Console.ReadLine(), out examType) || (examType != 1 && examType != 2))
            {
                Console.WriteLine("Invalid input. Please enter 1 for Practical or 2 for Final.");
            }

            int Minutes;
            Console.WriteLine("Please Enter The Time of Exam in Minutes:");
            while (!int.TryParse(Console.ReadLine(), out Minutes))
            {
                Console.WriteLine("Invalid input. Please enter a valid number for time.");
            }

            int numQuestions;
            Console.WriteLine("Please Enter The Number of Questions:");
            while (!int.TryParse(Console.ReadLine(), out numQuestions) || numQuestions <= 0)
            {
                Console.WriteLine("Invalid input. Please enter a valid number of questions.");
            }
            Exam exam = examType == 1 ? new PracticalExam(Minutes, numQuestions) : new FinalExam(Minutes, numQuestions);

            for (int i = 0; i < numQuestions; i++)
            {
                Console.Clear();
                Console.WriteLine($"Creating Question #{i + 1}...");

                int qType;

                if (exam is PracticalExam)
                {
                    Console.WriteLine("The Practical exam consists only of true or false questions..");
                    qType = 1;
                }
                else
                {
                    Console.WriteLine($"Please Choose The Type of Question #{i + 1} (1 For True Or False or 2 for MCQ):");
                    while (!int.TryParse(Console.ReadLine(), out qType) || (qType != 1 && qType != 2))
                    {
                        Console.WriteLine("Invalid input. Please enter 1 for True/False or 2 for MCQ.");
                    }
                }

                Console.WriteLine("Enter Question Body:");
                string? body = Console.ReadLine();

                double mark;
                Console.WriteLine("Enter Question Mark:");
                while (!double.TryParse(Console.ReadLine(), out mark) || mark <= 0)
                {
                    Console.WriteLine("Invalid input. Please enter a valid mark.");
                }

                if (qType == 1)
                {
                    Console.WriteLine("Enter the correct answer (1 for True, 2 for False):");
                    int answer;
                    while (!int.TryParse(Console.ReadLine(), out answer) || (answer != 1 && answer != 2))
                    {
                        Console.WriteLine("Invalid input. Please enter 1 for True or 2 for False.");
                    }

                    bool correctAnswer = answer == 1;
                    exam.AddQuestion(new Q_TrueOrFalse(null, body, mark, correctAnswer));
                }
                else
                {
                    Answer[] answers = new Answer[4];
                    for (int j = 0; j < 4; j++)
                    {
                        Console.WriteLine($"Enter text for choice #{j + 1}:");
                        string? answerText = Console.ReadLine();
                        answers[j] = new Answer(j + 1, answerText);
                    }

                    Console.WriteLine("Enter the number of the correct answer:");
                    int correctAnswerNumber;
                    while (!int.TryParse(Console.ReadLine(), out correctAnswerNumber) || correctAnswerNumber < 1 || correctAnswerNumber > 4)
                    {
                        Console.WriteLine("Invalid input. Enter a valid choice number.");
                    }

                    exam.AddQuestion(new Q_MCQ(null, body, mark, answers, correctAnswerNumber));
                }
            }


            this.Exam = exam;
        }



    }
}
