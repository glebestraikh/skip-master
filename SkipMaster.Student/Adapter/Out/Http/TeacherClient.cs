using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SkipMaster.Student.Contracts;
using SkipMaster.Student.Model;

namespace SkipMaster.Student.Adapter.Out.Http;

public sealed class TeacherClient : ITeacherClient
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _json;
    private readonly string[] _urls;

    public TeacherClient(HttpClient client, IConfiguration configuration, IOptions<JsonOptions> json)
    {
        _client = client;
        _json = json.Value.SerializerOptions;
        _urls = configuration.GetSection("TeacherUrls").Get<string[]>() ?? [];
        if (_urls.Length != SubjectInfo.Count || _urls.Any(url => !Uri.IsWellFormedUriString(url, UriKind.Absolute)))
        {
            throw new InvalidOperationException($"Укажите {SubjectInfo.Count} адресов в TeacherUrls.");
        }
    }

    public async Task InitializeSessionAsync(Subject subject, int sessionId, CancellationToken cancellationToken)
    {
        string url = $"{_urls[(int)subject].TrimEnd('/')}/api/professor/sessions/{sessionId}/initialize";
        using HttpResponseMessage response = await _client.PostAsync(url, null, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task<AskTeacherResponse> AskAsync(AskTeacherRequest request, CancellationToken cancellationToken)
    {
        string url = $"{_urls[(int)request.Subject].TrimEnd('/')}/api/professor/ask";
        using HttpResponseMessage response = await _client.PostAsJsonAsync(
            url, request, _json, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<AskTeacherResponse>(_json, cancellationToken)
            ?? throw new HttpRequestException("Сервис преподавателя вернул пустой ответ.");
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
