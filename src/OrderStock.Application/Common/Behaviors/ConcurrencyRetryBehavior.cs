using MediatR;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Behaviors
{
    public class ConcurrencyRetryBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
      where TRequest : notnull
    {
        private const int MaxAttempts = 3;
        private readonly IUnitOfWork _unitOfWork;

        public ConcurrencyRetryBehavior(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (request is not IRetryOnConcurrency)
                return await next();

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    return await next();
                }
                catch (ConcurrencyConflictException) when (attempt < MaxAttempts)
                {
                    _unitOfWork.ClearTrackedEntities();
                }
            }
        }
    }
}
