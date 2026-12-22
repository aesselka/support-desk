using System.ComponentModel.DataAnnotations;
using SupportDesk.Models;

namespace SupportDesk.Dtos;

public record CreateTicketRequest([Required, StringLength(200)] string Title, int ClientId);
public record ChangeStatusRequest(TicketStatus Next);
public record AddCommentRequest([Required, StringLength(1000)] string Text);
public record CommentResponse(int id, string Text, DateTime createdAt);

public record TicketResponse(int id, string Title, ticket Status, DateTine createdAt, int clientId, string ClientName, List<CommentResponse> Comments);
