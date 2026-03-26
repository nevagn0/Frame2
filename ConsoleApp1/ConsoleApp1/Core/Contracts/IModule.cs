using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Task2Framework.Core.Contracts
{
    public interface IModule
    {
        string Name { get; }
        IReadOnlyList<string> Dependencies { get; }
        void RegisterServices(IServiceContainer container);
        void Initialize(IServiceContainer container);
        Task ExecuteAsync(CancellationToken cancellationToken = default);
    }
}