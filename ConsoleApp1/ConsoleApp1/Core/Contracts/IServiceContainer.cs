using System;

namespace Task2Framework.Core.Contracts
{
    public interface IServiceContainer
    {
        void RegisterSingleton<TService>(TService instance) where TService : class;
        void RegisterSingleton<TService>(Func<IServiceContainer, TService> factory) where TService : class;
        void RegisterTransient<TService, TImplementation>() 
            where TService : class 
            where TImplementation : class, TService;
        void RegisterTransient<TService>(Func<IServiceContainer, TService> factory) where TService : class;
        TService GetService<TService>() where TService : class;
        bool HasService<TService>() where TService : class;
        IServiceContainer CreateScope();
    }
}