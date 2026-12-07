
using ResolveAI.Domain.Common;
using ResolveAI.Domain.Enums;

namespace ResolveAI.Domain.Entities;

public class Ticket : BaseEntity
{
    public string Title { get; private set; }
    public string Description { get; private set; }

    public TicketStatus Status { get; private set; }
    public TicketPriority Priority { get; private set; }

    public Guid CreatedById { get; private set; }
    public Guid? AssignedToId { get; private set; }

    public DateTime? ResolvedAt { get; private set; }

    public Ticket(
        string title,
        string description,
        Guid createdById)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (createdById == Guid.Empty)
            throw new ArgumentException(
                "Creator ID cannot be empty.",
                nameof(createdById));

        Title = title.Trim();
        Description = description.Trim();
        CreatedById = createdById;

        Status = TicketStatus.Open;
        Priority = TicketPriority.Medium;
    }

    public void Assign(Guid agentId)
    {
        if (agentId == Guid.Empty)
            throw new ArgumentException(
                "Agent ID cannot be empty.",
                nameof(agentId));

        if (Status is TicketStatus.Resolved or TicketStatus.Closed)
            throw new InvalidOperationException(
                "Cannot assign a resolved or closed ticket.");

        AssignedToId = agentId;

        MarkAsUpdated();
    }

    public void ChangePriority(TicketPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (Status is TicketStatus.Resolved or TicketStatus.Closed)
            throw new InvalidOperationException(
                "Cannot change priority of a resolved or closed ticket.");

        Priority = priority;

        MarkAsUpdated();
    }

    public void StartProgress()
    {
        if (Status != TicketStatus.Open)
            throw new InvalidOperationException(
                "Only open tickets can be started.");

        if (AssignedToId is null)
            throw new InvalidOperationException(
                "Ticket must be assigned before starting.");

        Status = TicketStatus.InProgress;

        MarkAsUpdated();
    }

    public void Resolve()
    {
        if (Status != TicketStatus.InProgress)
            throw new InvalidOperationException(
                "Only in-progress tickets can be resolved.");

        Status = TicketStatus.Resolved;
        ResolvedAt = DateTime.UtcNow;

        MarkAsUpdated();
    }

    public void Close()
    {
        if (Status != TicketStatus.Resolved)
            throw new InvalidOperationException(
                "Only resolved tickets can be closed.");

        Status = TicketStatus.Closed;

        MarkAsUpdated();
    }
}

