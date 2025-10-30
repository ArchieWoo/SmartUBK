namespace SmartUBK.Interfaces
{
    public interface IConfigService
    {
        string GiteeOwner { get; }
        string GiteeRepo { get; }
        string GiteeBranch { get; }
        string? GiteeToken { get; set; }
        string CsvFileName { get; }
    }
}
