namespace SupportDesk.Models;
public class Client
{
    public int Id {get; set;}
    public string Name {get; set;}
    public string? Phone {get; set;}
    public List<Ticket> Tickets {get; set; } =[];

    public Client (string name, string? phone)
    {
        Name = name;
        Phone = phone;
    }
}