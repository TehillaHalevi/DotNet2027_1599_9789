using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BlApi;
using BO;

namespace BlImplementation
{
    internal class StudentImplementation : IStudent
    {
        public int CheckTest(Student student)
        {
            throw new NotImplementedException();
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
            throw new NotImplementedException();
        }

        public void Update(Student student)
        {
            throw new NotImplementedException();
        }
    }
}
