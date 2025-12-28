using System;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace ReactionGame
{
    public enum Difficulty { Easy, Medium, Hard }

    public partial class MainWindow : Window
    {
        private readonly Random random = new();
        private readonly DispatcherTimer gameTimer = new();
        private readonly DispatcherTimer spawnTimer = new();

        private int score = 0;
        private int missed = 0;
        private int hits = 0;
        private int totalTargets = 0;
        private int timeLeft = 30;
        private int highScoreEasy = 0;
        private int highScoreMedium = 0;
        private int highScoreHard = 0;
        private bool isPlaying = false;
        private bool soundEnabled = true;
        private Difficulty currentDifficulty = Difficulty.Medium;

        // Difficulty settings
        private int gameDuration;
        private int baseSpawnInterval;
        private double lifetimeMultiplier;

        // Sound players
        private SoundGenerator soundGen = new();

        public MainWindow()
        {
            InitializeComponent();

            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += GameTimer_Tick;

            spawnTimer.Tick += SpawnTimer_Tick;

            SetDifficulty(Difficulty.Medium);
        }

        #region Difficulty Selection

        private void EasyButton_Click(object sender, RoutedEventArgs e)
        {
            SetDifficulty(Difficulty.Easy);
            PlaySound(SoundType.Click);
        }

        private void MediumButton_Click(object sender, RoutedEventArgs e)
        {
            SetDifficulty(Difficulty.Medium);
            PlaySound(SoundType.Click);
        }

        private void HardButton_Click(object sender, RoutedEventArgs e)
        {
            SetDifficulty(Difficulty.Hard);
            PlaySound(SoundType.Click);
        }

        private void SetDifficulty(Difficulty difficulty)
        {
            currentDifficulty = difficulty;

            // Reset button borders
            EasyButton.BorderThickness = new Thickness(0);
            MediumButton.BorderThickness = new Thickness(0);
            HardButton.BorderThickness = new Thickness(0);

            switch (difficulty)
            {
                case Difficulty.Easy:
                    gameDuration = 45;
                    baseSpawnInterval = 1000;
                    lifetimeMultiplier = 1.5;
                    EasyButton.BorderThickness = new Thickness(3);
                    EasyButton.BorderBrush = new SolidColorBrush(Colors.White);
                    DifficultyText.Text = "EASY";
                    DifficultyText.Foreground = new SolidColorBrush(Color.FromRgb(39, 174, 96));
                    HighScoreText.Text = highScoreEasy.ToString();
                    break;

                case Difficulty.Medium:
                    gameDuration = 30;
                    baseSpawnInterval = 800;
                    lifetimeMultiplier = 1.0;
                    MediumButton.BorderThickness = new Thickness(3);
                    MediumButton.BorderBrush = new SolidColorBrush(Colors.White);
                    DifficultyText.Text = "MEDIUM";
                    DifficultyText.Foreground = new SolidColorBrush(Color.FromRgb(243, 156, 18));
                    HighScoreText.Text = highScoreMedium.ToString();
                    break;

                case Difficulty.Hard:
                    gameDuration = 20;
                    baseSpawnInterval = 500;
                    lifetimeMultiplier = 0.7;
                    HardButton.BorderThickness = new Thickness(3);
                    HardButton.BorderBrush = new SolidColorBrush(Colors.White);
                    DifficultyText.Text = "HARD";
                    DifficultyText.Foreground = new SolidColorBrush(Color.FromRgb(231, 76, 60));
                    HighScoreText.Text = highScoreHard.ToString();
                    break;
            }
        }

        #endregion

        #region Sound

        private void SoundToggleButton_Click(object sender, RoutedEventArgs e)
        {
            soundEnabled = !soundEnabled;
            SoundToggleButton.Content = soundEnabled ? "ON" : "OFF";
            SoundToggleButton.Background = new SolidColorBrush(
                soundEnabled ? Color.FromRgb(0, 255, 136) : Color.FromRgb(100, 100, 100));

            if (soundEnabled) PlaySound(SoundType.Click);
        }

        private void PlaySound(SoundType type)
        {
            if (!soundEnabled) return;
            Task.Run(() => soundGen.Play(type));
        }

        #endregion

        #region Game Flow

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            PlaySound(SoundType.Click);
            StartCountdown();
        }

        private void PlayAgainButton_Click(object sender, RoutedEventArgs e)
        {
            PlaySound(SoundType.Click);
            StartCountdown();
        }

        private void MainMenuButton_Click(object sender, RoutedEventArgs e)
        {
            PlaySound(SoundType.Click);
            GameOverOverlay.Visibility = Visibility.Collapsed;
            StartOverlay.Visibility = Visibility.Visible;
        }

        private async void StartCountdown()
        {
            StartOverlay.Visibility = Visibility.Collapsed;
            GameOverOverlay.Visibility = Visibility.Collapsed;
            CountdownOverlay.Visibility = Visibility.Visible;

            for (int i = 3; i >= 1; i--)
            {
                CountdownText.Text = i.ToString();
                PlaySound(SoundType.Countdown);
                await Task.Delay(800);
            }

            CountdownText.Text = "GO!";
            PlaySound(SoundType.GameStart);
            await Task.Delay(500);

            CountdownOverlay.Visibility = Visibility.Collapsed;
            StartGame();
        }

        private void StartGame()
        {
            // Reset game state
            score = 0;
            missed = 0;
            hits = 0;
            totalTargets = 0;
            timeLeft = gameDuration;
            isPlaying = true;

            // Update UI
            ScoreText.Text = "0";
            MissedText.Text = "0";
            TimeText.Text = timeLeft.ToString();

            // Clear any existing targets
            GameCanvas.Children.Clear();

            // Set spawn interval based on difficulty
            spawnTimer.Interval = TimeSpan.FromMilliseconds(baseSpawnInterval);

            // Start timers
            gameTimer.Start();
            spawnTimer.Start();
        }

        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            timeLeft--;
            TimeText.Text = timeLeft.ToString();

            // Warning sound at 5 seconds
            if (timeLeft <= 5 && timeLeft > 0)
            {
                PlaySound(SoundType.Warning);
                TimeText.Foreground = new SolidColorBrush(Color.FromRgb(255, 71, 87));
            }

            // Speed up spawning as time decreases
            double progress = 1.0 - (double)timeLeft / gameDuration;
            int newInterval = (int)(baseSpawnInterval * (1.0 - progress * 0.4));
            spawnTimer.Interval = TimeSpan.FromMilliseconds(Math.Max(newInterval, 300));

            if (timeLeft <= 0)
            {
                EndGame();
            }
        }

        private void SpawnTimer_Tick(object? sender, EventArgs e)
        {
            if (!isPlaying) return;
            SpawnTarget();
        }

        private void EndGame()
        {
            isPlaying = false;
            gameTimer.Stop();
            spawnTimer.Stop();

            PlaySound(SoundType.GameOver);

            // Reset time text color
            TimeText.Foreground = new SolidColorBrush(Color.FromRgb(255, 107, 107));

            // Clear remaining targets
            GameCanvas.Children.Clear();

            // Calculate accuracy
            int accuracy = totalTargets > 0 ? (int)((double)hits / totalTargets * 100) : 0;

            // Check for high score based on difficulty
            bool isNewHighScore = false;
            switch (currentDifficulty)
            {
                case Difficulty.Easy:
                    if (score > highScoreEasy) { highScoreEasy = score; isNewHighScore = true; }
                    HighScoreText.Text = highScoreEasy.ToString();
                    break;
                case Difficulty.Medium:
                    if (score > highScoreMedium) { highScoreMedium = score; isNewHighScore = true; }
                    HighScoreText.Text = highScoreMedium.ToString();
                    break;
                case Difficulty.Hard:
                    if (score > highScoreHard) { highScoreHard = score; isNewHighScore = true; }
                    HighScoreText.Text = highScoreHard.ToString();
                    break;
            }

            if (isNewHighScore)
            {
                PlaySound(SoundType.HighScore);
            }

            // Update game over screen
            FinalScoreText.Text = $"Final Score: {score}";
            AccuracyText.Text = $"Accuracy: {accuracy}% ({hits}/{totalTargets} hits)";
            NewHighScoreText.Text = isNewHighScore ? "NEW HIGH SCORE!" : "";

            // Show game over overlay
            GameOverOverlay.Visibility = Visibility.Visible;
        }

        #endregion

        #region Target Spawning

        private void SpawnTarget()
        {
            // Determine target type and properties
            int roll = random.Next(100);
            Color color;
            int points;
            int size;
            int baseLifetime;
            bool isBomb = false;

            if (roll < 3) // 3% chance for gold
            {
                color = Color.FromRgb(255, 215, 0);
                points = 50;
                size = 35;
                baseLifetime = 600;
            }
            else if (roll < 13) // 10% chance for bomb (on medium/hard)
            {
                if (currentDifficulty != Difficulty.Easy)
                {
                    color = Color.FromRgb(255, 71, 87);
                    points = -30;
                    size = 55;
                    baseLifetime = 1800;
                    isBomb = true;
                }
                else
                {
                    // Convert to green on easy mode
                    color = Color.FromRgb(0, 255, 136);
                    points = 10;
                    size = 60;
                    baseLifetime = 1500;
                }
            }
            else if (roll < 30) // 17% chance for blue
            {
                color = Color.FromRgb(0, 212, 255);
                points = 20;
                size = 50;
                baseLifetime = 1200;
            }
            else // 70% chance for green
            {
                color = Color.FromRgb(0, 255, 136);
                points = 10;
                size = 60;
                baseLifetime = 1500;
            }

            int lifetime = (int)(baseLifetime * lifetimeMultiplier);

            // Create the target
            var target = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = new SolidColorBrush(color),
                Stroke = new SolidColorBrush(isBomb ? Colors.White : Colors.White),
                StrokeThickness = isBomb ? 3 : 2,
                Cursor = Cursors.Hand,
                Tag = new TargetInfo { Points = points, IsBomb = isBomb }
            };

            // Add glow effect
            target.Effect = new System.Windows.Media.Effects.DropShadowEffect
            {
                Color = color,
                BlurRadius = isBomb ? 20 : 15,
                ShadowDepth = 0
            };

            // Add bomb indicator
            if (isBomb)
            {
                target.StrokeDashArray = new DoubleCollection { 2, 2 };
            }

            // Position randomly
            double maxX = GameCanvas.ActualWidth - size;
            double maxY = GameCanvas.ActualHeight - size;

            if (maxX <= 0) maxX = 700;
            if (maxY <= 0) maxY = 450;

            double x = random.NextDouble() * maxX;
            double y = random.NextDouble() * maxY;

            Canvas.SetLeft(target, x);
            Canvas.SetTop(target, y);

            // Click handler
            target.MouseLeftButtonDown += Target_Click;

            // Add to canvas
            GameCanvas.Children.Add(target);
            totalTargets++;

            // Auto-remove after lifetime
            var removeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(lifetime) };
            removeTimer.Tick += (s, e) =>
            {
                removeTimer.Stop();
                if (GameCanvas.Children.Contains(target))
                {
                    GameCanvas.Children.Remove(target);
                    if (isPlaying && !isBomb)
                    {
                        missed++;
                        MissedText.Text = missed.ToString();
                        PlaySound(SoundType.Miss);
                    }
                }
            };
            removeTimer.Start();
        }

        private void Target_Click(object sender, MouseButtonEventArgs e)
        {
            if (!isPlaying) return;

            var target = sender as Ellipse;
            if (target == null) return;

            // Get target info from tag
            var info = (TargetInfo)target.Tag;
            int points = info.Points;

            score += points;
            if (score < 0) score = 0;
            ScoreText.Text = score.ToString();

            if (info.IsBomb)
            {
                PlaySound(SoundType.Bomb);
            }
            else
            {
                hits++;
                PlaySound(points >= 50 ? SoundType.GoldHit : SoundType.Hit);
            }

            // Show points popup
            ShowPointsPopup(target, points);

            // Remove target
            GameCanvas.Children.Remove(target);
        }

        private void ShowPointsPopup(Ellipse target, int points)
        {
            var popup = new TextBlock
            {
                Text = points >= 0 ? $"+{points}" : $"{points}",
                FontSize = 24,
                FontWeight = FontWeights.Bold,
                Foreground = points >= 0 ? target.Fill : new SolidColorBrush(Color.FromRgb(255, 71, 87))
            };

            double x = Canvas.GetLeft(target) + target.Width / 2 - 20;
            double y = Canvas.GetTop(target) - 15;

            Canvas.SetLeft(popup, x);
            Canvas.SetTop(popup, y);
            GameCanvas.Children.Add(popup);

            // Animate and remove popup
            var popupTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
            popupTimer.Tick += (s, e) =>
            {
                popupTimer.Stop();
                if (GameCanvas.Children.Contains(popup))
                    GameCanvas.Children.Remove(popup);
            };
            popupTimer.Start();
        }

        #endregion
    }

    public class TargetInfo
    {
        public int Points { get; set; }
        public bool IsBomb { get; set; }
    }

    public enum SoundType
    {
        Click,
        Hit,
        GoldHit,
        Miss,
        Bomb,
        Countdown,
        GameStart,
        GameOver,
        HighScore,
        Warning
    }

    public class SoundGenerator
    {
        public void Play(SoundType type)
        {
            try
            {
                int frequency;
                int duration;

                switch (type)
                {
                    case SoundType.Click:
                        Console.Beep(800, 50);
                        break;
                    case SoundType.Hit:
                        Console.Beep(880, 80);
                        Console.Beep(1100, 80);
                        break;
                    case SoundType.GoldHit:
                        Console.Beep(880, 60);
                        Console.Beep(1100, 60);
                        Console.Beep(1320, 60);
                        Console.Beep(1760, 100);
                        break;
                    case SoundType.Miss:
                        Console.Beep(300, 150);
                        break;
                    case SoundType.Bomb:
                        Console.Beep(200, 100);
                        Console.Beep(150, 100);
                        Console.Beep(100, 150);
                        break;
                    case SoundType.Countdown:
                        Console.Beep(600, 100);
                        break;
                    case SoundType.GameStart:
                        Console.Beep(800, 100);
                        Console.Beep(1000, 100);
                        Console.Beep(1200, 150);
                        break;
                    case SoundType.GameOver:
                        Console.Beep(400, 200);
                        Console.Beep(350, 200);
                        Console.Beep(300, 300);
                        break;
                    case SoundType.HighScore:
                        Console.Beep(880, 100);
                        Console.Beep(988, 100);
                        Console.Beep(1100, 100);
                        Console.Beep(1320, 100);
                        Console.Beep(1760, 200);
                        break;
                    case SoundType.Warning:
                        Console.Beep(500, 100);
                        break;
                }
            }
            catch
            {
                // Ignore sound errors on systems that don't support Console.Beep
            }
        }
    }
}
