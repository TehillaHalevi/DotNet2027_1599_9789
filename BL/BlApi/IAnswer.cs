using Bo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    public interface IAnswer
    {
        int Create(Answer item); //Creates new entity object in DAL
        Answer? Read(int id); //Reads entity object by its ID 
        Answer? Read(Func<Answer, bool> filter);// Reads entity object by its filter
        List<Answer?> ReadAll(Func<Answer, bool>? filter = null); //Read all entity objects or by filter
        void Update(Answer item); //Updates entity object
        void Delete(int id); //Deletes an object by its Id

    }
}
