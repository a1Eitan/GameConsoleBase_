using GameConsoleBase.BaseClass;
using GameConsoleBase.Pages.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages
{
	internal class MainMenuScreen : MenuScreen
	{
		public MainMenuScreen() : base("Main Menu")
		{
			AddMenuItem("Login", new LoginScreen());
			AddMenuItem("Register", new RegisterScreen());
		}
	}
}
