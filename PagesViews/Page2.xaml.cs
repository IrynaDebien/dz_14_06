using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace dz.PagesViews
{
    public partial class Page2 : Page
    {
        private readonly List<ProgressBar> horses = new();
        private readonly List<string> finishOrder = new();
        private readonly Random rnd = new();

        public Page2()
        {
            InitializeComponent();
            CreateHorses();
        }

        private void CreateHorses()
        {
            HorsesPanel.Children.Clear();
            horses.Clear();

            for (int i = 1; i <= 5; i++)
            {
                ProgressBar bar = new ProgressBar
                {
                    Minimum = 0,
                    Maximum = 100,
                    Height = 25,
                    Width = 500,
                    Value = 0,
                    Margin = new Thickness(0, 5, 0, 5),
                    Foreground = new SolidColorBrush(GetRandomColor())
                };

                horses.Add(bar);

                StackPanel row = new StackPanel { Orientation = Orientation.Horizontal };
                row.Children.Add(new TextBlock
                {
                    Text = $"Лошадь {i}: ",
                    Width = 80,
                    VerticalAlignment = VerticalAlignment.Center
                });
                row.Children.Add(bar);

                HorsesPanel.Children.Add(row);
            }
        }

        private void StartRace_Click(object sender, RoutedEventArgs e)
        {
            ResultsText.Text = "";
            finishOrder.Clear();

            foreach (var horse in horses)
            {
                horse.Value = 0;
            }

            for (int i = 0; i < horses.Count; i++)
            {
                int index = i;
                Thread t = new Thread(() => RunHorse(index));
                t.IsBackground = true;
                t.Start();
            }
        }

        private void RunHorse(int index)
        {
            ProgressBar bar = horses[index];
            string horseName = $"Лошадь {index + 1}";

            while (true)
            {
                Thread.Sleep(rnd.Next(50, 200)); // случайная скорость

                bool finished = false;

                Dispatcher.Invoke(() =>
                {
                    if (bar.Value < 100)
                        bar.Value += rnd.Next(1, 5); // случайный шаг

                    if (bar.Value >= 100)
                        finished = true;
                });

                if (finished)
                {
                    lock (finishOrder)
                    {
                        finishOrder.Add(horseName);

                        if (finishOrder.Count == 5)
                            ShowResults();
                    }
                    break;
                }
            }
        }

        private void ShowResults()
        {
            Dispatcher.Invoke(() =>
            {
                ResultsText.Text = "🏆 Результаты гонки:\n\n";
                for (int i = 0; i < finishOrder.Count; i++)
                {
                    ResultsText.Text += $"{i + 1} место — {finishOrder[i]}\n";
                }
            });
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
