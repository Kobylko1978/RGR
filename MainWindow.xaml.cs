using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace RingwormSimulation
{
    public partial class MainWindow : Window
    {
        private SimulationEngine _engine;
        private DispatcherTimer _timer;
        private int _currentTick = 0;
        private WriteableBitmap _wb;
        private uint[] _pixelData;
        private int _stride;

        public MainWindow()
        {
            InitializeComponent();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
            _timer.Tick += (s, e) => PerformStep();

            // Авто-ініціалізація при завантаженні вікна
            this.Loaded += (s, e) => InitializeSimulation();
        }

        private void InitializeSimulation()
        {
            _timer.Stop();
            BtnAuto.Content = "Авто ▶️";
            BtnAuto.ClearValue(BackgroundProperty);

            // Зчитуємо дані з твоїх TextBox
            if (!int.TryParse(TxtSize.Text, out int size)) size = 601;

            // Важливо: Replace(',', '.') допомагає, якщо користувач ввів кому замість крапки
            if (!double.TryParse(TxtProb.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double prob)) prob = 0.5;

            if (!int.TryParse(TxtDuration.Text, out int duration)) duration = 6;

            // Створюємо двигун з ТРЬОМА параметрами
            _engine = new SimulationEngine(size, prob, duration);
            _currentTick = 0;

            // Налаштовуємо графіку
            _wb = new WriteableBitmap(_engine.Size, _engine.Size, 96, 96, PixelFormats.Bgra32, null);
            _stride = _engine.Size * 4;
            _pixelData = new uint[_engine.Size * _engine.Size];
            ImgSimulation.Source = _wb;

            UpdateUI();
        }

        private void PerformStep()
        {
            if (_engine == null) return;
            _engine.Step();
            _currentTick++;
            UpdateUI();
        }

        private void UpdateUI()
        {
            int infected = 0, immune = 0;
            int size = _engine.Size;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    var state = _engine.Grid[x, y].State;
                    uint color = 0xFFFDF5E6; // Колір здорової шкіри

                    if (state == CellState.Infected)
                    {
                        color = 0xFFCD5C5C; // Червоний
                        infected++;
                    }
                    else if (state == CellState.Immune)
                    {
                        color = 0xFF20B2AA; // Бірюзовий
                        immune++;
                    }
                    _pixelData[y * size + x] = color;
                }
            }

            _wb.WritePixels(new Int32Rect(0, 0, size, size), _pixelData, _stride, 0);
            TxtTick.Text = $"Крок симуляції: {_currentTick}";
            StatInfected.Text = infected.ToString();
            StatImmune.Text = immune.ToString();
        }

        private void BtnInit_Click(object sender, RoutedEventArgs e) => InitializeSimulation();
        private void BtnStep_Click(object sender, RoutedEventArgs e) => PerformStep();
        private void BtnAuto_Click(object sender, RoutedEventArgs e)
        {
            if (_timer.IsEnabled)
            {
                _timer.Stop();
                BtnAuto.Content = "Авто ▶️";
                BtnAuto.ClearValue(BackgroundProperty);
            }
            else
            {
                _timer.Start();
                BtnAuto.Content = "Стоп ⏹️";
                BtnAuto.Background = Brushes.IndianRed;
            }
        }
    }
}