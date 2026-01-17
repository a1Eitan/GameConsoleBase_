using GameConsoleBase.App;
using GameConsoleBase.BaseClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login
{
    internal class UpdateUserName : Screen
    {
        public UpdateUserName() : base("Update User Name")
        {
        }

        public override void Show()
        {
            string NewuserName = "";
            bool validUserNname = false;
            while (!validUserNname)
            {
                Console.Clear();
                base.Show();
                Console.WriteLine("Enter new desired User Name: ");
                NewuserName = Console.ReadLine();
                if (IsValidUserName(NewuserName))
                {
                    validUserNname = true;
                }else
                    Console.ReadKey();
            }
            updateUserName(NewuserName);
            Console.WriteLine("User Name Updated.");
            Console.ReadKey();
        }

        private void updateUserName(string userName)
        {
            GameApp.LoggedUser.UserName = userName;
        }
            
        private bool IsValidUserName(string? userName)
        {
            // שם משתמש חייב להיות לפחות 4 תווים ואינו יכול להיות ריק
            if (string.IsNullOrWhiteSpace(userName) || userName.Length < 4)
            {
                Console.WriteLine("UserName must be at least 4 characters long and cannot be empty.");
                return false;
            }
            return true;
        }
    }
}
