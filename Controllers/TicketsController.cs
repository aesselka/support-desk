using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Data;
using SupportDEsk.Dtocs;
using SupportDesk.Model;
namespace SupportDesk.Controllers;
[ApiController]
[Route("api/tickets")]
public class TicketsController(AppDbContext db) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<TicketResponse>> GetById(int id)
    {
        var ticket = await db.Tickets
            .AsNoTracking()
            .Include(t => t.Client)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket is null) return NotFound();
        return ToResponse(ticket);
    }

    [HttpGet]
    public async Task<List<TicketResponse>> GetAll(TicketStatus? status)
    {
        var query = db.Tickets
            .AsNoTracking()
            .Include(t => t.Client)
            .Include(t => t.Comments)
            .AsQueryable();

        if (status is not null)
            query = query.Where(t => t.Status == status);

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        return tickets.Select(ToResponse).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> Create(CreateTicketRequest request)
    {
        var client = await db.Clients.FindAsync(request.ClientId);
        if (client is null) return NotFound("Клиент не найден");

        var ticket = new Ticket(request.Title, client.Id);
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ToResponse(ticket));
    }

    [HttpPost("{id}/comments")]
    public async Task<ActionResult<CommentResponse>> AddComment(int id, AddCommentRequest request)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        var comment = new Comment(request.Text, id);
        db.Comments.Add(comment);
        await db.SaveChangesAsync();
        return new CommentResponse(comment.Id, comment.Text, comment.CreatedAt);
    }
    
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> ChangeStatus(int id, ChangeStatusRequest request)
    {
        var ticket = await db.Tickets.FindAsync(id);
        if (ticket is null) return NotFound();

        try
        {
            ticket.ChangeStatus(request.Status);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }

        await db.SaveChangesAsync();
        return NoContent();
    }
    private static TicketResponse ToResponse(Ticket t) => new(
        t.Id, t.Title, t.Status, t.CreatedAt, t.ClientId, t.Client?.Name ?? "",
        t.Comments.Select(c => new CommentResponse(c.Id, c.Text, c.CreatedAt)).ToList());
}