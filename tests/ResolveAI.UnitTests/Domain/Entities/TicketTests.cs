
using ResolveAI.Domain.Entities;
using ResolveAI.Domain.Enums;
using Xunit;

namespace ResolveAI.UnitTests.Domain.Entities;

public class TicketTests
{
    [Fact]
    public void Constructor_ShouldCreateOpenTicket()
    {
        // Arrange
        var employeeId = Guid.NewGuid();

        // Act
        var ticket = new Ticket(
            "VPN issue",
            "Cannot connect to VPN",
            employeeId
        );

        // Assert
        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal("VPN issue", ticket.Title);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(employeeId, ticket.CreatedById);
        Assert.Null(ticket.AssignedToId);
    }

    [Fact]
    public void Constructor_ShouldThrow_WhenTitleIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Ticket("", "Description", Guid.NewGuid())
        );
    }

    [Fact]
    public void Assign_ShouldSetAssignedToId()
    {
        var ticket = CreateTicket();
        var agentId = Guid.NewGuid();

        ticket.Assign(agentId);

        Assert.Equal(agentId, ticket.AssignedToId);
        Assert.NotNull(ticket.UpdatedAt);
    }

    [Fact]
    public void StartProgress_ShouldThrow_WhenTicketIsUnassigned()
    {
        var ticket = CreateTicket();

        Assert.Throws<InvalidOperationException>(() =>
            ticket.StartProgress()
        );
    }

    [Fact]
    public void StartProgress_ShouldChangeStatus_WhenAssigned()
    {
        var ticket = CreateTicket();
        ticket.Assign(Guid.NewGuid());

        ticket.StartProgress();

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Resolve_ShouldThrow_WhenTicketIsOpen()
    {
        var ticket = CreateTicket();

        Assert.Throws<InvalidOperationException>(() =>
            ticket.Resolve()
        );
    }

    [Fact]
    public void Resolve_ShouldChangeStatusAndSetResolvedAt()
    {
        var ticket = CreateTicket();
        ticket.Assign(Guid.NewGuid());
        ticket.StartProgress();

        ticket.Resolve();

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.NotNull(ticket.ResolvedAt);
    }

    [Fact]
    public void Close_ShouldChangeStatus_WhenTicketIsResolved()
    {
        var ticket = CreateTicket();
        ticket.Assign(Guid.NewGuid());
        ticket.StartProgress();
        ticket.Resolve();

        ticket.Close();

        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    private static Ticket CreateTicket()
    {
        return new Ticket(
            "VPN issue",
            "Cannot connect to VPN",
            Guid.NewGuid()
        );
    }
}
