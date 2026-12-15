using SkipMaster.Student.Adapter.Out.Http;
using SkipMaster.Student.Contracts;

namespace SkipMaster.Tests.Fakes;

internal sealed class FakeTeacherClient : ITeacherClient
{
    public Func<int, AskTeacherRequest, AskTeacherResponse>? Handler { get; set; }

    public List<Subject> InitializedSubjects { get; } = [];

    public List<AskTeacherRequest> Requests { get; } = [];

    public Task InitializeSessionAsync(
        Subject subject,
        int sessionId,
        CancellationToken cancellationToken)
    {
        InitializedSubjects.Add(subject);
        return Task.CompletedTask;
    }

    public Task<AskTeacherResponse> AskAsync(
        AskTeacherRequest request,
        CancellationToken cancellationToken)
    {
        Requests.Add(request);

        AskTeacherResponse response = Handler is null
            ? new AskTeacherResponse(false)
            : Handler(Requests.Count, request);

        return Task.FromResult(response);
    }
}
