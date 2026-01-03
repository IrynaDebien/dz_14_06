using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace dz.PagesViews
{
    public partial class Page1 : Page
    {
        private readonly List<ProgressBar> bars = new();
        private readonly Random rnd = new();

        public Page1()
        {
            InitializeComponent();
        }

        private void CreateBars_Click(object sender, RoutedEventArgs e)
        {
            BarsPanel.Children.Clear();
            bars.Clear();

            if (!int.TryParse(CountBox.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное число");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                ProgressBar bar = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = 100,
                    Height = 25,
                    Width = 500,
                    Value = 0,
                    Foreground = new SolidColorBrush(GetRandomColor())
                };

                bars.Add(bar);
                BarsPanel.Children.Add(bar);
            }
        }

        private void StartBars_Click(object sender, RoutedEventArgs e)
        {
            foreach (var bar in bars)
            {
                Thread t = new Thread(() => AnimateBar(bar));
                t.IsBackground = true;
                t.Start();
            }
        }

        private void AnimateBar(ProgressBar bar)
        {
            int speed = rnd.Next(5, 20);
            Color color = GetRandomColor();

            Dispatcher.Invoke(() =>
            {
                bar.Foreground = new SolidColorBrush(color);
            });

            while (true)
            {
                Thread.Sleep(speed * 20);

                bool isDone = false;

                Dispatcher.Invoke(() =>
                {
                    if (bar.Value < 100)
                        bar.Value += 1;

                    if (bar.Value >= 100)
                        isDone = true;
                });

                if (isDone)
                    break;
            }
        }



        private Color GetRandomColor()
        {
            return Color.FromRgb(
                (byte)rnd.Next(256),
                (byte)rnd.Next(256),
                (byte)rnd.Next(256)
            );
        }
    }
}
