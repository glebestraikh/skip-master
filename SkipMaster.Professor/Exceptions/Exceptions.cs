namespace SkipMaster.Professor.Exceptions;

public sealed class SessionNotFoundException(int sessionId)
    : Exception($"Сессия {sessionId} не найдена.")
{
    public int SessionId { get; } = sessionId;
}

public sealed class TeacherSubjectMismatchException(Subject expected, Subject actual)
    : Exception($"Преподаватель ведёт предмет {expected}, а запрос пришёл по предмету {actual}.")
{
    public Subject Expected { get; } = expected;

    public Subject Actual { get; } = actual;
}

public sealed class HistoryEntryNotFoundException(int sessionId, int day, Subject subject)
    : Exception($"В истории нет записи за день {day} по предмету {subject} (сессия {sessionId}).")
{
    public int SessionId { get; } = sessionId;

    public int Day { get; } = day;

    public Subject Subject { get; } = subject;
}

public sealed class HistoryTimeoutException(string message) : Exception(message);

public sealed class TeacherAnswerConflictException(int sessionId, int day, Subject subject)
    : Exception($"Ответ за день {day} по предмету {subject} уже сохранён (сессия {sessionId}).")
{
    public int SessionId { get; } = sessionId;

    public int Day { get; } = day;

    public Subject Subject { get; } = subject;
}
