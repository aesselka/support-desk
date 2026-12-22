using System.ComponentModel.DataAnnotations;
using SupportDesk.Models;

namespace SupportDesk.Dtos;

public record CreateTicketRequest([Required, StringLength(200)] string Title, int ClientId);

public record ChangeStatusRequest(TicketStatus Status);

public record AddCommentRequest([Required, StringLength(1000)] string Text);

public record CommentResponse(int Id, string Text, DateTime CreatedAt);

public record TicketResponse(
    int Id, string Title, TicketStatus Status, DateTime CreatedAt,
    int ClientId, string ClientName, List<CommentResponse> Comments);