using GameConsoleBase.App;
using GameConsoleBase.BaseClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameConsoleBase.Pages.Login
{
    internal class ViewPlayerInfo : Screen
    {
        public ViewPlayerInfo() : base("Player Info")
        {
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Player Name:   {GameApp.LoggedUser.Name}\n");
            Console.WriteLine($"Player User Name:   {GameApp.LoggedUser.UserName}\n");
            Console.WriteLine($"Player's Password:   {GameApp.LoggedUser.Password}\n");
            Console.ReadKey();
        }
    }
}
