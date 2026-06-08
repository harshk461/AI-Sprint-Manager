using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using AiSprintManager.Infrastructure.Persistence;

namespace AiSprintManager.IntegrationTests;

[Collection("Integration")]
public class RequirementFlowIntegrationTests
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public RequirementFlowIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        SeedTestData();
    }

    private void SeedTestData()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!db.Users.Any())
        {
            DbSeeder.SeedAsync(scope.ServiceProvider).GetAwaiter().GetResult();
        }
    }

    [Fact]
    public async Task GenerateTickets_FromRequirement_CreatesAndAutoAssignsTickets()
    {
        var token = await GetAdminTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var projectsResponse = await _client.GetAsync("/api/v1/projects");
        projectsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var projectsJson = await projectsResponse.Content.ReadFromJsonAsync<JsonElement>();
        var projectId = projectsJson.GetProperty("data")[0].GetProperty("id").GetGuid();

        var requirementsResponse = await _client.GetAsync($"/api/v1/requirements?projectId={projectId}");
        requirementsResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var requirementsJson = await requirementsResponse.Content.ReadFromJsonAsync<JsonElement>();
        var requirementId = requirementsJson.GetProperty("data")[0].GetProperty("id").GetGuid();

        var generateResponse = await _client.PostAsync(
            $"/api/v1/requirements/{requirementId}/generate-tickets?autoAssign=true",
            null);

        generateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await generateResponse.Content.ReadFromJsonAsync<JsonElement>();
        result.GetProperty("success").GetBoolean().Should().BeTrue();
        result.GetProperty("data").GetProperty("created").GetInt32().Should().BeGreaterThan(0);

        var tickets = result.GetProperty("data").GetProperty("tickets");
        tickets.GetArrayLength().Should().BeGreaterThan(0);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.AssignmentHistories.Any().Should().BeTrue();
    }

    private async Task<string> GetAdminTokenAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new
        {
            email = "admin@aisprint.local",
            password = "Admin123!"
        });

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        return json.GetProperty("data").GetProperty("accessToken").GetString()!;
    }
}
