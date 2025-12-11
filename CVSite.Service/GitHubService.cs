using Octokit;
using Microsoft.Extensions.Options;

namespace CVSite.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryInfo>> GetPortfolioAsync();
        Task<List<RepositoryInfo>> SearchRepositoriesAsync(
            string? repositoryName = null, 
            string? language = null, 
            string? username = null);
    }

    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubOptions _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options.Value;

            if (!string.IsNullOrEmpty(_options.Token))
            {
                var credentials = new Credentials(_options.Token);
                _client = new GitHubClient(new ProductHeaderValue("CVSite"))
                {
                    Credentials = credentials
                };
            }
            else
            {
                _client = new GitHubClient(new ProductHeaderValue("CVSite"));
            }
        }

        public async Task<List<RepositoryInfo>> GetPortfolioAsync()
        {
            if (string.IsNullOrEmpty(_options.Username))
                throw new InvalidOperationException("Username is required");

            var result = new List<RepositoryInfo>();

            try
            {
                var repos = await _client.Repository.GetAllForUser(_options.Username);

                foreach (var repo in repos)
                {
                    var repoInfo = new RepositoryInfo
                    {
                        Name = repo.Name,
                        Url = repo.HtmlUrl,
                        Description = repo.Description,
                        Stars = repo.StargazersCount,
                        HomePage = repo.Homepage,
                        IsPrivate = repo.Private,
                        LastCommitDate = repo.UpdatedAt.DateTime
                    };

                    try
                    {
                        var languages = await _client.Repository.GetAllLanguages(
                            _options.Username, repo.Name);
                        repoInfo.Languages = languages.Select(l => l.Name).ToList();
                    }
                    catch { }

                    try
                    {
                        var prs = await _client.PullRequest.GetAllForRepository(
                            _options.Username, repo.Name);
                        repoInfo.PullRequests = prs.Count;
                    }
                    catch { }

                    result.Add(repoInfo);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    $"Failed to get portfolio for user {_options.Username}", ex);
            }

            return result;
        }

        public async Task<List<RepositoryInfo>> SearchRepositoriesAsync(
            string? repositoryName = null,
            string? language = null,
            string? username = null)
        {
            var result = new List<RepositoryInfo>();

            try
            {
                IReadOnlyList<Repository> repos;

                if (!string.IsNullOrEmpty(username))
                    repos = await _client.Repository.GetAllForUser(username);
                else
                    repos = await _client.Repository.GetAllPublic();

                var filtered = repos.AsEnumerable();

                if (!string.IsNullOrEmpty(repositoryName))
                    filtered = filtered.Where(r => r.Name.Contains(repositoryName, StringComparison.OrdinalIgnoreCase));

                filtered = filtered.OrderByDescending(r => r.StargazersCount).Take(30);

                foreach (var repo in filtered)
                {
                    var repoInfo = new RepositoryInfo
                    {
                        Name = repo.Name,
                        Url = repo.HtmlUrl,
                        Description = repo.Description,
                        Stars = repo.StargazersCount,
                        HomePage = repo.Homepage,
                        IsPrivate = repo.Private,
                        LastCommitDate = repo.UpdatedAt.DateTime
                    };

                    try
                    {
                        var languages = await _client.Repository.GetAllLanguages(
                            repo.Owner.Login, repo.Name);
                        repoInfo.Languages = languages.Select(l => l.Name).ToList();
                    }
                    catch { }

                    if (!string.IsNullOrEmpty(language))
                    {
                        if (repoInfo.Languages.Any(l => l.Equals(language, StringComparison.OrdinalIgnoreCase)))
                            result.Add(repoInfo);
                    }
                    else
                        result.Add(repoInfo);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Failed to search repositories", ex);
            }

            return result;
        }
    }
}
