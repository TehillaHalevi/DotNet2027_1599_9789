using BlApi;
using Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Tools;
using static Bo.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class AnswerImplementation : IAnswer
    {
        private DalApi.IDal s_dal = DalApi.Factory.Get;

        public int Create(BO.Answer item)
        {

            return s_dal.Answer.Create(BO.Tools.ConvertToRecord<BO.Answer, DO.Answer>(item));

        }

        public void Delete(int id)
        {
            try
            {
                s_dal.Answer.Delete(id);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message, ex);
            }
        }


        public BO.Answer? Read(int id)
        {

            DO.Answer dalAnswer = s_dal.Answer.Read(id);

            if (dalAnswer == null) return null;

            BO.Answer answer = BO.Tools.ConvertToAnswerClass(dalAnswer);

            DO.Question dalQuestion = s_dal.Question.Read(answer.QuestionId);

            if (dalQuestion == null) return null;

            answer.CorrectAns = dalQuestion.correctAnsId == answer.AnswerId;

            return answer;
        }


        public BO.Answer? Read(Func<BO.Answer, bool> filter)
        {
            return s_dal.Answer.ReadAll()
                .Select(dalAnswer =>
                {
                    BO.Answer answer = BO.Tools.ConvertToAnswerClass(dalAnswer);

                    DO.Question question = s_dal.Question.Read(answer.QuestionId);
                    if (question == null)
                    {
                        throw new BlNotExistException(
                             $"Question {answer.QuestionId} associated with answer {answer.AnswerId} was not found.");
                    }
                    answer.CorrectAns = question.correctAnsId == answer.AnswerId;

                    return answer;
                })
                .FirstOrDefault(filter);
        }

        public List<BO.Answer?> ReadAll(Func<BO.Answer, bool>? filter = null)
        {
            return s_dal.Answer.ReadAll().Select(dalAnswer =>
            {
                BO.Answer answer = BO.Tools.ConvertToAnswerClass(dalAnswer);

                DO.Question question = s_dal.Question.Read(answer.QuestionId);
                if (question == null)
                {
                        throw new BlNotExistException(
                              $"Question {answer.QuestionId} associated with answer {answer.AnswerId} was not found.");
                }

                answer.CorrectAns = question.correctAnsId == answer.AnswerId;
                return answer;
            }).Where(answer =>
            {
                if (filter == null)
                    return true;
                return filter(answer);
            }).ToList<BO.Answer?>();

        }

        public void Update(BO.Answer item)
        {
            DO.Answer dalAnswer = BO.Tools.ConvertToRecord<BO.Answer, DO.Answer>(item);

            try
            {
                s_dal.Answer.Update(dalAnswer);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message, ex);
            }
        }
    }
}
