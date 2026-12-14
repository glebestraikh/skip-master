namespace SkipMaster.Student.Exceptions;

public sealed class SessionNotFoundException(int sessionId)
    : Exception($"Сессия {sessionId} не найдена.")
{
    public int SessionId { get; } = sessionId;
}
