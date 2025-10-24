
using Common2;
using Common2.Exam;

namespace OOPTest
{
    internal class Program
    {
       
        static void Main(string[] args)
        {
            
            var sub = new Subject(1, "OOP");
            var exam = new Practical();  
            sub.CreateExam(exam);
            sub.ShowSubjectExam();  

        }

    }
}
