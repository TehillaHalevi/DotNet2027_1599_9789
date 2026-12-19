using BlApi;
using Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BO.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class ExamImplementation : IExam
    {
        private DalApi.IDal s_dal = DalApi.Factory.Get;

        public int Create(BO.Exam item)
        {
                return s_dal.Exam.Create(BO.Tools.ConvertToRecord<BO.Exam, DO.Exam>(item));
        }

        public void Delete(int id)
        {
            try
            {
                s_dal.Exam.Delete(id);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message, ex);
            }
        }

        public BO.Exam? Read(int id)
        {
            DO.Exam? dalExam = s_dal.Exam.Read(id);

            if (dalExam is null)
                return null;

            return BO.Tools.ConvertToExamClass(dalExam);
        }

        public BO.Exam? Read(Func<BO.Exam, bool> filter)
        {
            return s_dal.Exam.ReadAll()
               .Select(BO.Tools.ConvertToExamClass)
               .FirstOrDefault(filter);
        }

        public List<BO.Exam?> ReadAll(Func<BO.Exam, bool>? filter = null)
        {
            return s_dal.Exam.ReadAll()
                .Select(BO.Tools.ConvertToExamClass)
                .Where(exam =>
                {
                    if (filter == null)
                        return true;
                    return filter(exam);
                }).ToList<BO.Exam?>();
        }

        public void Update(BO.Exam item)
        {

            DO.Exam dalExam = BO.Tools.ConvertToRecord<BO.Exam, DO.Exam>(item);
            try
            {
                s_dal.Exam.Update(dalExam);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message,ex);
            }
        }
    }
}
