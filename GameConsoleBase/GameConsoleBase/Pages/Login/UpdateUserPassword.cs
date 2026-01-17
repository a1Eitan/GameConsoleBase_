using GameConsoleBase.BaseClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GameConsoleBase.App;
using GameConsoleBase.Pages;

namespace GameConsoleBase.Pages.Login
{
    internal class UpdateUserPassword : Screen
    {
        public UpdateUserPassword() : base("Update User Password")
        {
        }

        public override void Show()
        {
            bool oldPasswordSuccess = false;
            while (!oldPasswordSuccess)
            {
                Console.Clear();
                base.Show();
                Console.WriteLine("Enter old password: ");
                string oldPassword = Console.ReadLine();
                if (oldPassword == GameApp.LoggedUser.Password)
                {
                    oldPasswordSuccess = true;
                } else
                {
                    Console.WriteLine("incorrect password, try again.");
                    Console.ReadKey();
                }
            }
            bool validNewPassword = false;
            string newPassword = "";
            while (!validNewPassword)
            {
                Console.Clear();
                base.Show();
                Console.WriteLine("Enter new password: ");
                newPassword = Console.ReadLine();
                if (IsValidPasswrod(newPassword))
                {
                    validNewPassword = true;
                }else
                    Console.ReadKey();
            }
            UpdatePassword(newPassword);
            Console.WriteLine("Password updated.");
            Console.ReadKey();
        }

        private void UpdatePassword(string password)
        {
            GameApp.LoggedUser.Password = password;
        } 
        private bool IsValidPasswrod(string password)
        {
            // סיסמה חייבת להיות לפחות 6 תווים, להכיל את הסימן '@', ואינה יכולה להיות ריקה
            if (password == null || password.Length < 6 || !password.Contains("@") || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Password must be at least 6 characters long and contain '@' symbol.");
                return false;
            }
            return true;
        }
    }
}
