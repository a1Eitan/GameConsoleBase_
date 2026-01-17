using GameConsoleBase.BaseClass;
using GameConsoleBase.Games;
using GameConsoleBase.Interfaces;
using GameConsoleBase.Models;
using GameConsoleBase.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.App
{
    internal class GameApp
    {
        // מסך ראשי של האפליקציה
        private Screen MainPage;

        // משתמש מחובר - נשמר כמשתנה סטטי כדי שנוכל לגשת אליו מכל מקום בתוכנית
        public static User LoggedUser;
        private static List<string> Games = new List<string>()
        {
            new FluffyBirdGame().Name, new PacManGame().Name, new TetrisGame().Name
        };
        // בנאי (Constructor) של GameApp
        // כאן אנחנו מגדירים את המסך הראשי של האפליקציה כ- WelcomeScreen
        public GameApp() {
            MainPage = new WelcomeScreen();
        }

        // שיטה שמתחילה את האפליקציה
        // היא מציגה את המסך הראשי (MainPage)
        public void StartApp()
        {
            MainPage.Show();
        }
        public static List<string> getGames()
        {
            return Games;
        }
    }
}
