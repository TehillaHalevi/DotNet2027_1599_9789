using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace BlApi
{
    public interface IStudent
    {
        int Create(Student student);
        Student? Read(int id);
        Student? Read(Func<Student, bool> filter);
        List<Student?> ReadAll(Func<Student, bool>? filter = null);
        void Update(Student student);
        void Delete(int id);
        List<Exam?> GetTestsForStudent(int id);
        List<Question?> StartTest(Student student);
        void CheckTest(Student student);
    }
}
