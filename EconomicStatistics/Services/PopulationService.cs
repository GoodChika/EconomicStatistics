using EconomicStatistics.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EconomicStatistics.Services
{
    public class PopulationService
    {
        private List<PopulationData>? _data;

        public PopulationService()
        {
            _data = LoadData();
            if (_data != null && _data.Count > 1)
            {
                CalculateGrowthPercents();
            }
        }

        private List<PopulationData>? LoadData()
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "population.json");
                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<PopulationData>>(json);
            }
            catch
            {
                return null;
            }
        }

        private void CalculateGrowthPercents()
        {
            if (_data == null) return;

            for (int i = 1; i < _data.Count; i++)
            {
                _data[i].GrowthPercent = ((_data[i].TotalPopulation - _data[i - 1].TotalPopulation) /
                                       (decimal)_data[i - 1].TotalPopulation) * 100;
            }
        }

        public List<PopulationData> GetData() => _data ?? new List<PopulationData>();

        public (decimal maxGrowth, decimal minGrowth) GetExtremes()
        {
            if (_data == null || !_data.Any())
                return (0, 0);

            return (
                _data.Max(d => d.GrowthPercent),
                _data.Min(d => d.GrowthPercent)
            );
        }
    }
}