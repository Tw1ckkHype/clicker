using System;
using System.Windows;
using System.Windows.Media;

namespace ClickerGame
{
    public partial class MainWindow : Window
    {
        private int _clicks = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ClickButton_Click(object sender, RoutedEventArgs e)
        {
            _clicks++;
            ClickCounter.Text = $"Счётчик: {_clicks}";
        }

    }
}