using System.Windows;
using System.Windows.Input;

namespace Tetris
{
    public partial class MainMenu : Window
    {
        public MainMenu()
        {
            InitializeComponent();
            AudioManager.PlayMusic("menu.wav");
        }

        // Обработчики кликов по карточкам
        private void Easy_Click(object sender, MouseButtonEventArgs e) => StartGame(0);
        private void Medium_Click(object sender, MouseButtonEventArgs e) => StartGame(1);
        private void Hard_Click(object sender, MouseButtonEventArgs e) => StartGame(2);

        private void StartGame(int difficultyIndex)
        {
            // Передаем индекс сложности в окно игры и открываем его
            AudioManager.StopMusic();
            var game = new MainWindow(difficultyIndex);
            game.Show();
            this.Close();
        }

        private void Records_Click(object sender, RoutedEventArgs e)
        {
            if (RecordsPanel.Visibility == Visibility.Visible)
            {
                RecordsPanel.Visibility = Visibility.Collapsed;
            }
            else
            {
                FillRecordsText();
                RecordsPanel.Visibility = Visibility.Visible;
            }
        }

        private void FillRecordsText()
        {
            var records = Records.Load();
            if (records.Count == 0)
            {
                RecordsText.Text = "(пока пусто)";
                return;
            }

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < records.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {records[i].Name} — {records[i].Score} ({records[i].Difficulty})");
            }
            RecordsText.Text = sb.ToString();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}