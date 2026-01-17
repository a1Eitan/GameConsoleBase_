using GameConsoleBase.BaseClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login.Menus
{
    internal class UserSettingsMenu : MenuScreen
    {
        public UserSettingsMenu() : base("User Settings")
        {
            AddMenuItem("View Player Info", new ViewPlayerInfo());
            AddMenuItem("Update UserName", new UpdateUserName());
            AddMenuItem("Update Password", new UpdateUserPassword());
        }
    }
}
