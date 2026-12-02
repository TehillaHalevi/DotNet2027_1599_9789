using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bo
{
    public class Exam
    {
        public int ExamId { get; set; }
        public QuestionTopic ExamTopicId { get; set; }
        public DateTime ExamDate { get; set; }
        public int NumberOfQuestions { get; set; }

        public override string ToString() => this.ToStringProperty();

    }
}
