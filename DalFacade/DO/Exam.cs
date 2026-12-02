using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DO
{

    public record Exam(int examId, QuestionTopic examTopic, DateTime examDate, int numberOfQuestions)
    {
        public Exam() : this(0, 0,DateTime.Now,0)
        {

        }
    }

}
