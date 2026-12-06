using System.Windows;
using Tetris;

namespace Tetris
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var menu = new MainMenu();
            menu.Show();
        }
    }
}