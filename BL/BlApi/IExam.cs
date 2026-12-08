using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    public interface IExam
    {
        int Create(Exam item); //Creates new entity object in DAL
        Exam? Read(int id); //Reads entity object by its ID 
        Exam? Read(Func<Exam, bool> filter);// Reads entity object by its filter
        List<Exam?> ReadAll(Func<Exam, bool>? filter = null); //Read all entity objects or by filter
        void Update(Exam item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id

    }
}
