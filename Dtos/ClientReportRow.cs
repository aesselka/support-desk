namespace SupportDesk.Dtos;

public class ClientReportRow
{
    public int ClientId { get; set; }
    public string ClientName { get; set; } = "";
    public int Total { get; set; }
    public int Open { get; set; }
}