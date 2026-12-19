using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Student 
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int ExamId { get; set; }
        public int Grade { get; set; }
        public List<QuestionForStudent> questionsForStudent { get; set; }= new List<QuestionForStudent>();
        public override string ToString() => this.ToStringProperty();
    }
}
