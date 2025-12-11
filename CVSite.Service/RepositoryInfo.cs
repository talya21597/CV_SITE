namespace CVSite.Service
{
    public class RepositoryInfo
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int Stars { get; set; }
        public int PullRequests { get; set; }
        public DateTime? LastCommitDate { get; set; }
        public List<string> Languages { get; set; } = new List<string>();
        public string? HomePage { get; set; }
        public bool IsPrivate { get; set; }
    }
}
