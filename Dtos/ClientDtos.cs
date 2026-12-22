using System.ComponentModel.DataAnnotations;

namespace SupportDesk.Dtos;

public record SaveClientRequest([Required, StringLength(100)] string Name, string? Phone);

public record ClientResponse(int Id, string Name, string? Phone);