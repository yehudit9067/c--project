namespace DalApi;


/// ממשק גנרי אחיד לפעולות CRUD על ישות מנתונים.
/// <typeparam name="T">סוג הישות (DO).</typeparam>
public interface ICrud<T>
{
    /// יוצר אובייקט ישות חדש ב-DAL ומחזיר את המזהה שהוקצה לו.
    int Create(T item);

    /// מחזי ר את אובייקט הישות לפי מזהה, או null אם לא נמצא.
    T? Read(int id);
    /// מחזיר את האובייקט הראשון שעבורו הפונקציה מחזירה true, או null אם אין כזה.
    ///פונקציה בוליאנית לזיהוי האובייקט.
    T? Read(Func<T, bool> filter); 
   
    /// מחזיר רשימת אובייקטים, מסוננת לפי פרמטר סינון אופציונלי.
    /// <param name="filter">פונקציה בוליאנית לסינון; אם לא סופקה — מוחזרת כל הרשימה.</param>
    List<T?> ReadAll(Func<T, bool>? filter = null); 

    /// מעדכן אובייקט ישות קיים.
    void Update(T item);

    /// מוחק אובייקט ישות לפי מזהה.
    void Delete(int id);
}
