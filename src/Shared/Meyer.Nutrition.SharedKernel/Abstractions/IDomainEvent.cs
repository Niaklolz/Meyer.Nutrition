namespace Meyer.Nutrition.SharedKernel.Abstractions;

public interface IDomainEvent
{
    Guid Id { get; }
    DateTime OccurredOn { get; }
}
