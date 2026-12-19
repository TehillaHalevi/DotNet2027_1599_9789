using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Exam?> GetTestsForStudent(int id)
        {
            throw new NotImplementedException();
        }

        public Student? Read(int id)
        {
            throw new NotImplementedException();
        }

        public Student? Read(Func<Student, bool> filter)
        {
            throw new NotImplementedException();
        }

        public List<Student?> ReadAll(Func<Student, bool>? filter = null)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }
    }
}
