using GameConsoleBase.BaseClass;
using GameConsoleBase.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login.Menus
{
    internal class UserScoresMenu : MenuScreen
    {
        public UserScoresMenu() : base("User Scores Menu")
        {
            foreach (var user in GameDB.getUsers())
            {
                AddMenuItem(user.UserName, new GameHistoryScreen($"{user.UserName}'s Game History", user));
            }
        }
    }
}
