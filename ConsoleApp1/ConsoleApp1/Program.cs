using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework;

class Program
{
    static async Task Main(string[] args)
    {
        // Конфигурации
        
         var modules = new List<string> { "Logging", "Validation", "Reporting", "Export" }; 

        // var modules = new List<string> { "Reporting" }; // не
        
        // var modules = new List<string> { "Logging", "FakeModule", "Reporting" }; // не
        
        // var modules = new List<string>(); ошибка, успех
        var app = new Application(modules);
        
        try
        {
            await app.RunAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Критическая ошибка: {ex.Message}");
            Environment.Exit(1);
        }
    }
}