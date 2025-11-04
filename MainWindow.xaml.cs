using System.Text;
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

namespace laba_15_GameWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly List<string> animalEmoji = new List<string>()
            {
                "🦊","🦊", "🐻","🐻",
                "🐼","🐼", "🐨","🐨",
                "🐯","🐯", "🐷","🐷",
                "🐸","🐸", "🐔","🐔",
                "🐧","🐧", "🐤","🐤",
            };
        private const int TotalPairs = 10;
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private int _tenthsOfSecondsElapsed;
        private int _matchesFound;
        private readonly Random _random = new Random();
        TextBlock _lastTextBlockClicked;
        private bool _findingMatch = false;
        public MainWindow()
        {
            InitializeComponent();
            IntilializeTimer();
            SetUpGame();
        }
        private void IntilializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text=$"{_tenthsOfSecondsElapsed / 10F:0.0}s";
            if (_matchesFound == TotalPairs)
            {
                _timer.Stop();
                timeTextBlock.Text += " - Play again?";
            }
        }
        private void AssignRandomEmojis()
        {
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    textBlock.Visibility = Visibility.Visible;
                    int index = _random.Next(animalEmoji.Count);
                    string nextEmoji = animalEmoji[index];
                    textBlock.Text = nextEmoji;
                    animalEmoji.RemoveAt(index);
                }
            }
        }
        private void SetUpGame()
        {
            AssignRandomEmojis();
            _timer.Start();
            _tenthsOfSecondsElapsed = 0;
            _matchesFound = 0;
        }

        private void TextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is TextBlock clickeTextBlock && clickeTextBlock.Visibility == Visibility.Visible))
                return;
            if (!_findingMatch)
            {
                clickeTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickeTextBlock;
                _findingMatch = true;
                return;
            }
            if (clickeTextBlock == _lastTextBlockClicked)
            {
                return;
            }
            if (clickeTextBlock.Text == _lastTextBlockClicked.Text)
            {
                clickeTextBlock.Visibility = Visibility.Hidden;
                _matchesFound++;
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
            }
            _findingMatch = false;
        }
        private void TimerTextBlock_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_matchesFound == TotalPairs)
            {
                SetUpGame();
            }
        }
    }
}