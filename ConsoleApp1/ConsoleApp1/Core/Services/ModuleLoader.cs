using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Task2Framework.Core.Contracts;
using Task2Framework.Core.Exceptions;

namespace Task2Framework.Core.Services
{
    public class ModuleLoader
    {
        private readonly Dictionary<string, Type> _moduleTypes = new();
        
        public void LoadModulesFromDirectory(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Директория не найдена: {directoryPath}");
            
            var dllFiles = Directory.GetFiles(directoryPath, "*.dll");
            
            foreach (var dllPath in dllFiles)
            {
                try
                {
                    var assembly = Assembly.LoadFrom(dllPath);
                    LoadModulesFromAssembly(assembly);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Предупреждение: Не удалось загрузить сборку {dllPath}: {ex.Message}");
                }
            }
        }
        
        public void LoadModulesFromAssembly(Assembly assembly)
        {
            var moduleTypes = assembly.GetTypes()
                .Where(t => typeof(IModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);
            
            foreach (var type in moduleTypes)
            {
                try
                {
                    var module = (IModule)Activator.CreateInstance(type)!;
                    _moduleTypes[module.Name] = type;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Предупреждение: Не удалось создать экземпляр модуля {type.Name}: {ex.Message}");
                }
            }
        }
        
        public List<IModule> GetModulesInOrder(IEnumerable<string> moduleNames)
        {
            var moduleInstances = new Dictionary<string, IModule>();
            
            foreach (var name in moduleNames)
            {
                if (!_moduleTypes.TryGetValue(name, out var type))
                    throw new ModuleNotFoundException($"Модуль '{name}' не найден в загруженных сборках");
                
                var module = (IModule)Activator.CreateInstance(type)!;
                moduleInstances[name] = module;
            }
            
            foreach (var module in moduleInstances.Values)
            {
                foreach (var dep in module.Dependencies)
                {
                    if (!moduleInstances.ContainsKey(dep))
                        throw new ModuleNotFoundException(
                            $"Модуль '{module.Name}' зависит от '{dep}', но модуль '{dep}' отсутствует в списке");
                }
            }
            
            // топологическая сорт
            var sorted = TopologicalSort(moduleInstances);
            
            return sorted.Select(name => moduleInstances[name]).ToList();
        }
        
        private List<string> TopologicalSort(Dictionary<string, IModule> modules)
        {
            var sorted = new List<string>();
            var visited = new HashSet<string>();
            var visiting = new HashSet<string>();
            
            foreach (var moduleName in modules.Keys)
            {
                if (!visited.Contains(moduleName))
                {
                    Visit(moduleName, modules, visited, visiting, sorted);
                }
            }
            
            return sorted;
        }
        
        private void Visit(string node, Dictionary<string, IModule> modules, 
            HashSet<string> visited, HashSet<string> visiting, List<string> sorted)
        {
            if (visiting.Contains(node))
                throw new CircularDependencyException(
                    $"Обнаружена циклическая зависимость с участием модуля '{node}'");
            
            if (visited.Contains(node))
                return;
            
            visiting.Add(node);
            
            if (modules.TryGetValue(node, out var module))
            {
                foreach (var dep in module.Dependencies)
                {
                    if (modules.ContainsKey(dep))
                    {
                        Visit(dep, modules, visited, visiting, sorted);
                    }
                }
            }
            
            visiting.Remove(node);
            visited.Add(node);
            sorted.Add(node);
        }
    }
}