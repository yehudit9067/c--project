using DalApi;

namespace DalList;


/// מימוש חוזה השירות של שכבת הנתונים — חשיפה של פעולות ה-CRUD לכל ישות.

internal sealed class DalList : IDal
{
    private DalList(){

      }
    //  הקצאת מופע יחיד פרטי לקריאה בלבד
    private static readonly DalList instance=new DalList();
    //לכל קריאה החזר המופע הקיים
    public static DalList Instance { get { return instance; } }
    public IStudent Student => new StudentImplementation();

   
    public IQuestion Question => new QuestionImplementation();

    
    public IAnswer Answer => new AnswerImplementation();

   
    public IStudentQuestion StudentQuestion => new StudentQuestionImplementation();

  
    public ITest Test => new TestImplementation();
}
