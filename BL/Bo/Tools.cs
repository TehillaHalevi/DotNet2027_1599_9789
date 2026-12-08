using DO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Bo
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
            Bo.Question convertedQuestion = new Bo.Question();
            convertedQuestion.questionId=question.questionId;
            convertedQuestion.questionTopic = question.questionTopic.ConvertEnum<DO.QuestionTopic,Bo.QuestionTopic>();
            convertedQuestion.QuestionContent = question.questionContent;
            convertedQuestion.CorrectAnsId = question.correctAnsId;
            return convertedQuestion;
        }
        public static Answer ConvertToAnswerClass(this DO.Answer answer)
        { 
            return new Bo.Answer();
        }

        }
    }
    

