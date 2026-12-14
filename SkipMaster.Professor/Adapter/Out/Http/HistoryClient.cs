using System.Net;
using System.Net.Http.Json;
using SkipMaster.Professor.Contracts;
using SkipMaster.Professor.Exceptions;

namespace SkipMaster.Professor.Adapter.Out.Http;

public sealed class HistoryClient(HttpClient client) : IHistoryClient
{
    public async Task<bool> WasAskedAsync(
        int sessionId,
        int day,
        Subject subject,
        TimeSpan timeout,
        CancellationToken cancellationToken)
    {
        int waitMilliseconds = (int)Math.Clamp(
            timeout.TotalMilliseconds,
            min: 0,
            max: 60_000);

        string url = $"api/history/{sessionId}/days/{day}/subjects/{subject}?waitMs={waitMilliseconds}";

        using HttpResponseMessage response = await client.GetAsync(url, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            throw new HistoryEntryNotFoundException(sessionId, day, subject);
        }

        if (response.StatusCode is HttpStatusCode.GatewayTimeout or HttpStatusCode.RequestTimeout)
        {
            throw new HistoryTimeoutException(
                $"Сервис истории не отдал запись за день {day} по предмету {subject}.");
        }

        response.EnsureSuccessStatusCode();

        HistoryEntryResponse? entry = await response.Content
            .ReadFromJsonAsync<HistoryEntryResponse>(JsonDefaults.Options, cancellationToken);

        return entry?.Asked
            ?? throw new HistoryTimeoutException(
                $"Сервис истории вернул пустой ответ за день {day} по предмету {subject}.");
    }
}
