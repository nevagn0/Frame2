using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Task2Framework.Core.Contracts;

namespace Task2Framework.Core.Services
{
    public class ServiceContainer : IServiceContainer
    {
        private readonly ConcurrentDictionary<Type, object> _singletons = new();
        private readonly ConcurrentDictionary<Type, Func<IServiceContainer, object>> _transientFactories = new();
        private readonly ServiceContainer? _parent;
        
        public ServiceContainer(ServiceContainer? parent = null)
        {
            _parent = parent;
        }
        
        public void RegisterSingleton<TService>(TService instance) where TService : class
        {
            _singletons[typeof(TService)] = instance;
        }
        
        public void RegisterSingleton<TService>(Func<IServiceContainer, TService> factory) where TService : class
        {
            var instance = factory(this);
            _singletons[typeof(TService)] = instance;
        }
        
        public void RegisterTransient<TService, TImplementation>() 
            where TService : class 
            where TImplementation : class, TService
        {
            _transientFactories[typeof(TService)] = container => Activator.CreateInstance<TImplementation>()!;
        }
        
        public void RegisterTransient<TService>(Func<IServiceContainer, TService> factory) where TService : class
        {
            _transientFactories[typeof(TService)] = container => factory(container)!;
        }
        
        public TService GetService<TService>() where TService : class
        {
            var type = typeof(TService);
            
            if (_singletons.TryGetValue(type, out var singleton))
                return (TService)singleton;
            
            if (_transientFactories.TryGetValue(type, out var factory))
                return (TService)factory(this);
            
            if (_parent != null)
                return _parent.GetService<TService>();
            
            throw new InvalidOperationException($"Service {type.Name} not registered");
        }
        
        public bool HasService<TService>() where TService : class
        {
            var type = typeof(TService);
            return _singletons.ContainsKey(type) || 
                   _transientFactories.ContainsKey(type) ||
                   (_parent?.HasService<TService>() ?? false);
        }
        
        public IServiceContainer CreateScope()
        {
            return new ServiceContainer(this);
        }
    }
}