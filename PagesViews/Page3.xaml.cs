using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace dz.PagesViews
{
    public partial class Page3 : Page
    {
        public Page3()
        {
            InitializeComponent();
        }

        private async void Calculate_Click(object sender, RoutedEventArgs e)
        {
            NumbersText.Text = "";
            ResultText.Text = "";

            if (!long.TryParse(LimitBox.Text, out long limit) || limit < 0)
            {
                MessageBox.Show("Введите корректное число");
                return;
            }

            ResultText.Text = "Вычисление...";

            var sw = Stopwatch.StartNew();

            // Асинхронный расчёт
            List<long> fibNumbers = await Task.Run(() => CalculateFibonacci(limit));

            sw.Stop();

            // Вывод результата
            ResultText.Text = $"Найдено {fibNumbers.Count} чисел Фибоначчи до {limit}\n" +
                              $"Время выполнения: {sw.ElapsedMilliseconds} мс";

            NumbersText.Text = string.Join(", ", fibNumbers);
        }

        private List<long> CalculateFibonacci(long limit)
        {
            List<long> list = new List<long>();

            long a = 0;
            long b = 1;

            list.Add(a);

            while (b <= limit)
            {
                list.Add(b);
                long temp = a + b;
                a = b;
                b = temp;
            }

            return list;
        }
    }
}
