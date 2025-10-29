using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace SmartUBK.Services
{
    public class GiteeService : IGitService
    {
        private readonly HttpClient _http = new();

        public async Task<Dictionary<string, string>> FetchFilesFromGiteeAsync(string owner, string repo, string branch, IEnumerable<string> paths, string token)
        {
            // Gitee raw file URL format: https://gitee.com/{owner}/{repo}/raw/{branch}/{path}
            var results = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            foreach (var path in paths)
            {
                var url = $"https://gitee.com/{owner}/{repo}/raw/{branch}/{path}";
                try
                {
                    var res = await _http.GetAsync(url);
                    if (res.IsSuccessStatusCode)
                    {
                        var content = await res.Content.ReadAsStringAsync();
                        results[path] = content;
                    }
                }
                catch { }
            }

            return results;
        }
    }
}