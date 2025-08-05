using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace MatchGame
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        DispatcherTimer _timer = new DispatcherTimer();
        int _tenthOfSecondsElapsed;
        int _matchesFound;

        int _currentPoint = 0;
        TextBlock _lastTextBlockClicked = null;
        bool _hasClickedBefore = false;

        public MainWindow()
        {
            InitializeComponent();

            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;

            SetUpGame();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            _tenthOfSecondsElapsed++;
            timeTextBlock.Text = (_tenthOfSecondsElapsed / 10.0f).ToString("0.0s");

            if (_matchesFound == 8)
            {
                _timer.Stop();
                timeTextBlock.Text = $"{timeTextBlock.Text} - Play Again";
            }
        }

        private void SetUpGame()
        {
            List<string> animalEmojis = new List<string>
            {
                "🐙", "🐙",
                "🐶", "🐶",
                "🐱", "🐱",
                "🐰", "🐰",
                "🐼", "🐼",
                "🐨", "🐨",
                "🐷", "🐷",
                "🐸", "🐸"
            };

            Random random = new Random();

            IEnumerable<TextBlock> textBlocks = mainGrid.Children.OfType<TextBlock>();
            foreach (TextBlock textBlock in textBlocks)
            {
                if (textBlock == timeTextBlock) continue;

                int index = random.Next(animalEmojis.Count);
                string nextEmoji = animalEmojis[index];

                textBlock.Text = nextEmoji;
                textBlock.Visibility = Visibility.Visible;
                animalEmojis.RemoveAt(index);
            }

            _matchesFound = 0;
            _tenthOfSecondsElapsed = 0;
            _currentPoint = 0;
            pointTextBlock.Text = _currentPoint.ToString();

            _timer.Start();
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            TextBlock textBlock = sender as TextBlock ?? throw new ArgumentException("Missing A Text Block");
            
            // If hasn't clicked before
            if (!_hasClickedBefore)
            {
                _lastTextBlockClicked = textBlock;
                textBlock.Visibility = Visibility.Hidden;

                choosingOrChoosedTextBlock.Text = "Choosed";
                currentlyChoosingTextBlock.Text = textBlock.Text;
                
                _hasClickedBefore = true;
            }

            // If has clicked && match
            else if (_lastTextBlockClicked.Text == textBlock.Text)
            {
                textBlock.Visibility = Visibility.Hidden;

                _matchesFound++;
                _currentPoint += 20;
                pointTextBlock.Text = _currentPoint.ToString();
                    
                currentlyChoosingTextBlock.Text = "?";
                choosingOrChoosedTextBlock.Text = "Choosing...";

                _lastTextBlockClicked = null;
                _hasClickedBefore = false;
            }

            // If has clicked && !match
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;

                _currentPoint -= 10;
                if (_currentPoint < 0)
                {
                    _currentPoint = 0;
                }
                pointTextBlock.Text = _currentPoint.ToString();

                currentlyChoosingTextBlock.Text = "?";
                choosingOrChoosedTextBlock.Text = "Choosing...";

                _lastTextBlockClicked = null;
                _hasClickedBefore = false;
            }
        }

        private void TimeTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound == 8)
            {
                SetUpGame();
            }
        }
    }
}
