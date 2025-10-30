namespace SmartUBK.Models
{
    public class UBKItemModel
    {
        public string? AbbreviationName { get; set; }
        public string?  ShortName { get; set; }
        public string? LongNameEnglish { get; set; }
        public string? LongNameGerman { get; set; }
        public string? EnglishDescription { get; set; }
        public string? GermanDescription { get; set; }
        public string? DomainName { get; set; }
        public string? Category { get; set; }
        public string? Classification { get; set; }
        public string? CreatedBy { get; set; }
        public string? LifecycleStage { get; set; }
        public string? CreationDate { get; set; }
        public string? LastModifiedDate { get; set; }

        // Score used for fuzzy search ranking
        public int Score { get; set; }

        // Property for alternating row colors
        public bool IsEvenRow { get; set; }
    }
}
