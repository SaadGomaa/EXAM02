using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace Exam_oop
{
    internal abstract class Question
    {
        protected string Header { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }

        protected Question(string Header, string Body, double Mark) {
            this.Header = Header;
            this.Body = Body;
            this.Mark = Mark;
        }

        public abstract void Display();
    }
}
