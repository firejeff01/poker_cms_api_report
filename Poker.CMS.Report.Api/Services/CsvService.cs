using System.Reflection;
using Microsoft.Extensions.Localization;
using System.IO.Compression;
using System.Text;
using Poker.CMS.Report.Api.Services.Interface;
using System.Diagnostics; // Add for PerformanceCounter (Windows)

namespace Poker.CMS.Report.Api.Services
{
    public class CsvService<TModel> : ICsvService<TModel>
    {
        private readonly IStringLocalizer _localizer;
        private readonly string _csvRoot;

        public CsvService(IStringLocalizer localizer)
        {
            _localizer = localizer;
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            _csvRoot = Path.Combine(baseDirectory, "Storage", "Csv");
        }

        public async Task<byte[]> GetCsvZipFileAsync(IEnumerable<TModel> data, string filePrefix, Func<IStringLocalizer, TModel, object[]> mapRow, string[] headers)
        {
            if (!data.Any())
                throw new Exception("No data to export.");

            var chunks = data.Chunk(1000).ToList();
            var timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");

            int maxParallelism = await GetDynamicParallelismAsync();
            using var throttler = new SemaphoreSlim(maxParallelism);

            var tasks = chunks.Select((chunk, index) => Task.Run(async () =>
            {
                await throttler.WaitAsync();
                try
                {
                    var csvBytes = GenerateCsv(chunk, headers, mapRow);
                    var fileName = $"{filePrefix}-{timestamp}_{index + 1}.csv";
                    return (fileName, csvBytes);
                }
                finally
                {
                    throttler.Release();
                }
            })).ToList();

            var results = await Task.WhenAll(tasks);

            using var ms = new MemoryStream();
            using (var archive = new ZipArchive(ms, ZipArchiveMode.Create, true))
            {
                foreach (var (fileName, content) in results)
                {
                    var entry = archive.CreateEntry(fileName);
                    using var entryStream = entry.Open();
                    entryStream.Write(content, 0, content.Length);
                }
            }

            return ms.ToArray();
        }

        private byte[] GenerateCsv(IEnumerable<TModel> data, string[] headers, Func<IStringLocalizer, TModel, object[]> mapRow)
        {
            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers.Select(CsvEscape)));

            foreach (var item in data)
            {
                var values = mapRow(_localizer, item);
                var escaped = values.Select(v => CsvEscape(v?.ToString() ?? ""));
                sb.AppendLine(string.Join(",", escaped));
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private string CsvEscape(string input)
        {
            if (input == null) return "";
            return input.Contains(",") || input.Contains("\"")
                ? $"\"{input.Replace("\"", "\"\"")}\""
                : input;
        }

        private async Task<int> GetDynamicParallelismAsync()
        {
            int coreCount = Environment.ProcessorCount;

            double cpuScore = 0.0;
            double memoryScore = 0.0;

#if WINDOWS
            try
            {
                using var cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                using var memAvailable = new PerformanceCounter("Memory", "Available MBytes");

                _ = cpuCounter.NextValue();
                await Task.Delay(500);
                float cpuUsage = cpuCounter.NextValue();
                float availableMemMb = memAvailable.NextValue();

                float totalMemMb = GetTotalPhysicalMemoryMb();
                float memUsagePercent = 100f - (availableMemMb / totalMemMb * 100f);

                cpuScore = cpuUsage / 100.0;
                memoryScore = memUsagePercent / 100.0;
            }
            catch
            {
                cpuScore = 0.5;
                memoryScore = 0.5;
            }
#else
            try
            {
                var loadAvgLine = await File.ReadAllTextAsync("/proc/loadavg");
                var loadAvg = double.Parse(loadAvgLine.Split(' ')[0]);
                cpuScore = Math.Min(1.0, loadAvg / coreCount);

                var memInfo = await File.ReadAllLinesAsync("/proc/meminfo");
                var memTotalLine = memInfo.FirstOrDefault(line => line.StartsWith("MemTotal"));
                var memAvailableLine = memInfo.FirstOrDefault(line => line.StartsWith("MemAvailable"));

                if (memTotalLine != null && memAvailableLine != null)
                {
                    var totalKb = double.Parse(new string(memTotalLine.Where(char.IsDigit).ToArray()));
                    var availableKb = double.Parse(new string(memAvailableLine.Where(char.IsDigit).ToArray()));

                    memoryScore = Math.Min(1.0, 1.0 - (availableKb / totalKb));
                }
            }
            catch
            {
                cpuScore = 0.5;
                memoryScore = 0.5;
            }
#endif

            double loadScore = (cpuScore + memoryScore) / 2.0;

            if (loadScore < 0.3)
                return Math.Max(2, coreCount);
            else if (loadScore < 0.6)
                return Math.Max(2, coreCount / 2);
            else
                return 1;
        }

#if WINDOWS
        private float GetTotalPhysicalMemoryMb()
        {
            var ci = new Microsoft.VisualBasic.Devices.ComputerInfo();
            return ci.TotalPhysicalMemory / (1024f * 1024f);
        }
#endif
    }
}
