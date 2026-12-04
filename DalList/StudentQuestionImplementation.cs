
using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace DalList;


/// מימוש פעולות CRUD על ישות השאלה לנבחן מול רשימת השאלות לנבחנים ב-DataSource.

internal class StudentQuestionImplementation : IStudentQuestion
{

    /// לישות זו אין מזהה ייחודי משלה, ולכן המזהה המוחזר הוא האינדקס שלה ברשימה.

    public int Create(StudentQuestion item)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start creating student question: {item}");

        DataSource.s_studentQuestions.Add(item);

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"finished created student question with ID={item.QuestionId}");

        return DataSource.s_studentQuestions.Count - 1;


    }


    public StudentQuestion? Read(int id) =>
        id >= 0 && id < DataSource.s_studentQuestions.Count
            ? DataSource.s_studentQuestions[id]
            : null;


    public List<StudentQuestion> ReadAll() => new(DataSource.s_studentQuestions);


    public void Update(StudentQuestion item)
    {

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start updating student question: {item}");

        // הבדיקה — נשארת כמו שהיא (FindIndex)
        bool exists = DataSource.s_studentQuestions.Any(sq =>
            sq.StudentId == item.StudentId &&
            sq.TestId == item.TestId &&
            sq.QuestionId == item.QuestionId);

        if (!exists)
            throw new DalDoesNotExistException(
                $"StudentQuestion for Student={item.StudentId}, Test={item.TestId}, Question={item.QuestionId} does not exist");

        // ההחלפה — עם LINQ
        var updated = DataSource.s_studentQuestions
                        .Select(sq =>
                (sq.StudentId == item.StudentId &&
                 sq.TestId == item.TestId &&
                 sq.QuestionId == item.QuestionId)
                    ? item
                    : sq)
                    .ToList();
        DataSource.s_studentQuestions.Clear();
        DataSource.s_studentQuestions.AddRange(updated);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished updated student question with ID={item.QuestionId}");
    }


    /*ההמרה ל-LINQ עם Where מתאימה לישות שיש לה שדה Id — מסננים לפי הערך שלו. ל-
     StudentQuestion אין שדה כזה; המזהה שלה הוא האינדקס, ולכן ההסרה מתבצעת לפי מיקום
    עם RemoveAt. ה-Where כאן היה מנסה לגשת לשדה שלא קיים — ולכן גם לא עבר 
    קומפילציה.*/
    public void Delete(int id)
    {

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start deleting student question with id: {id}");

        if (id < 0 || id >= DataSource.s_studentQuestions.Count)
            throw new DalDoesNotExistException($"StudentQuestion with ID={id} does not exist");

        DataSource.s_studentQuestions.RemoveAt(id);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished deleted student question with ID={id}");
    }
}
