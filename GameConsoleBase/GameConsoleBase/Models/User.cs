using GameConsoleBase.App;
using GameConsoleBase.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Models
{
	internal class User
	{
		public string Name
		{
			get;
			set;
		}
		public  string UserName
		{
			get;
			set;
		}
		public string Password
		{
			get;
			set;
		}
		public Dictionary<string, int> GameScores = new Dictionary<string, int> {};
		public User(string name, string userName, string password)
		{
			Name = name;
			UserName = userName;
			Password = password;
			foreach (var gameName in GameApp.getGames())
			{
				GameScores.Add(gameName, 0);
			}
		}

        public User(string name, string userName, string password, int score)
        {
            Name = name;
            UserName = userName;
            Password = password;
            foreach (var gameName in GameApp.getGames())
            {
                GameScores.Add(gameName, score);
            }
        }
    }
}
