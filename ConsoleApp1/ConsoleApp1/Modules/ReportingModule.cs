using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;

namespace Task2Framework.Modules
{
    public interface IReportService
    {
        string GenerateReport(string data);
    }
    
    public class ReportService : IReportService
    {
        public string GenerateReport(string data)
        {
            return $@"
================== ОТЧЕТ ==================
Данные: {data}
Время генерации: {DateTime.Now:dd.MM.yyyy HH:mm}
===========================================";
        }
    }
    
    public class ReportingModule : IModule
    {
        public string Name => "Reporting";
        public IReadOnlyList<string> Dependencies => new List<string> { "Logging" };
        
        private IReportService? _reportService;
        private ILogger? _logger;
        
        public void RegisterServices(IServiceContainer container)
        {
            Console.WriteLine("[ReportingModule] Регистрация служб...");
            container.RegisterSingleton<IReportService>(new ReportService());
        }
        
        public void Initialize(IServiceContainer container)
        {
            Console.WriteLine("[ReportingModule] Инициализация...");
            _reportService = container.GetService<IReportService>();
            _logger = container.GetService<ILogger>();
            _logger?.Log("Модуль отчетов инициализирован");
        }
        
        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("[ReportingModule] Выполнение...");
            var report = _reportService!.GenerateReport("Тестовые данные из модуля отчетов");
            Console.WriteLine(report);
            _logger?.Log("Отчет сгенерирован");
            await Task.CompletedTask;
        }
    }
}