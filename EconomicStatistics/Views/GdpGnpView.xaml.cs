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
    public partial class GdpGnpView : UserControl
    {
        private readonly GdpGnpService _service = new GdpGnpService();

        public GdpGnpView()
        {
            InitializeComponent();
            Loaded += (s, e) => InitializeData();
        }

        private void InitializeData()
        {
            var data = _service.GetData();
            DataGrid.ItemsSource = data;

            var extremes = _service.GetExtremes();
            MaxGdpGrowthText.Text = $"{extremes.maxGdpGrowth:N2}%";
            MinGdpGrowthText.Text = $"{extremes.minGdpGrowth:N2}%";
            MaxGnpGrowthText.Text = $"{extremes.maxGnpGrowth:N2}%";
            MinGnpGrowthText.Text = $"{extremes.minGnpGrowth:N2}%";

            if (data != null)
            {
                DrawGdpGnpChart(data);
            }
        }

        private void DrawGdpGnpChart(List<GdpGnpData> data)
        {
            // Реализация метода рисования графика
        }
    }
}