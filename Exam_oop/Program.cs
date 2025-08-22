namespace Exam_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject("", null);
            subject.CreateExam();
            Console.Clear();
            subject.Exam.ShowExam();


        }

    }
  
}
