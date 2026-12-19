using BlApi;
using BO;
using Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BO.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {
        private DalApi.IDal s_dal = DalApi.Factory.Get;
        private ExamImplementation examImplementation = new ExamImplementation();


        public int CheckTest(Student student)
        {
            throw new NotImplementedException();
        }

        public int Create(Student student)
        {
            return s_dal.Student.Create(BO.Tools.ConvertToRecord<BO.Student, DO.Student>(student));
        }

        public void Delete(int id)
        {
            try
            {
                s_dal.Student.Delete(id);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message, ex);
            }
        }

        public List<Exam?> GetTestsForStudent(int id)
        {
            // שלב 1: כל המופעים של התלמיד
            // שלב 2: כאן מסננים לפי ציון
            // שלב 3: שליפת המבחן של כל מופע
            //שלב 4: סינון מבחנים לפי תאריך
            return  ReadAll(i => i.StudentId == id)
                .Where(i => i.Grade < 70)
                .Select(i => examImplementation.Read(i!.ExamId))
                .Where(t => t != null && t.ExamDate <= DateTime.Now)
                .ToList();
           
        }

        public Student? Read(int id)
        {

            DO.Student? dalStudent= s_dal.Student.Read(id);

            if (dalStudent is null)
                return null;

            return BO.Tools.ConvertToStudentClass(dalStudent);
        }

        public Student? Read(Func<Student, bool> filter)
        {
            return s_dal.Student.ReadAll()
                .Select(BO.Tools.ConvertToStudentClass)
                .FirstOrDefault(filter);
        }

        public List<Student?> ReadAll(Func<Student, bool>? filter = null)
        {

            return s_dal.Exam.ReadAll()
                .Select(BO.Tools.ConvertToStudentClass)
                .Where(exam =>
                {
                    if (filter == null)
                        return true;
                    return filter(exam);
                }).ToList<BO.Student?>();
        }

        public List<Question?> StartTest(Student student)
        {
            throw new NotImplementedException();
        }

        public void Update(Student student)
        {

            DO.Student dalStudent = BO.Tools.ConvertToRecord<BO.Student, DO.Student>(student);
            try
            {
                s_dal.Student.Update(dalStudent);
            }
            catch (NotExistException ex)
            {
                throw new BlNotExistException(ex.Message, ex);
            }
        }
    }
}
