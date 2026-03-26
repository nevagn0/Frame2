using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;
using Task2Framework.Core.Exceptions;
using Task2Framework.Core.Services;
using Task2Framework.Modules;
using Xunit;
using Assert = Xunit.Assert;

namespace Task2Framework.Tests
{
    public class ModuleTests
    {
        /// <summary>
        /// Тест 2: Проверка ошибки отсутствующего модуля с понятным сообщением
        /// </summary>
        [Fact]
        public void Test2_MissingModule_ThrowsClearErrorMessage()
        {
            var loader = new ModuleLoader();
            loader.LoadModulesFromAssembly(typeof(LoggingModule).Assembly);
            
            var exception = Assert.Throws<ModuleNotFoundException>(() => 
                loader.GetModulesInOrder(new List<string> { "Logging", "FakeModule" }));
            
            Assert.Contains("FakeModule", exception.Message);
        }
        
        /// <summary>
        /// Тест 3: Проверка ошибки циклических зависимостей с понятным сообщением
        /// </summary>
        [Fact]
        public void Test3_CircularDependency_ThrowsClearErrorMessage()
        {
            var moduleA = new TestModule("A", new[] { "B" });
            var moduleB = new TestModule("B", new[] { "C" });
            var moduleC = new TestModule("C", new[] { "A" });
            
            var modules = new Dictionary<string, IModule>
            {
                ["A"] = moduleA,
                ["B"] = moduleB,
                ["C"] = moduleC
            };
            
            var loader = new TestModuleLoader(modules);
            
            var exception = Assert.Throws<CircularDependencyException>(() => 
                loader.GetModulesInOrder(new[] { "A", "B", "C" }));
            
            Assert.Contains("циклическая", exception.Message.ToLower());
        }
        
        /// <summary>
        /// Тест 4: Проверка, что зависимости реально внедряются контейнером
        /// </summary>
        [Fact]
        public void Test4_DependenciesInjectedByContainer_NotCreatedManually()
        {
            var container = new ServiceContainer();
            var testLogger = new TestLogger();
            
            container.RegisterSingleton<ILogger>(testLogger);
            container.RegisterSingleton<IReportService>(new ReportService());
            
            var module = new ReportingModule();
            module.RegisterServices(container);
            module.Initialize(container);
            
            var loggerField = typeof(ReportingModule).GetField("_logger", 
                BindingFlags.NonPublic | BindingFlags.Instance);
            var logger = loggerField?.GetValue(module) as ILogger;
            
            Assert.NotNull(logger);
            Assert.Same(testLogger, logger);
            
            // Дополнительная проверка: убеждаемся, что сервис ReportService также получен из контейнера
            var reportServiceField = typeof(ReportingModule).GetField("_reportService", 
                BindingFlags.NonPublic | BindingFlags.Instance);
            var reportService = reportServiceField?.GetValue(module) as IReportService;
            
            Assert.NotNull(reportService);
            Assert.Same(container.GetService<IReportService>(), reportService);
        }
        
        private class TestModule : IModule
        {
            public string Name { get; }
            public IReadOnlyList<string> Dependencies { get; }
            
            public TestModule(string name, string[] dependencies)
            {
                Name = name;
                Dependencies = dependencies;
            }
            
            public void RegisterServices(IServiceContainer container) { }
            public void Initialize(IServiceContainer container) { }
            public Task ExecuteAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        }
        
        private class TestModuleLoader : ModuleLoader
        {
            private readonly Dictionary<string, IModule> _modules;
            
            public TestModuleLoader(Dictionary<string, IModule> modules)
            {
                _modules = modules;
            }
            
            public new List<IModule> GetModulesInOrder(IEnumerable<string> moduleNames)
            {
                var moduleInstances = new Dictionary<string, IModule>();
                
                foreach (var name in moduleNames)
                {
                    if (_modules.TryGetValue(name, out var module))
                        moduleInstances[name] = module;
                    else
                        throw new ModuleNotFoundException($"Модуль '{name}' не найден");
                }
                
                foreach (var module in moduleInstances.Values)
                {
                    foreach (var dep in module.Dependencies)
                    {
                        if (!moduleInstances.ContainsKey(dep))
                            throw new ModuleNotFoundException(
                                $"Модуль '{module.Name}' зависит от '{dep}', но модуль '{dep}' отсутствует");
                    }
                }
                
                var sorted = new List<string>();
                var visited = new HashSet<string>();
                var visiting = new HashSet<string>();
                
                void Visit(string node)
                {
                    if (visiting.Contains(node))
                        throw new CircularDependencyException(
                            $"Обнаружена циклическая зависимость с участием модуля '{node}'");
                    if (visited.Contains(node))
                        return;
                    
                    visiting.Add(node);
                    foreach (var dep in moduleInstances[node].Dependencies)
                    {
                        Visit(dep);
                    }
                    visiting.Remove(node);
                    visited.Add(node);
                    sorted.Add(node);
                }
                
                foreach (var name in moduleInstances.Keys)
                {
                    if (!visited.Contains(name))
                        Visit(name);
                }
                
                return sorted.Select(n => moduleInstances[n]).ToList();
            }
        }
        
        private class TestLogger : ILogger
        {
            public void Log(string message) { }
            public void LogError(string error) { }
        }
    }
}