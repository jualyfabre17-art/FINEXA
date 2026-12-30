using System;
using System.Collections.Generic;
using System.Text;

namespace Finexa.Application.Interfaces
{
    public interface IPipelineBehavior <TRequest, TResponse>
    {
        Task<TResponse> HandleAsync(TRequest request, CancellationToken ct, Func<Task<TResponse>> next);
    }
}
