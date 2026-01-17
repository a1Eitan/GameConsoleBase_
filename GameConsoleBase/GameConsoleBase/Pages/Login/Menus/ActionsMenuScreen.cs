using GameConsoleBase.BaseClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login.Menus
{
    internal class ActionsMenuScreen : MenuScreen
    {
        public ActionsMenuScreen() : base("Actions Menu")
        {
            AddMenuItem("Game Menu", new GameMenuScreen());
            AddMenuItem("User Settings", new UserSettingsMenu());
            AddMenuItem("User Scores Menu", new UserScoresMenu());
        }
    }
}
