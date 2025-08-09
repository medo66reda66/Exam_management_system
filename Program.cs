using static Integrated_exam_model_management.Exam;

namespace Integrated_exam_model_management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Questionslist questionslist = new Questionslist();
            questionslist.DisplayQuestions();
            Questionone questionone = new Questionone(new List<string> { }, "", "", "", 0);
            TrueOrFalseQuestion trueOrFalseQuestion = new TrueOrFalseQuestion("", "", "", 0);
            MultipleChoiceQuestion multipleChoiceQuestion = new MultipleChoiceQuestion(new List<string> { }, "", "", "", 0);
            DisplayExamDetails displayExamDetails = new DisplayExamDetails(DateTime.Now,0,0,0);

            Exam exam = new Exam(DateTime.Now, 0, 0, 0);
            exam.stsrtExam(questionslist);
         
                displayExamDetails.displayExamquestions(questionslist, questionone, trueOrFalseQuestion, multipleChoiceQuestion);

            Console.WriteLine("===============================================");
            Console.WriteLine("Exam completed!");
            Console.WriteLine($"Total Marks: {displayExamDetails.MarkofExam}");
            Console.WriteLine("Thank you for participating in the exam!");
            Console.WriteLine("=======Exam End=======");
        }
    }
}
