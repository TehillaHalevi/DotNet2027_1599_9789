using BlApi;
using BO;
using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BO.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class QuestionImplementation : IQuestion
    {
        private DalApi.IDal s_dal = DalApi.Factory.Get;
        public int Create(BO.Question question)
        {
            //בודקת אם יש כמה תשובות נכונות זורקת שגיאה
            int count = 0;
            for (int i = 0; i < question.AnswerList.Count; i++)
                if (question.AnswerList[i].CorrectAns)
                    count++;
            if (count != 1)
                throw new BlInvalidCorrectAnsCountException("BlInvalidCorrectAnsCount");
            //יוצרת שאלה חדשה כשעדין אין לנו את המזהה של התשובה הנכונה(עושה את זה עם הפונקצית המרה לrecord)
            int questionId = s_dal.Question.Create(BO.Tools.ConvertToRecord<BO.Question, DO.Question>(question));
            //מקבלת את השאלה כאוביקט כדי שאחר כך נוכל לעדכן את המזההה של התשובה הנכונה 
            DO.Question newQuestion = s_dal.Question.Read(questionId);
            // עוברת על הרשימה של התשובות שקיבל מכניס אותם לרשימה של התשובות ושומר את המזהה של התשובה הנכונה(לפי המזהה הרץ)
            int correctAnsId = 0;
            for (int i = 0; i < question.AnswerList.Count; i++)
            {
                int answerId = s_dal.Answer.Create(BO.Tools.ConvertToRecord<BO.Answer, DO.Answer>(question.AnswerList[i]));
                if(question.AnswerList[i].CorrectAns)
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
        public BO.Question? Read(int id)
        {
           DO.Question dQ = s_dal.Question.Read(id);
           if (dQ == null)
                return null;
            BO.Question bQ = BO.Tools.ConvertToQuestionClass(dQ);
            List<DO.Answer> answers = s_dal.Answer.ReadAll((DO.Answer ans) => { return ans.questionId == id; });
            bQ.AnswerList = new List<BO.Answer>();
            foreach (DO.Answer answer in answers)
            {
                bQ.AnswerList.Add(BO.Tools.ConvertToAnswerClass(answer));
            }
            return bQ;
        }
        public BO.Question? Read(Func<BO.Question, bool> filter)
        {
            DO.Question dQ = s_dal.Question.Read(
                doQuestion => filter(BO.Tools.ConvertToQuestionClass(doQuestion))
            );
            if (dQ == null)
                return null;
            BO.Question bQ = BO.Tools.ConvertToQuestionClass(dQ);
            List<DO.Answer> answers = s_dal.Answer.ReadAll((DO.Answer ans) => { return ans.questionId == bQ.questionId; });
            bQ.AnswerList = new List<BO.Answer>();
            foreach (DO.Answer answer in answers)
            {
                bQ.AnswerList.Add(BO.Tools.ConvertToAnswerClass(answer));
            }
            return bQ;
        }
        public List<BO.Question?> ReadAll(Func<BO.Question, bool>? filter = null)
        {
         
            List<DO.Question> dQuestions = s_dal.Question.ReadAll();

            List<BO.Question> boQuestions = new List<BO.Question>();

            foreach (DO.Question dQuestion in dQuestions)
            {
                // המרת השאלה מ-DO ל-BO
                BO.Question? question =
                    BO.Tools.ConvertToQuestionClass(dQuestion);

                if (question == null)
                    continue;

                // שליפת התשובות השייכות לשאלה הנוכחית
                List<DO.Answer> dAnswers = s_dal.Answer.ReadAll(
                    answer => answer.questionId == dQuestion.questionId
                );

                // המרת התשובות מ-DO ל-BO
                question.AnswerList = dAnswers
                    .Select(answer => BO.Tools.ConvertToAnswerClass(answer))
                    .OfType<BO.Answer>()
                    .ToList();

                // הפעלת הפילטר, אם נשלח
                if (filter == null || filter(question))
                    boQuestions.Add(question);
            }

            return boQuestions;
        }
        
        

        public void Update(BO.Question question)
        {
            //בודקת אם יש כמה תשובות נכונות זורקת שגיאה
            int count = 0,correctAnsId=0;
            for (int i = 0; i < question.AnswerList.Count; i++)
                if (question.AnswerList[i].CorrectAns)
                {
                    count++;
                    correctAnsId= question.AnswerList[i].AnswerId;
                }
            if (count != 1)
                throw new BlInvalidCorrectAnsCountException("BlInvalidCorrectAnsCount");
            //יוצרת שאלה חדשה עושה את זה עם הפונקצית המרה לrecord
            int questionId = s_dal.Question.Create(BO.Tools.ConvertToRecord<BO.Question, DO.Question>(question));
            //מקבלת את השאלה כאוביקט כדי שאחר כך נוכל לעדכן את המזההה של התשובה הנכונה 
            DO.Question newQuestion = s_dal.Question.Read(questionId);

            
            for (int i = 0; i < question.AnswerList.Count; i++)
            {
                s_dal.Answer.Update(BO.Tools.ConvertToRecord<BO.Answer, DO.Answer>(question.AnswerList[i]));
            }
            //משנה את המזהה של התשובה הנכונה אם בו היה השינוי
            newQuestion = newQuestion with { correctAnsId = correctAnsId };
            s_dal.Question.Update(newQuestion);
        }
    }
}
