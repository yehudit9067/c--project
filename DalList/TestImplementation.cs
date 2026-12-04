using DalApi;
using DO;
using Tools;
using System.Reflection;

namespace DalList;


/// מימוש פעולות CRUD על ישות המבחן מול רשימת המבחנים ב-DataSource.

internal class TestImplementation : ITest
{
    
    public int Create(Test item)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start creating test: {item}");

        if (DataSource.s_tests.Any(t => t.Id == item.Id))
            throw new DalAlreadyExistsException($"Test with ID={item.Id} already exists");

        Test newItem = item with { Id = Config.NextTestId };
        DataSource.s_tests.Add(newItem);

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"finished created test with ID={newItem.Id}");

        return newItem.Id;
    }

   
    public Test? Read(int id) => DataSource.s_tests.FirstOrDefault(t => t.Id == id);

    
    public List<Test> ReadAll() => new(DataSource.s_tests);

   
    public void Update(Test item)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start updating test: {item}");

        if (!DataSource.s_tests.Any(t => t.Id == item.Id))
            throw new DalDoesNotExistException($"Test with ID={item.Id} does not exist");

        var updated = DataSource.s_tests                                
                  .Select(a => a.Id == item.Id ? item : a)        
                  .ToList();                                       

        DataSource.s_tests.Clear();                                      
        DataSource.s_tests.AddRange(updated);                            

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"finished updated test with ID={item.Id}");
    }

    
    public void Delete(int id)
    {
        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"start deleting test: {id}");

        if (!DataSource.s_tests.Any(t => t.Id == id))
            throw new DalDoesNotExistException($"Test with ID={id} does not exist");

        var keep = DataSource.s_tests.Where(x => x.Id != id).ToList();
        DataSource.s_tests.Clear();
        DataSource.s_tests.AddRange(keep);

        LogManager.WritingToLog(
         MethodBase.GetCurrentMethod()!.DeclaringType!.FullName!,
         MethodBase.GetCurrentMethod()!.Name,
         $"finished deleted test with ID={id}");
    }
}
