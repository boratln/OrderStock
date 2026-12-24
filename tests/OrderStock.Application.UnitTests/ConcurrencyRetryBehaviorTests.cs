using MediatR;
using NSubstitute;
using OrderStock.Application.Common.Behaviors;
using OrderStock.Application.Common.Exceptions;
using OrderStock.Application.Common.Interfaces;
using Shouldly;

namespace OrderStock.Application.UnitTests.Common;

public class ConcurrencyRetryBehaviorTests
{
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    private sealed record RetryableRequest : IRequest<string>, IRetryOnConcurrency;
    private sealed record PlainRequest : IRequest<string>;

    [Fact]
    public async Task Handle_WhenRequestIsNotMarked_ShouldNotRetry()
    {
        var behavior = new ConcurrencyRetryBehavior<PlainRequest, string>(_unitOfWork);
        var calls = 0;
        RequestHandlerDelegate<string> next = () =>
        {
            calls++;
            throw new ConcurrencyConflictException("çakışma");
        };

        await Should.ThrowAsync<ConcurrencyConflictException>(
            () => behavior.Handle(new PlainRequest(), next, CancellationToken.None));

        calls.ShouldBe(1);
        _unitOfWork.DidNotReceive().ClearTrackedEntities();
    }

    [Fact]
    public async Task Handle_WhenConflictResolvesOnRetry_ShouldReturnResult()
    {
        var behavior = new ConcurrencyRetryBehavior<RetryableRequest, string>(_unitOfWork);
        var calls = 0;
        RequestHandlerDelegate<string> next = () =>
        {
            calls++;
            if (calls < 3)
                throw new ConcurrencyConflictException("çakışma");
            return Task.FromResult("ok");
        };

        var result = await behavior.Handle(new RetryableRequest(), next, CancellationToken.None);

        result.ShouldBe("ok");
        calls.ShouldBe(3);
        _unitOfWork.Received(2).ClearTrackedEntities();
    }

    [Fact]
    public async Task Handle_WhenConflictNeverResolves_ShouldThrowAfterMaxAttempts()
    {
        var behavior = new ConcurrencyRetryBehavior<RetryableRequest, string>(_unitOfWork);
        var calls = 0;
        RequestHandlerDelegate<string> next = () =>
        {
            calls++;
            throw new ConcurrencyConflictException("çakışma");
        };

        await Should.ThrowAsync<ConcurrencyConflictException>(
            () => behavior.Handle(new RetryableRequest(), next, CancellationToken.None));

        calls.ShouldBe(3);
        _unitOfWork.Received(2).ClearTrackedEntities();
    }
}