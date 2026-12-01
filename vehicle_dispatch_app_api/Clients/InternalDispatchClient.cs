
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace vehicle_dispatch_app_api.Clients;

public class InternalDispatchClient
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<InternalDispatchClient> _logger;

    public InternalDispatchClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<InternalDispatchClient> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    // ==========================================
    // 共用：建立內網 API Request
    // ==========================================

    private HttpRequestMessage CreateRequest(
        HttpMethod method,
        string path,
        string authorizationHeader,
        string dpopProof,
        string originalUri,
        Guid? driverId = null)
    {
        var apiKey = _configuration["InternalApi:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "找不到 InternalApi:ApiKey 設定");
        }

        if (!AuthenticationHeaderValue.TryParse(
                authorizationHeader,
                out var authorization) ||
            !string.Equals(
                authorization.Scheme,
                "Bearer",
                StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(authorization.Parameter))
        {
            throw new ArgumentException("JWT 格式錯誤");
        }

        if (string.IsNullOrWhiteSpace(dpopProof))
        {
            throw new ArgumentException("DPoP Proof 不可為空");
        }

        if (!Uri.TryCreate(
                originalUri,
                UriKind.Absolute,
                out var uri) ||
            uri.Query.Length > 0 ||
            uri.Fragment.Length > 0)
        {
            throw new ArgumentException("原始公開 URI 格式錯誤");
        }

        var request = new HttpRequestMessage(method, path);

        request.Headers.Authorization = authorization;

        request.Headers.Add("X-Internal-Api-Key", apiKey);
        request.Headers.Add("DPoP", dpopProof);
        request.Headers.Add("X-Original-Method", method.Method);
        request.Headers.Add("X-Original-Uri", originalUri);

        if (driverId.HasValue)
        {
            request.Headers.Add(
                "X-Driver-Id",
                driverId.Value.ToString());
        }

        return request;
    }

    // ==========================================
    // 共用：送出 Request 並記錄失敗 Response
    // ==========================================

    private async Task<HttpResponseMessage> SendRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (response.IsSuccessStatusCode)
        {
            return response;
        }

        string responseBody = string.Empty;

        try
        {
            var originalContent = response.Content;

            if (originalContent != null)
            {
                // 先讀取原始 Response Body
                var bodyBytes = await originalContent
                    .ReadAsByteArrayAsync(cancellationToken);

                responseBody = Encoding.UTF8.GetString(bodyBytes);

                // 保存原本的 Content Headers
                var originalHeaders = originalContent.Headers.ToArray();

                // 還原 Response Content，確保 Controller
                // 後續仍然可以正常讀取 Response Body
                var restoredContent = new ByteArrayContent(bodyBytes);

                foreach (var header in originalHeaders)
                {
                    restoredContent.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value);
                }

                response.Content = restoredContent;

                originalContent.Dispose();
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "讀取內網 API Response Body 失敗");
        }

        // 限制 Log 長度，避免輸出過大的錯誤內容
        const int maxLogLength = 4000;

        if (responseBody.Length > maxLogLength)
        {
            responseBody = responseBody.Substring(0, maxLogLength)
                + "... (truncated)";
        }

        _logger.LogWarning(
            "Internal API request failed. " +
            "Method={Method}, " +
            "Uri={Uri}, " +
            "StatusCode={StatusCode}, " +
            "ReasonPhrase={ReasonPhrase}, " +
            "ResponseBody={ResponseBody}",
            request.Method,
            request.RequestUri,
            (int)response.StatusCode,
            response.ReasonPhrase,
            responseBody);

        return response;
    }

    // ==========================================
    // GET：取得司機任務
    // ==========================================

    public async Task<HttpResponseMessage> GetTasksAsync(
        Guid driverId,
        string authorizationHeader,
        string dpopProof,
        string originalUri,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(
            HttpMethod.Get,
            "api/internal/dispatch/tasks",
            authorizationHeader,
            dpopProof,
            originalUri,
            driverId);

        return await SendRequestAsync(
            request,
            cancellationToken);
    }

    // ==========================================
    // GET：取得任務詳細資訊
    // ==========================================

    public async Task<HttpResponseMessage> GetTaskDetailAsync(
        string dispatchNo,
        Guid driverId,
        string authorizationHeader,
        string dpopProof,
        string originalUri,
        CancellationToken cancellationToken = default)
    {
        var path =
            $"api/internal/dispatch/tasks/{Uri.EscapeDataString(dispatchNo)}";

        using var request = CreateRequest(
            HttpMethod.Get,
            path,
            authorizationHeader,
            dpopProof,
            originalUri,
            driverId);

        return await SendRequestAsync(
            request,
            cancellationToken);
    }

    // ==========================================
    // POST：同步任務執行資料
    // ==========================================

    public async Task<HttpResponseMessage> SyncExecutionAsync(
        JsonElement payload,
        string authorizationHeader,
        string dpopProof,
        string originalUri,
        CancellationToken cancellationToken = default)
    {
        if (payload.ValueKind != JsonValueKind.Object)
        {
            throw new ArgumentException(
                "同步資料必須是 JSON Object");
        }

        using var request = CreateRequest(
            HttpMethod.Post,
            "api/internal/dispatch/sync",
            authorizationHeader,
            dpopProof,
            originalUri);

        request.Content = JsonContent.Create(payload);

        return await SendRequestAsync(
            request,
            cancellationToken);
    }
}
