using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Integrated_exam_model_management
{
    internal class Questionslist
    {
        public List<Questions> AllQuestions = new List<Questions>(10);
        public List<Questionone> Questionone = new List<Questionone>(10);
        public List<TrueOrFalseQuestion> TrueOrFalseQuestion = new List<TrueOrFalseQuestion>(10);
        public List<MultipleChoiceQuestion> MultipleChoiceQuestion = new List<MultipleChoiceQuestion>(10);
       
        internal void DisplayQuestions()
        {
            Console.Write("how many questions you want: ");
            int numberOfQuestions = Convert.ToInt32(Console.ReadLine());
            do
            {
                Console.WriteLine("type of questions you want");
                Console.WriteLine("[1]-Chosse one questions");
                Console.WriteLine("[2]-True or False");
                Console.WriteLine("[3]-MultipleChoice questions");
                Console.WriteLine("choose numper between (1,2,3)");
                int Choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("--------------------------------------------------");
                switch (Choice)
                {
                    case 1:
                        Questionone questionone = new Questionone(new List<string> {"m" }, "m", "m", "m", 0);
                        questionone.Display();
                        Questionone.Add(questionone);
                        Console.WriteLine("Question one added successfully!");
                        Console.WriteLine("--------------------------------------------------");
                        break;
                    case 2:
                        TrueOrFalseQuestion trueOrFalseQuestion = new TrueOrFalseQuestion("m", "m", "m", 0);
                        trueOrFalseQuestion.Display();
                        TrueOrFalseQuestion.Add(trueOrFalseQuestion);
                        Console.WriteLine("True or False question added successfully!");
                        Console.WriteLine("--------------------------------------------------");
                        break;
                    case 3:
                        MultipleChoiceQuestion multipleChoiceQuestion = new MultipleChoiceQuestion(new List<string> { }, "m", "m", "m", 0);
                        multipleChoiceQuestion.Display();
                        MultipleChoiceQuestion.Add(multipleChoiceQuestion);
                        Console.WriteLine("Multiple Choice question added successfully!");
                        Console.WriteLine("--------------------------------------------------");
                        break;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        continue;
                }
                numberOfQuestions -= 1;
            } while (numberOfQuestions > 0);
        }
    }
 }

