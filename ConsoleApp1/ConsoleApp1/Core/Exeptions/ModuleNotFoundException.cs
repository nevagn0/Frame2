using System;

namespace Task2Framework.Core.Exceptions
{
    public class ModuleNotFoundException : Exception
    {
        public ModuleNotFoundException(string message) : base(message) { }
        
        public ModuleNotFoundException(string message, Exception innerException) 
            : base(message, innerException) { }
    }
}