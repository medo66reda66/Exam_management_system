using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Integrated_exam_model_management
{
    internal class Questions
    {
        public Questions(string answer, string level, string body, double mark)
        {
            Answer = answer;
            Level = level;
            Body = body;
            Mark = mark;
        }
        public string Answer { get; set; }
        public string Level { get; set; }
        public string Body { get; set; }
        public double Mark { get; set; }
      
        
    }
    internal class Questionone : Questions
    {
        public Questionone(List<string> options,string answer, string level, string body, double mark): base(answer, level, body, mark)
        {
            Options = options;
        }
        internal List<string> Options { get; set; }
        internal  void Display()
        {
            Console.Write("inter question level: ");
             Level = Console.ReadLine();
            Console.Write("inter question body: ");
             Body = Console.ReadLine();
            Console.Write("inter the chosse numper 1: ");
            string choose1 = Console.ReadLine();
            Console.Write("inter the chosse numper 2: ");
            string choose2 = Console.ReadLine();
            Console.Write("inter the chosse numper 3: ");
            string choose3 = Console.ReadLine();
            Console.Write("inter the chosse numper 4: ");
            string choose4 = Console.ReadLine();
            Console.Write("inter question mark: ");
             Mark = Convert.ToInt32(Console.ReadLine());
            Console.Write("question answer: ");
            Answer = (Console.ReadLine());
            Options = new List<string> { choose1, choose2, choose3, choose4 };
        }
    }
    internal class TrueOrFalseQuestion: Questions
    {
        public TrueOrFalseQuestion(string answer, string level, string body, double mark) : base(answer, level, body, mark)
        {
        }
        internal  void Display()
        {
            Console.Write("inter question level: ");
             Level = Console.ReadLine();
            Console.Write("inter question body: ");
             Body = Console.ReadLine();
            Console.Write("inter question mark: ");
             Mark = Convert.ToInt32(Console.ReadLine());
            Console.Write("question answer:(true/false): ");
             Answer = (Console.ReadLine());
        }
    }
    internal class MultipleChoiceQuestion : Questions
    {
        public MultipleChoiceQuestion(List<string> options, string answer, string level, string body, double mark) : base(answer, level, body, mark)
        {
            Options = options;

        }
        internal List<string> Options { get; set; }
        internal  void Display()
        {
            Console.Write("inter question level: ");
            Level = Console.ReadLine();
            Console.Write("inter question body: ");
            Body = Console.ReadLine();
            Console.Write("inter the chosse numper 1: ");
            string choose1 = Console.ReadLine();
            Console.Write("inter the chosse numper 2: ");
            string choose2 = Console.ReadLine();
            Console.Write("inter the chosse numper 3: ");
            string choose3 = Console.ReadLine();
            Console.Write("inter the chosse numper 4: ");
            string choose4 = Console.ReadLine();
            Console.Write("inter question mark: ");
             Mark = Convert.ToInt32(Console.ReadLine());
            Console.Write("question answer 1: ");
            string Answer1 = Console.ReadLine();
            Console.Write("question answer 2: ");
            string Answer2 = (Console.ReadLine());
            Answer= $"{Answer1}, {Answer2}";
            Options = new List<string> { choose1, choose2, choose3, choose4 };
        }
    }
}
