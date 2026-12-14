using System.Net.Http.Json;
using SkipMaster.Student.Contracts;
using SkipMaster.Student.Ports;

namespace SkipMaster.Student.Adapter.Out.Http;

public sealed class HttpTeacherClient(IHttpClientFactory httpClientFactory) : ITeacherClient
{
    public async Task InitializeSessionAsync(
        string baseUrl,
        int sessionId,
        int seed,
        CancellationToken cancellationToken)
    {
        using HttpClient client = CreateClient(baseUrl);

        using HttpResponseMessage response = await client.PostAsync(
            $"api/professor/sessions/{sessionId}/initialize?seed={seed}",
            content: null,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<AskTeacherResponse> AskAsync(
        string baseUrl,
        AskTeacherRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        using HttpClient client = CreateClient(baseUrl);

        using HttpResponseMessage response = await client.PostAsJsonAsync(
            "api/professor/ask",
            request,
            JsonDefaults.Options,
            cancellationToken);

        await EnsureSuccessAsync(response, cancellationToken);

        AskTeacherResponse? answer = await response.Content
            .ReadFromJsonAsync<AskTeacherResponse>(JsonDefaults.Options, cancellationToken);

        return answer
            ?? throw new HttpRequestException("Сервис преподавателя вернул пустой ответ.");
    }

    private HttpClient CreateClient(string baseUrl)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseUrl);

        HttpClient client = httpClientFactory.CreateClient("teacher");
        client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/", UriKind.Absolute);
        return client;
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        string body = await response.Content.ReadAsStringAsync(cancellationToken);

        throw new HttpRequestException(
            $"Сервис преподавателя ответил {(int)response.StatusCode}. {body}",
            inner: null,
            response.StatusCode);
    }
}
