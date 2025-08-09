using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integrated_exam_model_management
{
    internal class Exam
    {
        public DateTime ExamDate { get; set; }
        public int numberOfQuestions { get; set; }
        public double Mark = 0;
        public double MarkofExam =0;
        public Exam(DateTime examDate, int numberOfQuestions, double mark, double markofExam)
        {
            ExamDate = examDate;
            this.numberOfQuestions = numberOfQuestions;
            Mark = mark;
            MarkofExam = markofExam;
        }
      
        public void stsrtExam(Questionslist questionslist)
        {
            numberOfQuestions = questionslist.Questionone.Count + questionslist.TrueOrFalseQuestion.Count + questionslist.MultipleChoiceQuestion.Count;

            Console.WriteLine("==================Start Exam============:");
            Console.WriteLine("Welcome to the Exam!");
            Console.WriteLine($"Exam Date: {ExamDate.ToShortDateString()}");
            Console.WriteLine($"Number of Questions: {numberOfQuestions}");
            Console.WriteLine("Please answer the following questions:");
            Console.WriteLine("--------------------------------------------------");
        }
        internal class DisplayExamDetails: Exam
        {
            public DisplayExamDetails(DateTime examDate, int numberOfQuestions, double mark, double markofExam) : base(examDate, numberOfQuestions, mark, markofExam)
            {
            }
            public void displayExamquestions(Questionslist questionslist,Questionone questionone, TrueOrFalseQuestion trueOrFalseQuestion, MultipleChoiceQuestion multipleChoiceQuestion)
            {

                foreach (var question in questionslist.Questionone)
                {
                    Console.WriteLine($"[Questionone] Exam Date: {ExamDate.ToShortDateString()}");
                    Console.WriteLine($"level: {question.Level}| mark: {question.Mark}");
                    Console.WriteLine($"question: {question.Body}");
                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        Console.WriteLine($"Option {i + 1}: {question.Options[i]}");
                    }
                    Console.Write("choice the corect answer:");
                    string answer = Console.ReadLine();
                    Console.WriteLine($"Your answer: {question.Answer}");
                    if (answer == question.Answer)
                    {
                        Console.WriteLine("Correct answer!");
                        Console.WriteLine($"You earned {question.Mark} marks.");
                        Mark += question.Mark; 
                    }
                    else
                    {
                        Console.WriteLine("Incorrect answer.");
                    }
                    Console.WriteLine("--------------------------------------------------");
                }

                foreach (var question in questionslist.TrueOrFalseQuestion)
                {
                    Console.WriteLine($"[TrueOrFalseQuestion] Exam Date: {ExamDate.ToShortDateString()}");
                    Console.WriteLine($"level: {question.Level} || mark: {question.Mark}");
                    Console.WriteLine($"question: {question.Body}");
                    Console.Write("choice the corect answer:");
                    string answer = Console.ReadLine();
                    Console.WriteLine($"Your answer: {question.Answer}");
                    if (answer == question.Answer)
                    {
                        Console.WriteLine("Correct answer!");
                        Console.WriteLine($"You earned {question.Mark} marks.");
                        Mark += question.Mark;
                    }
                    else
                    {
                        Console.WriteLine("Incorrect answer.");
                    }
                    Console.WriteLine("--------------------------------------------------");
                }
                foreach (var question in questionslist.MultipleChoiceQuestion)
                {
                    Console.WriteLine($"[MultipleChoiceQuestion] Exam Date: {ExamDate.ToShortDateString()}");
                    Console.WriteLine($"level: {question.Level} || mark: {question.Mark}");
                    Console.WriteLine($"question: {question.Body}");
                    for (int i = 0; i < question.Options.Count; i++)
                    {
                        Console.WriteLine($"Option {i + 1}: {question.Options[i]}");
                    }
                    Console.Write("choice the corect answer 1:");
                    string answer1 = Console.ReadLine();
                    Console.Write("choice the corect answer 2:");
                    string answer2 = Console.ReadLine();
                    Console.WriteLine($"Your answer: {question.Answer}");
                    if (question.Answer.Contains(answer1) && question.Answer.Contains(answer2) && answer1 != answer2)
                    {
                        Console.WriteLine("Correct answer!");
                        Console.WriteLine($"You earned {question.Mark} marks.");
                        Mark += question.Mark;
                    }
                    else
                    {
                        Console.WriteLine("Incorrect answer.");
                    }
                    Console.WriteLine("--------------------------------------------------");
                }
                MarkofExam = Mark;
            }
        }
    }
}
 
 
            
        
