using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using NAudio.Wave;

namespace Tetris
{
    public partial class MainWindow : Window
    {
        private GameEngine engine = new GameEngine();
        private DispatcherTimer timer = new DispatcherTimer();

        private bool isPaused = false;
        private int baseIntervalMs;
        private string difficultyName;
        private bool isReturningToMenu = false;

        private readonly Brush[] PieceColors = new Brush[]
        {
            Brushes.Transparent,
            new SolidColorBrush(Color.FromRgb(0x00, 0xF0, 0xF0)), // I
            new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0x00)), // O
            new SolidColorBrush(Color.FromRgb(0xA0, 0x00, 0xF0)), // T
            new SolidColorBrush(Color.FromRgb(0x00, 0xF0, 0x00)), // S
            new SolidColorBrush(Color.FromRgb(0xF0, 0x00, 0x00)), // Z
            new SolidColorBrush(Color.FromRgb(0x00, 0x00, 0xF0)), // J
            new SolidColorBrush(Color.FromRgb(0xF0, 0xA0, 0x00)), // L
        };
        private WaveOut outputDevice;
        private AudioFileReader audioFile;
        private LoopStream loopStream;


        public MainWindow(int difficultyIndex)
        {
            InitializeComponent();
            timer.Tick += Timer_Tick;
            if (difficultyIndex == 0) { baseIntervalMs = 800; difficultyName = "Лёгкий"; }
            else if (difficultyIndex == 2) { baseIntervalMs = 300; difficultyName = "Сложный"; }
            else { baseIntervalMs = 500; difficultyName = "Средний"; }
            AudioManager.PlayMusic("bgm.wav");
            UpdateSpeed();
            timer.Start();
            Redraw();
            UpdateInfo();
            FocusGame();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (isPaused || engine.IsGameOver) return;
            int oldScore = engine.Score;
            engine.Tick();
            Redraw();
            UpdateInfo();
            if (engine.Score > oldScore)
            {
                AudioManager.PlaySound("line.wav");
            }
            if (engine.IsGameOver)
            {
                GameOver();
            }
        }
        private void UpdateSpeed()
        {
            int interval = (int)(baseIntervalMs * Math.Pow(0.9, engine.Level - 1));
            if (interval < 80) interval = 80;
            timer.Interval = TimeSpan.FromMilliseconds(interval);
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (engine.IsGameOver) return;
            switch (e.Key)
            {
                case Key.Left: engine.TryMove(-1, 0); break;
                case Key.Right: engine.TryMove(1, 0); break;
                case Key.Down: engine.TryMove(0, 1); break;
                case Key.Up: engine.Rotate(); break;
                case Key.Space: engine.HardDrop(); break;
                case Key.P: TogglePause(); break;
                default: return;
            }
            Redraw();
            UpdateInfo();
            e.Handled = true;
        }
        private void TogglePause()
        {
            if (engine.IsGameOver) return;
            isPaused = !isPaused;
            if (isPaused)
            {
                timer.Stop();
                PauseOverlay.Visibility = Visibility.Visible;
                PauseButton.Content = "Продолжить";
            }
            else
            {
                timer.Start();
                PauseOverlay.Visibility = Visibility.Collapsed;
                PauseButton.Content = "Пауза";
            }
        }
        private void Pause_Click(object sender, RoutedEventArgs e)
        {
            TogglePause();
            FocusGame();
        }
        private void GameOver()
        {
            AudioManager.PlaySound("fail.wav");
            timer.Stop();
            FinalScoreText.Text = $"Ваш счёт: {engine.Score}";
            NameTextBox.Text = "";
            GameOverOverlay.Visibility = Visibility.Visible;
        }
        private void SaveRecord_Click(object sender, RoutedEventArgs e)
        {
            var records = Records.Load();
            Records.Add(records, NameTextBox.Text, engine.Score, difficultyName);
            GameOverOverlay.Visibility = Visibility.Collapsed;
            ToMenu_Click(null, null);
        }
        private void ToMenu_Click(object sender, RoutedEventArgs e)
        {
            if (outputDevice != null)
            {
                outputDevice.Stop();
            }
            ReturnToMenu();
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (isReturningToMenu) return;
            AudioManager.StopMusic();
            var menu = new MainMenu();
            menu.Show();
        }

        private void ReturnToMenu()
        {
            if (isReturningToMenu) return;
            isReturningToMenu = true;
            AudioManager.StopMusic();
            timer.Stop();
            var menu = new MainMenu();
            menu.Show();
            this.Hide();
            this.Dispatcher.InvokeAsync(() => this.Close());
        }
        private void Redraw()
        {
            GameCanvas.Children.Clear();
            for (int y = 0; y < GameEngine.BoardHeight; y++)
            {
                for (int x = 0; x < GameEngine.BoardWidth; x++)
                {
                    if (engine.Board[y, x] != 0)
                    {
                        DrawCell(GameCanvas, x, y, PieceColors[engine.Board[y, x]]);
                    }
                }
            }
            if (!engine.IsGameOver)
            {
                foreach (var (x, y) in engine.GetCells(engine.CurrentType, engine.CurrentRotation, engine.CurrentX, engine.CurrentY))
                {
                    if (y >= 0)
                        DrawCell(GameCanvas, x, y, PieceColors[engine.CurrentType + 1]);
                }
            }
        }
        private void DrawCell(Canvas canvas, int x, int y, Brush color)
        {
            var rect = new Rectangle
            {
                Width = 30 - 1,
                Height = 30 - 1,
                Fill = color,
                Stroke = Brushes.Black,
                StrokeThickness = 1
            };
            Canvas.SetLeft(rect, x * 30);
            Canvas.SetTop(rect, y * 30);
            canvas.Children.Add(rect);
        }
        private void UpdateInfo()
        {
            ScoreText.Text = engine.Score.ToString();
            LevelText.Text = engine.Level.ToString();
            UpdateSpeed();
            RedrawNextPiece();
        }
        private void RedrawNextPiece()
        {
            NextCanvas.Children.Clear();
            const int small = 24;
            var mask = new int[4, 4]; 
            var cells = engine.GetCells(engine.NextType, engine.NextRotation, 0, 0);
            int minX = 4, maxX = -1, minY = 4, maxY = -1;
            foreach (var (x, y) in cells)
            {
                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (y < minY) minY = y;
                if (y > maxY) maxY = y;
            }
            if (maxX < 0) return; 
            int w = (maxX - minX + 1) * small;
            int h = (maxY - minY + 1) * small;
            int offsetX = (120 - w) / 2;
            int offsetY = (120 - h) / 2;
            foreach (var (x, y) in cells)
            {
                var rect = new Rectangle
                {
                    Width = small - 1,
                    Height = small - 1,
                    Fill = PieceColors[engine.NextType + 1],
                    Stroke = Brushes.Black,
                    StrokeThickness = 1
                };
                Canvas.SetLeft(rect, offsetX + (x - minX) * small);
                Canvas.SetTop(rect, offsetY + (y - minY) * small);
                NextCanvas.Children.Add(rect);
            }
        }
        private void FocusGame()
        {
            Keyboard.Focus(this);
            Focus();
        }
    }
}