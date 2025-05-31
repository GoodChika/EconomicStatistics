using EconomicStatistics.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EconomicStatistics.Services
{
    public class GdpGnpService
    {
        private List<GdpGnpData>? _data;

        public GdpGnpService()
        {
            _data = LoadData();
            if (_data != null && _data.Count > 1)
            {
                CalculateGrowthPercents();
            }
        }

        private List<GdpGnpData>? LoadData()
        {
            try
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "gdp_gnp.json");
                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<List<GdpGnpData>>(json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
                return null;
            }
        }

        private void CalculateGrowthPercents()
        {
            if (_data == null) return;

            for (int i = 1; i < _data.Count; i++)
            {
                _data[i].GdpGrowthPercent = ((_data[i].Gdp - _data[i - 1].Gdp) / _data[i - 1].Gdp) * 100;
                _data[i].GnpGrowthPercent = ((_data[i].Gnp - _data[i - 1].Gnp) / _data[i - 1].Gnp) * 100;
            }
        }

        public List<GdpGnpData> GetData() => _data ?? new List<GdpGnpData>();

        public (decimal maxGdpGrowth, decimal minGdpGrowth, decimal maxGnpGrowth, decimal minGnpGrowth) GetExtremes()
        {
            if (_data == null || !_data.Any())
                return (0, 0, 0, 0);

            return (
                _data.Max(d => d.GdpGrowthPercent),
                _data.Min(d => d.GdpGrowthPercent),
                _data.Max(d => d.GnpGrowthPercent),
                _data.Min(d => d.GnpGrowthPercent)
            );
        }

        public List<GdpGnpData> Predict(int years, int windowSize)
        {
            var predictedData = new List<GdpGnpData>();

            if (_data == null || !_data.Any())
                return predictedData;

            var lastData = _data.Last();

            for (int i = 1; i <= years; i++)
            {
                var gdpWindow = _data.Skip(Math.Max(0, _data.Count - windowSize)).Select(d => d.Gdp).ToList();
                var gnpWindow = _data.Skip(Math.Max(0, _data.Count - windowSize)).Select(d => d.Gnp).ToList();

                var newYear = lastData.Year + i;
                var newGdp = gdpWindow.Any() ? gdpWindow.Average() : 0;
                var newGnp = gnpWindow.Any() ? gnpWindow.Average() : 0;

                predictedData.Add(new GdpGnpData
                {
                    Year = newYear,
                    Gdp = newGdp,
                    Gnp = newGnp,
                    GdpGrowthPercent = gdpWindow.Any() ? ((newGdp - lastData.Gdp) / lastData.Gdp * 100) : 0,
                    GnpGrowthPercent = gnpWindow.Any() ? ((newGnp - lastData.Gnp) / lastData.Gnp * 100) : 0
                });

                lastData = predictedData.Last();
            }

            return predictedData;
        }
    }
}