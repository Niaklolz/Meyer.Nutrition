using FluentAssertions;
using Meyer.Nutrition.SharedKernel.Abstractions;

namespace Meyer.Nutrition.SharedKernel.Tests.Abstractions;

public sealed class AggregateRootTests
{
    private sealed class TestAggregate : AggregateRoot
    {
        public void Raise(IDomainEvent evt) => RaiseDomainEvent(evt);
    }

    private sealed record TestEvent(Guid Id, DateTime OccurredOn) : IDomainEvent;

    [Fact]
    public void RaiseDomainEvent_ShouldAddEventToList()
    {
        var aggregate = new TestAggregate();
        var evt = new TestEvent(Guid.NewGuid(), DateTime.UtcNow);

        aggregate.Raise(evt);

        aggregate.DomainEvents.Should().ContainSingle()
            .Which.Should().Be(evt);
    }

    [Fact]
    public void RaiseDomainEvent_MultipleTimes_ShouldPreserveOrder()
    {
        var aggregate = new TestAggregate();
        var evt1 = new TestEvent(Guid.NewGuid(), DateTime.UtcNow);
        var evt2 = new TestEvent(Guid.NewGuid(), DateTime.UtcNow);

        aggregate.Raise(evt1);
        aggregate.Raise(evt2);

        aggregate.DomainEvents.Should().HaveCount(2)
            .And.ContainInOrder(evt1, evt2);
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var aggregate = new TestAggregate();
        aggregate.Raise(new TestEvent(Guid.NewGuid(), DateTime.UtcNow));

        aggregate.ClearDomainEvents();

        aggregate.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void DomainEvents_ShouldReturnReadOnlyList()
    {
        var aggregate = new TestAggregate();

        aggregate.DomainEvents.Should().BeAssignableTo<IReadOnlyList<IDomainEvent>>();
    }
}
