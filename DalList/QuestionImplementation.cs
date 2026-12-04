
using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace DalList;


/// מימוש פעולות CRUD על ישות השאלה מול רשימת השאלות ב-DataSource.

internal class QuestionImplementation : IQuestion
{
   
    public int Create(Question item)
    {
        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"start creating question: {item}");

        if (DataSource.s_questions.Any(q => q.Id == item.Id))
            throw new DalAlreadyExistsException($"Question with ID={item.Id} already exists");

        Question newItem = item with { Id = Config.NextQuestionId };
        DataSource.s_questions.Add(newItem);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished created question with ID={newItem.Id}");

        return newItem.Id;

        
    }

  
    public Question? Read(int id) => DataSource.s_questions.FirstOrDefault(q => q.Id == id);

  
    public List<Question> ReadAll() => new(DataSource.s_questions);

    
    public void Update(Question item)
    {

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"start updating question: {item}");

        if (!DataSource.s_questions.Any(q => q.Id == item.Id))
            throw new DalDoesNotExistException($"Question with ID={item.Id} does not exist");

        var updated = DataSource.s_questions                               
                  .Select(a => a.Id == item.Id ? item : a)        
                  .ToList();                                      

        DataSource.s_questions.Clear();                                     
        DataSource.s_questions.AddRange(updated);                            

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished updated question with ID={item.Id}");
    }

    /// <inheritdoc/>
    public void Delete(int id)
    {
        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"start deleting question: {id}");

        if (!DataSource.s_questions.Any(q => q.Id == id))
            throw new DalDoesNotExistException($"Question with ID={id} does not exist");

        var keep = DataSource.s_questions.Where(x => x.Id != id).ToList();
        DataSource.s_questions.Clear();
        DataSource.s_questions.AddRange(keep);

        LogManager.WritingToLog(
        MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
        MethodBase.GetCurrentMethod()!.Name,
        $"finished deleted question with ID={id}");
    }
}
