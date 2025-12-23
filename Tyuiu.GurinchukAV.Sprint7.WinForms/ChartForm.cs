using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.GurinchukAV.Sprint7.Lib;

namespace Tyuiu.GurinchukAV.Sprint7.WinForms
{
    public class ChartForm : Form
    {
        public ChartForm(List<Product> products)
        {
            this.Text = "Диаграмма поставщиков";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            var chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            var area = new ChartArea();
            chart.ChartAreas.Add(area);

            var series = new Series
            {
                Name = "Поставщики",
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true
            };

            var service = new DataService();
            var data = service.GetSupplierDistribution(products);

            foreach (var kvp in data)
            {
                series.Points.AddXY(kvp.Key, kvp.Value);
            }

            chart.Series.Add(series);
            this.Controls.Add(chart);
        }
    }
}
