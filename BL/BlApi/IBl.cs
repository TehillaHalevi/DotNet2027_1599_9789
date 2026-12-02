using BlApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlApi
{
    public interface IBl
    {
        IStudent Student { get; }
        IExam Exam { get; }
        IQuestion Question { get; }
        IQuestionForStudent ExamineeQuestion { get; }
        IAnswer Answer { get; }

    }
}
