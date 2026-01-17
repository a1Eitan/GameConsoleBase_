using GameConsoleBase.Games;
using GameConsoleBase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.DB
{
    // מחלקה סטטית שמדמה בסיס נתונים של משתמשים
    internal static class GameDB
    {
        // רשימה שמכילה את כל המשתמשים הרשומים
        // התחלנו עם משתמש אחד לדוגמה: "tal Simon"
        private static List<User> users = new List<User>()
        {
            new User("tal Simon", "talsi", "@12345", 9999)
        };

        // שיטה לרישום משתמש חדש
        // user - אובייקט שמייצג את המשתמש החדש
        // מחזירה true אם הרישום הצליח, אחרת false
        public static bool RegisterUser(User user)
        {
            // בדיקה אם המשתמש שהתקבל הוא null
            if (user == null) return false;

            // בדיקה אם שם המשתמש כבר קיים ברשימה
            if (users.Any(u => u.UserName == user.UserName))
                return false;

            // הוספת המשתמש החדש לרשימה
            users.Add(user);
            return true;
        }

        // שיטה להתחברות משתמש
        // userName - שם המשתמש
        // password - הסיסמה
        // מחזירה את המשתמש אם הפרטים נכונים, אחרת מחזירה null
        public static User Login(string userName, string password)
        {
            // חיפוש משתמש ברשימה לפי שם משתמש וסיסמה
            return users.FirstOrDefault(u => u.UserName == userName && u.Password == password);
        }

        public static List<User> getUsers()
        {
            return users;
        }
    }
}
