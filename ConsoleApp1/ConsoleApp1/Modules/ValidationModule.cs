using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Task2Framework.Core.Contracts;

namespace Task2Framework.Modules
{
    public interface IValidationService
    {
        bool ValidateEmail(string email);
        bool ValidatePhone(string phone);
        bool ValidatePostalCode(string postalCode);
    }
    
    public class ValidationService : IValidationService
    {
        public bool ValidateEmail(string email)
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
        
        public bool ValidatePhone(string phone)
        {
            var pattern = @"^\+?[\d\s-]{10,}$";
            return Regex.IsMatch(phone, pattern);
        }
        
        public bool ValidatePostalCode(string postalCode)
        {
            var pattern = @"^\d{5,6}$";
            return Regex.IsMatch(postalCode, pattern);
        }
    }
    
    public class ValidationModule : IModule
    {
        public string Name => "Validation";
        public IReadOnlyList<string> Dependencies => new List<string> { "Logging" };
        
        private IValidationService? _validationService;
        private ILogger? _logger;
        
        public void RegisterServices(IServiceContainer container)
        {
            Console.WriteLine("[ValidationModule] Регистрация служб...");
            container.RegisterSingleton<IValidationService>(new ValidationService());
        }
        
        public void Initialize(IServiceContainer container)
        {
            Console.WriteLine("[ValidationModule] Инициализация...");
            _validationService = container.GetService<IValidationService>();
            _logger = container.GetService<ILogger>();
            _logger?.Log("Модуль валидации инициализирован");
        }
        
        public async Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Console.WriteLine("[ValidationModule] Выполнение...");
            
            var testEmails = new[] { "user@example.com", "invalid-email", "admin@site.ru", "test@" };
            var testPhones = new[] { "+7(123)456-78-90", "1234567890", "invalid", "8-800-555-35-35" };
            var testPostalCodes = new[] { "123456", "12345", "1234", "1234567" };
            
            Console.WriteLine("\nРезультаты валидации email:");
            foreach (var email in testEmails)
            {
                var isValid = _validationService!.ValidateEmail(email);
                Console.WriteLine($"  {email,25}: {(isValid ? "Допустим" : "Недопустим")}");
            }
            
            Console.WriteLine("\nРезультаты валидации телефонов:");
            foreach (var phone in testPhones)
            {
                var isValid = _validationService!.ValidatePhone(phone);
                Console.WriteLine($"  {phone,25}: {(isValid ? "Допустим" : "Недопустим")}");
            }
            
            Console.WriteLine("\nРезультаты валидации почтовых индексов:");
            foreach (var postalCode in testPostalCodes)
            {
                var isValid = _validationService!.ValidatePostalCode(postalCode);
                Console.WriteLine($"  {postalCode,10}: {(isValid ? "Допустим" : "Недопустим")}");
            }
            
            _logger?.Log("Валидация завершена");
            await Task.CompletedTask;
        }
    }
}