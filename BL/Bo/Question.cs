using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Question
    {
        public int QuestionId { get; set; }
        public QuestionTopic questionTopic { get; set; }
        public string QuestionContent { get; set; }
        public int CorrectAnsId { get; set; }
        public List<Answer> AnswerList { get; set; }

        public override string ToString() => this.ToStringProperty();

    }
}
