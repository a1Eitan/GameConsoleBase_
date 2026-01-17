using GameConsoleBase.BaseClass;
using GameConsoleBase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login
{
    internal class GameHistoryScreen : Screen
    {
        private User user;
        public GameHistoryScreen(string title, User user) : base(title)
        {
            this.user = user;
        }

        public override void Show()
        {
            base.Show();
            foreach (var game in user.GameScores)
            {
                Console.WriteLine($"{game.Key} highest score:   {game.Value}");
            }
            string answer = "";
            while (answer != "3")
            {
                Console.WriteLine("\nNext action?");
                Console.WriteLine("Sort by game name - [1]");
                Console.WriteLine("Sort by amount of points - [2]");
                Console.WriteLine("Exit - [3]");
                answer = Console.ReadLine();
                while (string.IsNullOrEmpty(answer) || answer != "1" && answer != "2" && answer != "3")
                {
                    Console.WriteLine("invalid answer.");
                    Console.ReadKey();
                    Console.WriteLine("\nNext action?");
                    Console.WriteLine("Sort by game name - [1]");
                    Console.WriteLine("Sort by amount of points - [2]");
                    Console.WriteLine("Exit - [3]");
                    answer = Console.ReadLine();
                }
                if (answer == "1")
                    SortByGameName();
                else if (answer == "2")
                    SortByPoints();
            }
        }

        private void SortByGameName()
        {
            Console.Clear();
            base.Show();
            foreach (var game in user.GameScores.OrderBy(n => n.Key))
            {
                Console.WriteLine($"{game.Key} highest score:   {game.Value}");
            }
            Console.ReadKey();
        }
        private void SortByPoints()
        {
            Console.Clear();
            base.Show();
            foreach (var game in user.GameScores.OrderBy(n => n.Value))
            {
                Console.WriteLine($"{game.Key} highest score:   {game.Value}");
            }
            Console.ReadKey();
        }
    }
}
