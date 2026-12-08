using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bo
{
    public class Question
    {
        public int questionId { get; set; }
        public QuestionTopic questionTopic { get; set; }
        public string QuestionContent { get; set; }
        public int CorrectAnsId { get; set; }
        public List<Answer> answerList { get; set; }

        public override string ToString() => this.ToStringProperty();

    }
}
