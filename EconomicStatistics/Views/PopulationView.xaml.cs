using EconomicStatistics.Models;
using EconomicStatistics.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Linq;
using System.Collections.Generic;

namespace EconomicStatistics.Views
{
    public partial class PopulationView : UserControl
    {
        private readonly PopulationService _service = new PopulationService();

        public PopulationView()
        {
            InitializeComponent();
            Loaded += (s, e) => InitializeData();
        }

        private void InitializeData()
        {
            var data = _service.GetData();
            DataGrid.ItemsSource = data;

            var (maxGrowth, minGrowth) = _service.GetExtremes();
            MaxGrowthText.Text = $"{maxGrowth:N2}%";
            MinGrowthText.Text = $"{minGrowth:N2}%";

            if (data != null)
            {
                DrawPopulationChart(data);
            }
        }

        private void DrawPopulationChart(List<PopulationData> data)
        {
            // Реализация метода рисования графика
        }
    }
}