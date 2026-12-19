using BlApi;
using BO;
using Exceptions;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static BO.Exceptions.Exceptions;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {

        private ExamImplementation examImplementation = new ExamImplementation();
        private QuestionImplementation questionImplementation = new QuestionImplementation();
        private DalApi.IDal s_dal = DalApi.Factory.Get;
        public void CheckTest(Student student)
        {
            Exam? exam= examImplementation.Read(student.ExamId);
            if (exam == null)
                throw new Exception();
            if(exam.NumberOfQuestions == 0)
                throw new Exception();
            int correct_q =0;
            foreach(BO.QuestionForStudent qs in student.questionsForStudent)
            {
                s_dal.ExamineeQuestion.Create(new DO.ExamineeQuestion(0, student.StudentId, student.ExamId, qs.QuestionId, qs.ChosenQuestionId));
               BO.Question q = questionImplementation.Read(qs.QuestionId);
                if (q == null)
                    throw new Exception();
                if(q.CorrectAnsId==qs.ChosenQuestionId)
                    correct_q++;
            }
            int grade =(int)Math.Round(100.0*correct_q/exam.NumberOfQuestions);
            DO.Student studentd = s_dal.Student.Read(s => s.studentId == student.StudentId && s.ExamId == student.ExamId);
            if(studentd == null)
                throw new Exception();
            s_dal.Student.Update(studentd with { grade = grade });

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
            Random rand = new Random();
            List<Question> examQuestions = new List<Question>();
            //שולף את הבחינה 
            Exam exam = examImplementation.Read(student.ExamId);
            //שולף את כל השאלות בנושא של הבחינה
            List<Question> questions = questionImplementation.ReadAll(i=>i.questionTopic==exam.ExamTopic);
            //אם אין במאגר השאלות מספיק שאלות באותו נושא בחינה זורק שגיאה
            if (questions.Count < exam.NumberOfQuestions)
                throw new NotImplementedException();
            //מוסיף לרשימת השאלות כל פעם שאלה באקראי  
            while (examQuestions.Count< exam.NumberOfQuestions) { 
                int index=rand.Next(questions.Count);
                examQuestions.Add(questions[index]);
                questions.Remove(questions[index]);
            }
            return examQuestions;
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
