using System.Net.Http.Json;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Support;
using FluentAssertions;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class AuthSteps(TestContextState state) : IDisposable
{
    private readonly DummyJsonApiClient _client = new();
    private LoginResponse? _loginResponse;
    private CurrentUserResponse? _currentUser;

    [Given("the DummyJSON API base URL is configured")]
    public void GivenTheBaseUrlIsConfigured()
    {
        // Defaults to https://dummyjson.com
    }

    [When("I send a login request with username {string} and password {string}")]
    public async Task WhenISendALoginRequest(string username, string password)
    {
        state.LastResponse = await _client.LoginAsync(new LoginRequest(username, password));
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _loginResponse = await state.LastResponse.Content.ReadFromJsonAsync<LoginResponse>();
        }
    }

    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int expectedStatusCode)
    {
        state.LastResponse.Should().NotBeNull();
        ((int)state.LastResponse!.StatusCode).Should().Be(expectedStatusCode);
    }

    [Then("the response should contain a non-empty access token")]
    public void ThenTheResponseShouldContainANonEmptyAccessToken()
    {
        _loginResponse.Should().NotBeNull();
        _loginResponse!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Then("the access token should be stored in the test context")]
    public void ThenTheAccessTokenShouldBeStoredInTheTestContext()
    {
        state.AccessToken = _loginResponse!.AccessToken;
        state.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [Given("I have an authenticated access token for username {string} and password {string}")]
    public async Task GivenIHaveAnAuthenticatedAccessToken(string username, string password)
    {
        var response = await _client.LoginAsync(new LoginRequest(username, password));
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        state.AccessToken = login!.AccessToken;
    }

    [When("I request the current authenticated user profile using the stored access token")]
    public async Task WhenIRequestTheCurrentAuthenticatedUserProfile()
    {
        state.AccessToken.Should().NotBeNullOrWhiteSpace();
        state.LastResponse = await _client.GetCurrentUserAsync(state.AccessToken!);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _currentUser = await state.LastResponse.Content.ReadFromJsonAsync<CurrentUserResponse>();
        }
    }

    [Then("the authenticated user {string} should be a positive integer")]
    public void ThenTheAuthenticatedUserIdShouldBeAPositiveInteger(string fieldName)
    {
        fieldName.Should().Be("id");
        _currentUser.Should().NotBeNull();
        _currentUser!.Id.Should().BeGreaterThan(0);
    }

    [Then("the authenticated user {string} should be {string}")]
    public void ThenTheAuthenticatedUserFieldShouldBe(string fieldName, string expectedValue)
    {
        _currentUser.Should().NotBeNull();
        switch (fieldName)
        {
            case "firstName":
                _currentUser!.FirstName.Should().Be(expectedValue);
                break;
            case "lastName":
                _currentUser!.LastName.Should().Be(expectedValue);
                break;
            default:
                throw new ArgumentException($"Unsupported field: {fieldName}");
        }
    }

    public void Dispose() => _client.Dispose();
}
