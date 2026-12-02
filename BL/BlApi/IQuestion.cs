using Bo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    public interface IQuestion
    {
        int Create(Question item); //Creates new entity object in DAL
        Question? Read(int id); //Reads entity object by its ID 
        Question? Read(Func<Question, bool> filter);// Reads entity object by its filter
        List<Question?> ReadAll(Func<Question, bool>? filter = null); //Read all entity objects or by filter
        void Update(Question item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id

    }
}
