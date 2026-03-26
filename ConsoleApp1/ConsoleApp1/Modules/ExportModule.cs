using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;

namespace Task2Framework.Modules
{
    public interface IExportService
    {
        Task ExportToFileAsync(string content, string filePath);
        Task ExportToCsvAsync<T>(IEnumerable<T> data, string filePath);
    }
    
    public class ExportService : IExportService
    {
        public async Task ExportToFileAsync(string content, string filePath)
        {
            await File.WriteAllTextAsync(filePath, content);
        }
        
        public async Task ExportToCsvAsync<T>(IEnumerable<T> data, string filePath)
        {
            var lines = new List<string>();
            var properties = typeof(T).GetProperties();
            lines.Add(string.Join(",", properties.Select(p => p.Name)));
            
            foreach (var item in data)
            {
                var values = properties.Select(p => p.GetValue(item)?.ToString() ?? "");
                lines.Add(string.Join(",", values));
            }
            
            await File.WriteAllLinesAsync(filePath, lines);
        }
    }
    
    public class ExportModule : IModule
    {
        public string Name => "Export";
        public IReadOnlyList<string> Dependencies => new List<string> { "Reporting", "Logging" };
        
        private IExportService? _exportService;
        private IReportService? _reportService;
        private ILogger? _logger;
        
        public void RegisterServices(IServiceContainer container)
        {
            Console.WriteLine("[ExportModule] Регистрация служб...");
            container.RegisterSingleton<IExportService>(new ExportService());
        }
        
        public void Initialize(IServiceContainer container)
        {
            Console.WriteLine("[ExportModule] Инициализация...");
            _exportService = container.GetService<IExportService>();
            _reportService = container.GetService<IReportService>();
            _logger = container.GetService<ILogger>();
            
            _logger?.Log("Модуль экспорта инициализирован");
        }
        
        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("[ExportModule] Выполнение...");
            
            var report = _reportService!.GenerateReport("Данные для экспорта");
            var exportPath = Path.Combine(Path.GetTempPath(), $"export_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
            
            await _exportService!.ExportToFileAsync(report, exportPath);
            Console.WriteLine($"Экспорт сохранен в: {exportPath}");
            
            _logger?.Log($"Экспорт завершен: {exportPath}");
        }
    }
}