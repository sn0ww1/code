using System.Text.Json;
using System.Net.Http.Json;
namespace BlockLauncher.Networking.Modrinth;
public sealed class ModrinthClient : IModrinthClient {
 private readonly HttpClient _http;private readonly JsonSerializerOptions _json=new(JsonSerializerDefaults.Web);
 public ModrinthClient(HttpClient http){_http=http;_http.BaseAddress??=ApiEndpoints.BaseUri;_http.DefaultRequestHeaders.UserAgent.ParseAdd("BlockLauncher/1.0 (launcher client)");}
 public Task<Project> GetProjectAsync(string id,CancellationToken ct=default)=>GetAsync<Project>($"project/{Esc(id)}",ct);
 public Task<ProjectVersion> GetVersionAsync(string id,CancellationToken ct=default)=>GetAsync<ProjectVersion>($"version/{Esc(id)}",ct);
 public async Task<IReadOnlyList<ProjectVersion>> GetProjectVersionsAsync(string projectId,CancellationToken ct=default)=>await GetAsync<List<ProjectVersion>>($"project/{Esc(projectId)}/version",ct);
 public async Task<SearchResult<Project>> SearchProjectsAsync(SearchRequest request,CancellationToken ct=default){var q=$"search?query={Uri.EscapeDataString(request.Query)}&offset={Math.Max(0,request.Offset)}&limit={Math.Clamp(request.Limit,1,100)}";if(request.ProjectType is not null)q+="&project_type="+Uri.EscapeDataString(request.ProjectType);if(request.Loaders is {Count:>0})q+="&facets="+Uri.EscapeDataString("[["+string.Join(',',request.Loaders.Select(x=>$"\"categories:{x}\""))+"]]");if(request.GameVersions is {Count:>0})q+="&facets="+Uri.EscapeDataString("[["+string.Join(',',request.GameVersions.Select(x=>$"\"versions:{x}\""))+"]]");return await GetAsync<SearchResult<Project>>(q,ct);}
 private async Task<T> GetAsync<T>(string path,CancellationToken ct){using var response=await _http.GetAsync(path,ct);response.EnsureSuccessStatusCode();return await response.Content.ReadFromJsonAsync<T>(_json,ct)??throw new InvalidDataException("Modrinth API returned an empty response.");}
 private static string Esc(string id)=>Uri.EscapeDataString(id);
}