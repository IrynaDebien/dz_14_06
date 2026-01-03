using Microsoft.Win32;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace dz.PagesViews
{
    public partial class Page4 : Page
    {
        public Page4()
        {
            InitializeComponent();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Текстовые файлы|*.txt|Все файлы|*.*";

            if (dlg.ShowDialog() == true)
            {
                FilePathBox.Text = dlg.FileName;
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            ResultText.Text = "";

            string path = FilePathBox.Text;
            string word = WordBox.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден");
                return;
            }

            if (string.IsNullOrWhiteSpace(word))
            {
                MessageBox.Show("Введите слово для поиска");
                return;
            }

            ResultText.Text = "Поиск...";

            try
            {
                int count = await Task.Run(() => CountWordInFile(path, word));

                ResultText.Text = $"Слово \"{word}\" встречается {count} раз(а).";
            }
            catch (Exception ex)
            {
                ResultText.Text = "Ошибка: " + ex.Message;
            }
        }

        private int CountWordInFile(string path, string word)
        {
            string text = File.ReadAllText(path);
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                index += word.Length;
            }

            return count;
        }
    }
}
