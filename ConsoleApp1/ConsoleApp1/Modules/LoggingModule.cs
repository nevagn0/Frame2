using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;

namespace Task2Framework.Modules
{
    public interface ILogger
    {
        void Log(string message);
        void LogError(string error);
    }
    
    public class ConsoleLogger : ILogger
    {
        private readonly string _logFile;
        
        public ConsoleLogger()
        {
            _logFile = Path.Combine(Path.GetTempPath(), $"app_log_{DateTime.Now:yyyyMMdd}.txt");
        }
        
        public void Log(string message)
        {
            var logMessage = $"[{DateTime.Now:HH:mm:ss}] INFO: {message}";
            Console.WriteLine(logMessage);
            File.AppendAllText(_logFile, logMessage + Environment.NewLine);
        }
        
        public void LogError(string error)
        {
            var logMessage = $"[{DateTime.Now:HH:mm:ss}] ERROR: {error}";
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(logMessage);
            Console.ResetColor();
            File.AppendAllText(_logFile, logMessage + Environment.NewLine);
        }
    }
    
    public class LoggingModule : IModule
    {
        public string Name => "Logging";
        public IReadOnlyList<string> Dependencies => new List<string>();
        
        private ILogger? _logger;
        
        public void RegisterServices(IServiceContainer container)
        {
            Console.WriteLine("[LoggingModule] Регистрация служб...");
            container.RegisterSingleton<ILogger>(new ConsoleLogger());
        }
        
        public void Initialize(IServiceContainer container)
        {
            Console.WriteLine("[LoggingModule] Инициализация...");
            _logger = container.GetService<ILogger>();
            _logger.Log("Модуль логирования инициализирован");
        }
        
        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("[LoggingModule] Выполнение...");
            _logger?.Log("Начало выполнения модуля логирования");
            await Task.Delay(1, cancellationToken);
            _logger?.Log("Завершение выполнения модуля логирования");
        }
    }
}