using BlApi;
using Bo;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Bo.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class QuestionImplementation : IQuestion
    {
        private DalApi.IDal s_dal = DalApi.Factory.Get;
        public int Create(Bo.Question question)
        {
            //בודקת אם יש כמה תשובות נכונות זורקת שגיאה
            int count = 0;
            for (int i = 0; i < question.answerList.Count; i++)
                if (question.answerList[i].CorrectAns)
                    count++;
            if (count != 1)
                throw new BlInvalidCorrectAnsCountException("BlInvalidCorrectAnsCount");
            //יוצרת שאלה חדשה כשעדין אין לנו את המזהה של התשובה הנכונה(עושה את זה עם הפונקצית המרה לrecord)
            int questionId = s_dal.Question.Create(Bo.Tools.ConvertToRecord<Bo.Question, DO.Question>(question));
            //מקבלת את השאלה כאוביקט כדי שאחר כך נוכל לעדכן את המזההה של התשובה הנכונה 
            DO.Question newQuestion = s_dal.Question.Read(questionId);
            // עוברת על הרשימה של התשובות שקיבל מכניס אותם לרשימה של התשובות ושומר את המזהה של התשובה הנכונה(לפי המזהה הרץ)
            int correctAnsId = 0;
            for (int i = 0; i < question.answerList.Count; i++)
            {
                int answerId = s_dal.Answer.Create(Bo.Tools.ConvertToRecord<Bo.Answer, DO.Answer>(question.answerList[i]));
                if(question.answerList[i].CorrectAns)
                    correctAnsId= answerId;
            }
            //משנה את המזהה של התשובה הנכונה לפי מה שמצא קודם
            newQuestion= newQuestion with {correctAnsId= correctAnsId };
            s_dal.Question.Update(newQuestion);
            return newQuestion.questionId;
        }
        public void Delete(int id)
        {
            //מקבל מהרשימה של התשובות את כל התשובות שהמזהה שאלה שלהם זהה לquestionId(id שקיבל)
            List<DO.Answer> answers = s_dal.Answer.ReadAll((DO.Answer ans) => { return ans.questionId == id; });
            //מוחק את התשובות שקיבל עם הלquestionId
            foreach (DO.Answer answer in answers)
            {
                s_dal.Answer.Delete(answer.answerId);
            }
            //מוחק גם את השאלה עצמה
            s_dal.Question.Delete(id);
        }
        public Bo.Question? Read(int id)
        {
           DO.Question dQ = s_dal.Question.Read(id);
           if (dQ == null)
                return null;
            Bo.Question bQ = Bo.Tools.ConvertToQuestionClass(dQ);
            List<DO.Answer> answers = s_dal.Answer.ReadAll((DO.Answer ans) => { return ans.questionId == id; });
            bQ.answerList = new List<Bo.Answer>();
            foreach (DO.Answer answer in answers)
            {
                bQ.answerList.Add(Bo.Tools.ConvertToAnswerClass(answer));
            }
            return bQ;
        }
        public Bo.Question? Read(Func<Bo.Question, bool> filter)
        {
            DO.Question dQ = s_dal.Question.Read(
                doQuestion => filter(Bo.Tools.ConvertToQuestionClass(doQuestion))
            );
            if (dQ == null)
                return null;
            Bo.Question bQ = Bo.Tools.ConvertToQuestionClass(dQ);
            List<DO.Answer> answers = s_dal.Answer.ReadAll((DO.Answer ans) => { return ans.questionId == bQ.questionId; });
            bQ.answerList = new List<Bo.Answer>();
            foreach (DO.Answer answer in answers)
            {
                bQ.answerList.Add(Bo.Tools.ConvertToAnswerClass(answer));
            }
            return bQ;
        }
        public List<Bo.Question?> ReadAll(Func<Bo.Question, bool>? filter = null)
        {
         
            List<DO.Question> dQuestions = s_dal.Question.ReadAll();

            List<Bo.Question> boQuestions = new List<Bo.Question>();

            foreach (DO.Question dQuestion in dQuestions)
            {
                // המרת השאלה מ-DO ל-BO
                Bo.Question? question =
                    Bo.Tools.ConvertToQuestionClass(dQuestion);

                if (question == null)
                    continue;

                // שליפת התשובות השייכות לשאלה הנוכחית
                List<DO.Answer> dAnswers = s_dal.Answer.ReadAll(
                    answer => answer.questionId == dQuestion.questionId
                );

                // המרת התשובות מ-DO ל-BO
                question.answerList = dAnswers
                    .Select(answer => Bo.Tools.ConvertToAnswerClass(answer))
                    .OfType<Bo.Answer>()
                    .ToList();

                // הפעלת הפילטר, אם נשלח
                if (filter == null || filter(question))
                    boQuestions.Add(question);
            }

            return boQuestions;
        }
        
        

        public void Update(Bo.Question question)
        {
            //בודקת אם יש כמה תשובות נכונות זורקת שגיאה
            int count = 0,correctAnsId=0;
            for (int i = 0; i < question.answerList.Count; i++)
                if (question.answerList[i].CorrectAns)
                {
                    count++;
                    correctAnsId= question.answerList[i].AnswerId;
                }
            if (count != 1)
                throw new BlInvalidCorrectAnsCountException("BlInvalidCorrectAnsCount");
            //יוצרת שאלה חדשה עושה את זה עם הפונקצית המרה לrecord
            int questionId = s_dal.Question.Create(Bo.Tools.ConvertToRecord<Bo.Question, DO.Question>(question));
            //מקבלת את השאלה כאוביקט כדי שאחר כך נוכל לעדכן את המזההה של התשובה הנכונה 
            DO.Question newQuestion = s_dal.Question.Read(questionId);

            
            for (int i = 0; i < question.answerList.Count; i++)
            {
                s_dal.Answer.Update(Bo.Tools.ConvertToRecord<Bo.Answer, DO.Answer>(question.answerList[i]));
            }
            //משנה את המזהה של התשובה הנכונה אם בו היה השינוי
            newQuestion = newQuestion with { correctAnsId = correctAnsId };
            s_dal.Question.Update(newQuestion);
        }
    }
}
