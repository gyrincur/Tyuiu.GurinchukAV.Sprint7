using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tyuiu.GurinchukAV.Sprint7.WinForms
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "О программе";
            this.Size = new Size(450, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            var info = new Label
            {
                Text = "Спринт 7»\n\n" +
                       "Студент: Гуринчук Анастасия Витальевна\n" +
                       "Группа: ИБККСб-25-1\n" +
                       "Вариант: 5\n\n" +
                       "Функции:\n" +
                       "• Ввод/редактирование товаров\n" +
                       "• Поиск по коду\n" +
                       "• Сортировка по наименованию\n" +
                       "• Фильтрация по поставщику\n" +
                       "• Расчёт общей стоимости\n" +
                       "• Сохранение/загрузка (CSV)\n" +
                       "• Диаграмма распределения",
                Location = new Point(20, 20),
                Size = new Size(400, 220),
                Font = new Font("Segoe UI", 10)
            };

            var btn = new Button { Text = "Закрыть", Location = new Point(175, 240), Width = 100 };
            btn.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { info, btn });
        }
    }
}
