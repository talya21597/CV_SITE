using Microsoft.AspNetCore.Mvc;
using CVSite.Service;

namespace CVSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _githubService;
        private readonly ILogger<PortfolioController> _logger;

        public PortfolioController(IGitHubService githubService, ILogger<PortfolioController> logger)
        {
            _githubService = githubService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
        {
            try
            {
                _logger.LogInformation("Getting portfolio repositories");
                var repositories = await _githubService.GetPortfolioAsync();
                return Ok(repositories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting portfolio");
                return StatusCode(500, new { message = "Error getting portfolio", error = ex.Message });
            }
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<RepositoryInfo>>> SearchRepositories(
            [FromQuery] string? repositoryName = null,
            [FromQuery] string? language = null,
            [FromQuery] string? username = null)
        {
            try
            {
                _logger.LogInformation("Searching repositories");
                var repositories = await _githubService.SearchRepositoriesAsync(repositoryName, language, username);
                return Ok(repositories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching repositories");
                return StatusCode(500, new { message = "Error searching repositories", error = ex.Message });
            }
        }
    }
}
