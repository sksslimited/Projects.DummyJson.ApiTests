using System.Text.Json.Serialization;

namespace DummyJson.ApiTests.Models;

public record HairInfo(
    [property: JsonPropertyName("color")] string Color,
    [property: JsonPropertyName("type")] string Type);

public record CoordinatesInfo(
    [property: JsonPropertyName("lat")] double Lat,
    [property: JsonPropertyName("lng")] double Lng);

public record FullAddressInfo(
    [property: JsonPropertyName("address")] string Address,
    [property: JsonPropertyName("city")] string City,
    [property: JsonPropertyName("state")] string State,
    [property: JsonPropertyName("stateCode")] string StateCode,
    [property: JsonPropertyName("postalCode")] string PostalCode,
    [property: JsonPropertyName("country")] string Country,
    [property: JsonPropertyName("coordinates")] CoordinatesInfo Coordinates);

public record CreateUserRequest(
    [property: JsonPropertyName("firstName")] string FirstName,
    [property: JsonPropertyName("lastName")] string LastName,
    [property: JsonPropertyName("age")] int Age,
    [property: JsonPropertyName("gender")] string Gender,
    [property: JsonPropertyName("hair")] HairInfo Hair,
    [property: JsonPropertyName("address")] FullAddressInfo Address);

public record UserItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("firstName")] string FirstName,
    [property: JsonPropertyName("lastName")] string LastName,
    [property: JsonPropertyName("age")] int Age,
    [property: JsonPropertyName("gender")] string Gender,
    [property: JsonPropertyName("hair")] HairInfo? Hair,
    [property: JsonPropertyName("address")] FullAddressInfo? Address);

public record UsersListResponse(
    [property: JsonPropertyName("users")] List<UserItem> Users,
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("skip")] int Skip,
    [property: JsonPropertyName("limit")] int Limit);
