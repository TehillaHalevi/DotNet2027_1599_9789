using DO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    static internal class Tools
    {
        
        public static string ToStringProperty<T>(this T item)
        {
            if (item is null)
                return "null";

            string result = "";
            foreach (var prop in item.GetType().GetProperties())
            {
                var value = prop.GetValue(item);

                if (value is IEnumerable collection && value is not string)
                {
                    result += $"{prop.Name}:\n";

                    foreach (var element in collection)
                    {
                        result += $"  - {element}\n";
                    }
                }
                else
                {
                    result += $"{prop.Name}: {value}\n";
                }
            }

            return result;
        }
       //פונקצית המרה מclass לrecord מתאים
            public static TRecord ConvertToRecord<TClass, TRecord>(this TClass obj)
            {
                var constructor = typeof(TRecord).GetConstructors().First();

                var parameters = constructor.GetParameters();

                var values = parameters.Select(p =>
                {
                    var property = typeof(TClass).GetProperty(
                        p.Name,
                        BindingFlags.IgnoreCase |
                        BindingFlags.Public |
                        BindingFlags.Instance);

                    return property?.GetValue(obj);
                }).ToArray();

                return (TRecord)constructor.Invoke(values);
            }

       //פונקצית המרה של enums
            public static TDestination ConvertEnum<TSource, TDestination>(
                this TSource value)
                where TSource : struct, Enum
                where TDestination : struct, Enum
            {
                var destinationType = Enum.GetUnderlyingType(typeof(TDestination));

                var numericValue = Convert.ChangeType(value, destinationType);

                return (TDestination)Enum.ToObject(
                    typeof(TDestination), numericValue!);
            }
        
        //פונקצית המרהנ של question מrecord לclass
        public static Question ConvertToQuestionClass(this DO.Question question)
        {
            BO.Question convertedQuestion = new BO.Question();
            convertedQuestion.questionId=question.questionId;
            convertedQuestion.questionTopic = question.questionTopic.ConvertEnum<DO.QuestionTopic,BO.QuestionTopic>();
            convertedQuestion.QuestionContent = question.questionContent;
            convertedQuestion.CorrectAnsId = question.correctAnsId;
            return convertedQuestion;
        }
        
        public static BO.Answer ConvertToAnswerClass(this DO.Answer dalAnswer)
        {
            BO.Answer answer = new BO.Answer();
            answer.AnswerId= dalAnswer.answerId;
            answer.AnswerContent= dalAnswer.answerContent;
            answer.QuestionId= dalAnswer.questionId;

            return answer;
        }


        public static BO.Exam ConvertToExamClass(this DO.Exam dalExam)
        {
            BO.Exam exam = new BO.Exam();
            exam.ExamId = dalExam.examId;
            exam.ExamDate=dalExam.examDate;
            exam.ExamTopic = dalExam.examTopic.ConvertEnum<DO.QuestionTopic,BO.QuestionTopic>();
            exam.NumberOfQuestions = dalExam.numberOfQuestions;

            return exam;

        }
        public static BO.Student ConvertToStudentClass(this DO.Student dalStudent)
        {
            BO.Student student = new BO.Student();
            student.StudentId=dalStudent.studentId;
            student.StudentName=dalStudent.studentName;
            student.ExamId=dalStudent.ExamId;
            student.Grade=dalStudent.grade;
            return student;
    }
    }
}

