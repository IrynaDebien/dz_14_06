using Microsoft.WindowsAPICodePack.Dialogs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace dz.PagesViews
{
    public partial class Page5 : Page
    {
        public Page5()
        {
            InitializeComponent();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new CommonOpenFileDialog();
            dlg.IsFolderPicker = true;

            if (dlg.ShowDialog() == CommonFileDialogResult.Ok)
            {
                DirBox.Text = dlg.FileName;
            }
        }

        private async void Search_Click(object sender, RoutedEventArgs e)
        {
            ResultText.Text = "";
            CurrentFileText.Text = "";

            string dir = DirBox.Text;
            string word = WordBox.Text;

            if (!Directory.Exists(dir))
            {
                MessageBox.Show("Директория не найдена");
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
                var results = await Task.Run(() => SearchInDirectory(dir, word));

                ResultText.Text = "";

                foreach (var r in results)
                {
                    ResultText.Text +=
                        $"Название файла: {r.FileName}\n" +
                        $"Путь к файлу: {r.Path}\n" +
                        $"Количество вхождений: {r.Count}\n\n";
                }

                CurrentFileText.Text = "Поиск завершён.";
            }
            catch (Exception ex)
            {
                ResultText.Text = "Ошибка: " + ex.Message;
            }
        }

        private List<SearchResult> SearchInDirectory(string dir, string word)
        {
            List<SearchResult> results = new List<SearchResult>();

            foreach (var file in Directory.GetFiles(dir, "*.*", SearchOption.AllDirectories))
            {
                // Показываем текущий файл
                Dispatcher.Invoke(() =>
                {
                    CurrentFileText.Text = $"Сканирую: {file}";
                });

                try
                {
                    string text = File.ReadAllText(file);
                    int count = CountWord(text, word);

                    results.Add(new SearchResult
                    {
                        FileName = Path.GetFileName(file),
                        Path = file,
                        Count = count
                    });
                }
                catch
                {
                    // пропускаем файлы, которые нельзя прочитать
                }
            }

            return results;
        }

        private int CountWord(string text, string word)
        {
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

    public class SearchResult
    {
        public string? FileName { get; set; }
        public string? Path { get; set; }
        public int Count { get; set; }
    }
}

