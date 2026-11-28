using System.Net.Http.Json;
using Portfolio.Models;

namespace Portfolio.Services;

public class PortfolioService
{
    private readonly HttpClient _http;
    private Task<List<ProjectModel>>? _projectsTask;
    private Task<List<TechnologyModel>>? _technologiesTask;
    private Task<List<AchievementModel>>? _achievementsTask;
    private Task<ConfigModel>? _configTask;

    public PortfolioService(HttpClient http)
    {
        _http = http;
    }

    public Task<List<ProjectModel>> GetProjectsAsync()
    {
        _projectsTask ??= LoadProjectsAsync();
        return _projectsTask;
    }

    public Task<List<TechnologyModel>> GetTechnologiesAsync()
    {
        _technologiesTask ??= LoadTechnologiesAsync();
        return _technologiesTask;
    }

    public Task<List<AchievementModel>> GetAchievementsAsync()
    {
        _achievementsTask ??= LoadAchievementsAsync();
        return _achievementsTask;
    }

    public Task<ConfigModel> GetConfigAsync()
    {
        _configTask ??= LoadConfigAsync();
        return _configTask;
    }

    private async Task<List<ProjectModel>> LoadProjectsAsync()
    {
        try
        {
            var data = await _http.GetFromJsonAsync<ProjectsData>("data/projects.json");
            return data?.Projects ?? new List<ProjectModel>();
        }
        catch (HttpRequestException)
        {
            return new List<ProjectModel>();
        }
    }

    private async Task<List<TechnologyModel>> LoadTechnologiesAsync()
    {
        try
        {
            var data = await _http.GetFromJsonAsync<TechnologiesData>("data/technologies.json");
            return data?.Technologies ?? new List<TechnologyModel>();
        }
        catch (HttpRequestException)
        {
            return new List<TechnologyModel>();
        }
    }

    private async Task<List<AchievementModel>> LoadAchievementsAsync()
    {
        try
        {
            var data = await _http.GetFromJsonAsync<AchievementsData>("data/achievements.json");
            return data?.Achievements ?? new List<AchievementModel>();
        }
        catch (HttpRequestException)
        {
            return new List<AchievementModel>();
        }
    }

    private async Task<ConfigModel> LoadConfigAsync()
    {
        try
        {
            var data = await _http.GetFromJsonAsync<ConfigModel>("data/config.json");
            return data ?? new ConfigModel();
        }
        catch (HttpRequestException)
        {
            return new ConfigModel();
        }
    }

    private sealed class ProjectsData { public List<ProjectModel> Projects { get; set; } = new(); }
    private sealed class TechnologiesData { public List<TechnologyModel> Technologies { get; set; } = new(); }
    private sealed class AchievementsData { public List<AchievementModel> Achievements { get; set; } = new(); }
}
