using SkipMaster.Professor.Contracts;
using SkipMaster.Professor.Exceptions;
using SkipMaster.Professor.Service;

namespace SkipMaster.Professor.Adapter.In;

internal static class ProfessorEndpoints
{
    public static IEndpointRouteBuilder MapProfessorEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/professor");

        group.MapPost("/sessions/{sessionId:int}/initialize", InitializeSessionAsync);
        group.MapPost("/ask", AskAsync);
        group.MapGet(
            "/health",
            (ProfessorOptions options) => Results.Ok(new
            {
                status = "ok",
                subject = options.Subject.ToString(),
            }));

        return endpoints;
    }

    private static async Task<IResult> InitializeSessionAsync(
        int sessionId,
        ProfessorService teacher,
        CancellationToken cancellationToken)
    {
        await teacher.InitializeSessionAsync(sessionId, cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> AskAsync(
        AskTeacherRequest request,
        ProfessorService teacher,
        CancellationToken cancellationToken)
    {
        try
        {
            return Results.Ok(await teacher.AskAsync(request, cancellationToken));
        }
        catch (SessionNotFoundException exception)
        {
            return Results.NotFound(new { error = exception.Message });
        }
        catch (TeacherSubjectMismatchException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
        catch (HistoryEntryNotFoundException exception)
        {
            return Results.Problem(
                exception.Message,
                statusCode: StatusCodes.Status504GatewayTimeout);
        }
        catch (HistoryTimeoutException exception)
        {
            return Results.Problem(
                exception.Message,
                statusCode: StatusCodes.Status504GatewayTimeout);
        }
        catch (TeacherAnswerConflictException exception)
        {
            return Results.Conflict(new { error = exception.Message });
        }
        catch (ArgumentOutOfRangeException exception)
        {
            return Results.BadRequest(new { error = exception.Message });
        }
    }
}
