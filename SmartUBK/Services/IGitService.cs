using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartUBK.Services
{
    public interface IGitService
    {
        /// <summary>
        /// Try fetch specified files from Gitee repo. Owner and repo required. Returns dictionary of path->content for found files.
        /// </summary>
        Task<Dictionary<string, string>> FetchFilesFromGiteeAsync(string owner, string repo, string branch, IEnumerable<string> paths, string token);
    }
}