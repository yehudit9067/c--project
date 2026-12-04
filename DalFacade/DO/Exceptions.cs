namespace DO;

//חריגה הנזרקת כאשר מבקשים לגשת לישות שאינה קיימת ב-DAL.
[Serializable]
public class DalDoesNotExistException : Exception
{
    ///יוצר חריגה עם הודעת שגיאה
    public DalDoesNotExistException(string message) : base(message) { }
}

//חריגה הנזרקת כאשר מבקשים ליצור ישות שכבר קיימת ב-DAL.
[Serializable]
public class DalAlreadyExistsException : Exception
{
    /// יוצר חריגה עם הודעת שגיאה.
    public DalAlreadyExistsException(string message) : base(message) { }
}