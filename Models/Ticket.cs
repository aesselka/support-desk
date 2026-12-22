namespace SupportDesk.Models;

public class Ticket
{
    public int Id {get; set;}
    public string Title {get; set;}
    public TicketStatus Status { get; private set; } = TicketStatus.New;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;

    public int ClientId {get; set;}
    public Client? Client {get; set;}
    public List<Comment> Comments {get; set;} = [];
    public Ticket (string title, int clientId)
    {
        Title = title;
        ClientId = clientId;
    }

    public void ChangeStatus(TicketStatus next)
    {
        bool allowed = Status switch
        {
            TicketStatus.New => next == TicketStatus.InProgress,
            TicketStatus.InProgress => next is TicketStatus.Escalated or TicketStatus.Closed,
            TicketStatus.Escalated => next is TicketStatus.InProgress or TicketStatus.Closed,
            _ => false
        };
        if (!allowed)
        {
            throw new InvalidOperationException($"Cannot change from {Status} in {next}");
        }
        Status = next;
    }
}