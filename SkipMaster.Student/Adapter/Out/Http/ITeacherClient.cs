using SkipMaster.Student.Contracts;

namespace SkipMaster.Student.Adapter.Out.Http;

public interface ITeacherClient
{
    Task InitializeSessionAsync(Subject subject, int sessionId, CancellationToken cancellationToken);

    Task<AskTeacherResponse> AskAsync(AskTeacherRequest request, CancellationToken cancellationToken);
}
