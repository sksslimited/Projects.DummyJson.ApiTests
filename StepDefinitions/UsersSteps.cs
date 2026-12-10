using System.Globalization;
using System.Net.Http.Json;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Support;
using FluentAssertions;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class UsersSteps(TestContextState state) : IDisposable
{
    private readonly DummyJsonApiClient _client = new();
    private UsersListResponse? _filteredUsers;
    private UserItem? _createdUser;

    [When("I filter users by {string} equal to {string}")]
    public async Task WhenIFilterUsersByAttribute(string key, string value)
    {
        key.Should().Be("hair.color");
        state.LastResponse = await _client.FilterUsersByHairColorAsync(value);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _filteredUsers = await state.LastResponse.Content.ReadFromJsonAsync<UsersListResponse>();
        }
    }

    [Then("the total count of users with red hair should match the returned users list count")]
    public void ThenTotalCountShouldMatchListCount()
    {
        _filteredUsers.Should().NotBeNull();
        _filteredUsers!.Total.Should().BeGreaterThan(0);
        _filteredUsers.Users.Should().HaveCount(_filteredUsers.Total);
    }

    [Then("every returned user should have hair color {string}")]
    public void ThenEveryReturnedUserShouldHaveHairColor(string expectedColor)
    {
        _filteredUsers.Should().NotBeNull();
        _filteredUsers!.Users.Should().NotBeEmpty();
        _filteredUsers.Users.Should().OnlyContain(u =>
            u.Hair != null &&
            string.Equals(u.Hair.Color, expectedColor, StringComparison.OrdinalIgnoreCase));
    }

    [Given("I prepare a new user payload with:")]
    public void GivenIPrepareANewUserPayload(Table table)
    {
        var map = table.Rows.ToDictionary(r => r["Field"].Trim(), r => r["Value"].Trim());

        var address = new FullAddressInfo(
            Address: map["Address"],
            City: map["City"],
            State: map["State"],
            StateCode: map["StateCode"],
            PostalCode: map["PostalCode"],
            Country: map["Country"],
            Coordinates: new CoordinatesInfo(
                Lat: double.Parse(map["Latitude"], CultureInfo.InvariantCulture),
                Lng: double.Parse(map["Longitude"], CultureInfo.InvariantCulture)));

        var hair = new HairInfo(
            Color: map["HairColor"],
            Type: map["HairType"]);

        state.PendingUserRequest = new CreateUserRequest(
            FirstName: map["FirstName"],
            LastName: map["LastName"],
            Age: int.Parse(map["Age"], CultureInfo.InvariantCulture),
            Gender: map["Gender"],
            Hair: hair,
            Address: address);
    }

    [When("I send a request to add the new user")]
    public async Task WhenISendARequestToAddTheNewUser()
    {
        state.PendingUserRequest.Should().NotBeNull();
        state.LastResponse = await _client.AddUserAsync(state.PendingUserRequest!);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _createdUser = await state.LastResponse.Content.ReadFromJsonAsync<UserItem>();
        }
    }

    [Then("the created user response should contain a generated {string}")]
    public void ThenCreatedUserShouldContainGeneratedField(string fieldName)
    {
        fieldName.Should().Be("id");
        _createdUser.Should().NotBeNull();
        _createdUser!.Id.Should().BeGreaterThan(0);
    }

    [Then("the created user should match the submitted profile and full address attributes")]
    public void ThenCreatedUserShouldMatchSubmittedPayload()
    {
        _createdUser.Should().NotBeNull();
        state.PendingUserRequest.Should().NotBeNull();

        var expected = state.PendingUserRequest!;
        _createdUser!.FirstName.Should().Be(expected.FirstName);
        _createdUser.LastName.Should().Be(expected.LastName);
        _createdUser.Age.Should().Be(expected.Age);
        _createdUser.Gender.Should().Be(expected.Gender);
        _createdUser.Hair.Should().NotBeNull();
        _createdUser.Hair!.Color.Should().Be(expected.Hair.Color);
        _createdUser.Hair.Type.Should().Be(expected.Hair.Type);
        _createdUser.Address.Should().NotBeNull();
        _createdUser.Address!.Address.Should().Be(expected.Address.Address);
        _createdUser.Address.City.Should().Be(expected.Address.City);
        _createdUser.Address.State.Should().Be(expected.Address.State);
        _createdUser.Address.StateCode.Should().Be(expected.Address.StateCode);
        _createdUser.Address.PostalCode.Should().Be(expected.Address.PostalCode);
        _createdUser.Address.Country.Should().Be(expected.Address.Country);
        _createdUser.Address.Coordinates.Lat.Should().BeApproximately(expected.Address.Coordinates.Lat, 0.0001);
        _createdUser.Address.Coordinates.Lng.Should().BeApproximately(expected.Address.Coordinates.Lng, 0.0001);
    }

    public void Dispose() => _client.Dispose();
}
