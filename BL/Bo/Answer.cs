using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Bo
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public int QuestionId { get; set; }
        public string AnswerContent { get; set; }
        public bool CorrectAns { get; set; }

        public override string ToString() => this.ToStringProperty();
    }
}
