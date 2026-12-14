using SkipMaster.History.Contracts;
using SkipMaster.History.Exceptions;
using SkipMaster.History.Model;
using SkipMaster.History.Service;

namespace SkipMaster.History.Adapter.In;

internal static class HistoryEndpoints
{
    public static IEndpointRouteBuilder MapHistoryEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/history");

        group.MapGet("/{sessionId:int}/days/{day:int}/subjects/{subject}", WaitForEntryAsync);
        group.MapGet("/{sessionId:int}/days/{day:int}", GetDayAsync);
        group.MapGet("/health", () => Results.Ok(new { status = "ok" }));

        return endpoints;
    }

    private static async Task<IResult> WaitForEntryAsync(
        int sessionId,
        int day,
        string subject,
        int? waitMs,
        HistoryService history,
        CancellationToken cancellationToken)
    {
        if (day < 1 ||
            !Enum.TryParse(subject, ignoreCase: true, out Subject parsedSubject) ||
            !Enum.IsDefined(parsedSubject))
        {
            return Results.BadRequest(new { error = "Некорректный день или предмет." });
        }

        int timeoutMilliseconds = Math.Clamp(waitMs ?? 0, min: 0, max: 60_000);

        try
        {
            HistoryEntry entry = await history.WaitForEntryAsync(
                sessionId,
                day,
                parsedSubject,
                TimeSpan.FromMilliseconds(timeoutMilliseconds),
                cancellationToken);

            return Results.Ok(new HistoryEntryResponse(
                entry.SessionId,
                entry.Day,
                entry.Subject,
                entry.Asked));
        }
        catch (HistoryEntryNotFoundException)
        {
            return Results.NotFound();
        }
    }

    private static async Task<IResult> GetDayAsync(
        int sessionId,
        int day,
        HistoryService history,
        CancellationToken cancellationToken)
    {
        if (day < 1)
        {
            return Results.BadRequest(new { error = "Некорректный день." });
        }

        IReadOnlyList<HistoryEntry> entries = await history.GetDayAsync(
            sessionId,
            day,
            cancellationToken);

        return Results.Ok(entries
            .Select(entry => new HistoryEntryResponse(
                entry.SessionId,
                entry.Day,
                entry.Subject,
                entry.Asked))
            .ToArray());
    }
}
