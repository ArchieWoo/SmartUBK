namespace SmartUBK.Interfaces
{
    public interface IInitializationService
    {
        /// <summary>
        /// Check if local data exists
        /// </summary>
        bool HasLocalData();

        /// <summary>
        /// Initialize data from Gitee repository
        /// </summary>
        Task<(bool success, string message)> InitializeFromGiteeAsync(string? token = null);
    }
}
