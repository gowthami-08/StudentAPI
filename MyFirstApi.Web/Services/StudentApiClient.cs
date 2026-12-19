using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using MyFirstApi.Web.Models;

namespace MyFirstApi.Web.Services;

public class StudentApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;
    private readonly AuthSessionService _session;

    public StudentApiClient(HttpClient http, AuthSessionService session)
    {
        _http = http;
        _session = session;
    }

    public string BaseUrl => _http.BaseAddress?.ToString().TrimEnd('/') ?? "http://localhost:5252";

    public Task<ApiResult<SchoolInfoResponse>> GetSchoolInfoAsync() =>
        SendAsync<SchoolInfoResponse>(HttpMethod.Get, "api/info");

    public async Task<ApiResult<string>> CheckHealthAsync()
    {
        try
        {
            using var response = await _http.GetAsync("api/test/hello");
            var body = await response.Content.ReadAsStringAsync();
            return response.IsSuccessStatusCode
                ? ApiResult<string>.Ok(body.Trim('"'), (int)response.StatusCode)
                : ApiResult<string>.Fail($"API returned {(int)response.StatusCode}", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<string>.Fail($"API unreachable: {ex.Message}", 0);
        }
    }

    public async Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request)
    {
        var result = await SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/login", request, includeAuth: false);
        if (result.Success && result.Data is not null)
        {
            await _session.SetSessionAsync(result.Data);
        }
        return result;
    }

    public async Task<ApiResult<string>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            using var response = await _http.PostAsJsonAsync("api/auth/register", request, JsonOptions);
            if (response.IsSuccessStatusCode)
            {
                return ApiResult<string>.Ok("Account created successfully. You can now sign in.", (int)response.StatusCode);
            }

            var error = await ParseErrorAsync(response);
            return ApiResult<string>.Fail(error, (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<string>.Fail($"Unable to reach API: {ex.Message}", 0);
        }
    }

    public Task<ApiResult<List<StudentDto>>> GetStudentsAsync(bool useV2 = false)
    {
        var path = useV2 ? "api/v2/students" : "api/students";
        return SendAsync<List<StudentDto>>(HttpMethod.Get, path);
    }

    public Task<ApiResult<StudentDto>> GetStudentByIdAsync(int id) =>
        SendAsync<StudentDto>(HttpMethod.Get, $"api/students/{id}");

    public Task<ApiResult<StudentDto>> GetStudentByEmailAsync(string email) =>
        SendAsync<StudentDto>(HttpMethod.Get, $"api/students/by-email?email={Uri.EscapeDataString(email)}");

    public Task<ApiResult<StudentDto>> CreateStudentAsync(StudentFormModel form)
    {
        var payload = new CreateStudentPayload
        {
            Name = form.Name.Trim(),
            Email = form.Email.Trim(),
            Age = form.Age,
            Course = form.Course.Trim(),
            Phone = form.Phone.Trim(),
            GradePoints = new List<double> { form.InitialGradePoint }
        };

        return SendAsync<StudentDto>(HttpMethod.Post, "api/students", payload);
    }

    public async Task<ApiResult<bool>> UpdateStudentAsync(int id, StudentFormModel form)
    {
        var payload = new UpdateStudentPayload
        {
            Name = form.Name.Trim(),
            Email = form.Email.Trim(),
            Age = form.Age,
            Course = form.Course.Trim(),
            Phone = form.Phone.Trim(),
            Gradepoints = new List<double> { form.InitialGradePoint }
        };

        return await SendNoContentAsync(HttpMethod.Put, $"api/students/{id}", payload);
    }

    public Task<ApiResult<bool>> DeleteStudentAsync(int id) =>
        SendNoContentAsync(HttpMethod.Delete, $"api/students/{id}");

    public async Task<ApiResult<bool>> AddGradeAsync(int studentId, AddGradeRequest request) =>
        await SendNoContentAsync(HttpMethod.Post, $"api/students/{studentId}/grades", request);

    public Task<ApiResult<GpaResponse>> GetGpaAsync(int studentId) =>
        SendAsync<GpaResponse>(HttpMethod.Get, $"api/students/{studentId}/gpa");

    public async Task<ApiResult<string>> ChangeUserRoleAsync(int userId, string role)
    {
        var result = await SendAsync<JsonElement>(
            HttpMethod.Put,
            $"api/users/{userId}/role",
            new { role });

        if (!result.Success)
        {
            return ApiResult<string>.Fail(result.ErrorMessage ?? "Role update failed.", result.StatusCode);
        }

        var message = result.Data.ValueKind == JsonValueKind.Object &&
                      result.Data.TryGetProperty("message", out var msgProp)
            ? msgProp.GetString() ?? "User role updated."
            : "User role updated.";

        return ApiResult<string>.Ok(message, result.StatusCode);
    }

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        object? payload = null,
        bool includeAuth = true)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (includeAuth && !string.IsNullOrWhiteSpace(_session.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);
            }

            if (payload is not null)
            {
                request.Content = JsonContent.Create(payload, options: JsonOptions);
            }

            using var response = await _http.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized && includeAuth)
            {
                await _session.ClearSessionAsync();
            }

            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions);
                return data is not null
                    ? ApiResult<T>.Ok(data, (int)response.StatusCode)
                    : ApiResult<T>.Fail("Empty response from server.", (int)response.StatusCode);
            }

            var error = await ParseErrorAsync(response);
            return ApiResult<T>.Fail(error, (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<T>.Fail($"Unable to connect to API ({BaseUrl}): {ex.Message}", 0);
        }
    }

    private async Task<ApiResult<bool>> SendNoContentAsync(
        HttpMethod method,
        string url,
        object? payload = null)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (!string.IsNullOrWhiteSpace(_session.Token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.Token);
            }

            if (payload is not null)
            {
                request.Content = JsonContent.Create(payload, options: JsonOptions);
            }

            using var response = await _http.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await _session.ClearSessionAsync();
            }

            if (response.IsSuccessStatusCode)
            {
                return ApiResult<bool>.Ok(true, (int)response.StatusCode);
            }

            var error = await ParseErrorAsync(response);
            return ApiResult<bool>.Fail(error, (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Unable to connect to API ({BaseUrl}): {ex.Message}", 0);
        }
    }

    private static async Task<string> ParseErrorAsync(HttpResponseMessage response)
    {
        var raw = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(raw))
        {
            return response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Authentication required. Please sign in again.",
                HttpStatusCode.Forbidden => "You do not have permission to perform this action.",
                HttpStatusCode.NotFound => "The requested record was not found.",
                _ => $"Request failed with status {(int)response.StatusCode}."
            };
        }

        try
        {
            using var doc = JsonDocument.Parse(raw);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.String)
                {
                    return msg.GetString() ?? raw;
                }

                if (root.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
                {
                    var title = root.TryGetProperty("title", out var t) ? t.GetString() : null;
                    return string.IsNullOrWhiteSpace(title)
                        ? detail.GetString() ?? raw
                        : $"{title}: {detail.GetString()}";
                }

                if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var prop in errors.EnumerateObject())
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in prop.Value.EnumerateArray())
                            {
                                var text = item.GetString();
                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    messages.Add(text);
                                }
                            }
                        }
                    }

                    if (messages.Count > 0)
                    {
                        return string.Join(" ", messages);
                    }
                }

                if (root.TryGetProperty("title", out var titleOnly) && titleOnly.ValueKind == JsonValueKind.String)
                {
                    return titleOnly.GetString() ?? raw;
                }
            }
        }
        catch
        {
            // Return plain text body when response isn't JSON.
        }

        return raw.Trim('"');
    }
}
