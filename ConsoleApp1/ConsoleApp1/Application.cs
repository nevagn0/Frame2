using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;
using Task2Framework.Core.Services;

namespace Task2Framework
{
    public class Application
    {
        private readonly ModuleLoader _moduleLoader;
        private readonly List<string> _moduleNames;
        
        public Application(List<string> moduleNames)
        {
            _moduleLoader = new ModuleLoader();
            _moduleNames = moduleNames;
            
            // Загружаем модули из текущей сборки
            _moduleLoader.LoadModulesFromAssembly(GetType().Assembly);
        }
        
        public async Task RunAsync(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("=== Application Starting ===");
            Console.WriteLine($"Modules to load: {string.Join(", ", _moduleNames)}");
            
            try
            {
                // 1. Получаем модули в правильном порядке
                var modules = _moduleLoader.GetModulesInOrder(_moduleNames);
                Console.WriteLine($"Modules order: {string.Join(" -> ", modules.Select(m => m.Name))}");
                
                // 2. Создаем контейнер
                var container = new ServiceContainer();
                
                // 3. Регистрируем службы всех модулей
                Console.WriteLine("\n--- Registering Services ---");
                foreach (var module in modules)
                {
                    module.RegisterServices(container);
                }
                
                // 4. Инициализируем модули
                Console.WriteLine("\n--- Initializing Modules ---");
                foreach (var module in modules)
                {
                    module.Initialize(container);
                }
                
                // 5. Выполняем действия модулей
                Console.WriteLine("\n--- Executing Modules ---");
                foreach (var module in modules)
                {
                    await module.ExecuteAsync(cancellationToken);
                }
                
                Console.WriteLine("\n=== Application Completed Successfully ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n!!! Application Failed !!!");
                Console.WriteLine($"Error: {ex.Message}");
                throw;
            }
        }
    }
}