using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupportDesk.Data;
using SupportDesk.Dtos;

namespace SupportDesk.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    [HttpGet("clients")]
    public async Task<List<ClientReportRow>> GetClients(int minTotal = 0)
    {
        return await db.Database.SqlQuery<ClientReportRow>($"""
            SELECT c."Id" AS "ClientId",
                   c."Name" AS "ClientName",
                   COUNT(t."Id")::int AS "Total",
                   (COUNT(t."Id") FILTER (WHERE t."Status" <> 'Closed'))::int AS "Open"
            FROM "Clients" c
            LEFT JOIN "Tickets" t ON t."ClientId" = c."Id"
            GROUP BY c."Id", c."Name"
            HAVING COUNT(t."Id") >= {minTotal}
            ORDER BY COUNT(t."Id") DESC
            """).ToListAsync();
    }
}