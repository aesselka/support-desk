namespace SupportDesk.Models;

public class Comment
{
    public int Id {get;  set;}
    public string Text {get; set;}
    public DateTime CreatedAt {get; private set;} = DateTime.UtcNow;
    public int TicketId {get; set;}

    public Comment(string text, int ticketId)
    {
        Text = text;
        TicketId = ticketId;
    }

}