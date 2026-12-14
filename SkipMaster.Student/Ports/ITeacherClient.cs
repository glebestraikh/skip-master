using SkipMaster.Student.Contracts;

namespace SkipMaster.Student.Ports;

public interface ITeacherClient
{
    Task InitializeSessionAsync(string baseUrl, int sessionId, int seed, CancellationToken cancellationToken);

    Task<AskTeacherResponse> AskAsync(string baseUrl, AskTeacherRequest request, CancellationToken cancellationToken);
}
