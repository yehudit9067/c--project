using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace DalList;


/// מימוש פעולות CRUD על ישות התלמיד מול רשימת התלמידים ב-DataSource.

internal class StudentImplementation : IStudent
{

    public int Create(Student item)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start creating student: {item}");
        if (DataSource.s_students.Any(s => s.Id == item.Id))
            throw new DalAlreadyExistsException($"Student with ID={item.Id} already exists");

        // תעודת הזהות משמשת כמזהה, ולכן מזהה 0 פירושו "טרם הוקצה".
        Student newItem = item.Id != 0
            ? item
            : item with { Id = Config.NextStudentId };

        DataSource.s_students.Add(newItem);
        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished created student with ID={newItem.Id}");

        return newItem.Id;


    }


    public Student? Read(int id) => DataSource.s_students.FirstOrDefault(s => s.Id == id);


    public List<Student> ReadAll() => new(DataSource.s_students);


    public void Update(Student item)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start updating student: {item}");
        if (!DataSource.s_students.Any(s => s.Id == item.Id))
            throw new DalDoesNotExistException($"Student with ID={item.Id} does not exist");

        var updated = DataSource.s_students
                  .Select(a => a.Id == item.Id ? item : a)
                  .ToList();

        DataSource.s_students.Clear();
        DataSource.s_students.AddRange(updated);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished updated student with ID={item.Id}");
    }


    public void Delete(int id)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start deleting student: {id}");
        if (!DataSource.s_students.Any(s => s.Id == id))
            throw new DalDoesNotExistException($"Student with ID={id} does not exist");

        var keep = DataSource.s_students.Where(x => x.Id != id).ToList();
        DataSource.s_students.Clear();
        DataSource.s_students.AddRange(keep);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished deleted student with ID={id}");
    }
}
