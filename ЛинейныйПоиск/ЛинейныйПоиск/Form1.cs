using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЛинейныйПоиск
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // Массив данных для поиска
            string[] data = { "яблоко", "банан", "вишня", "апельсин", "груша", "киви", "манго" };

            // Очищаем список результатов
            listBoxResults.Items.Clear();

            // Получаем текст для поиска
            string searchText = textBoxInput.Text;

            // Проверяем, что текст не пустой
            if (string.IsNullOrEmpty(searchText))
            {
                listBoxResults.Items.Add("Введите текст для поиска");
                return;
            }

            // ЛИНЕЙНЫЙ ПОИСК
            bool found = false;

            for (int i = 0; i < data.Length; i++)
            {
                // Сравниваем без учета регистра
                if (data[i].IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    listBoxResults.Items.Add($"Найдено: {data[i]} (индекс {i})");
                    found = true;
                }
            }

            // Если ничего не нашли
            if (!found)
            {
                listBoxResults.Items.Add("Результатов не найдено");
            }
        }
    }
}
