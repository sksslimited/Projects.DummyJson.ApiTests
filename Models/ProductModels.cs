using System.Text.Json;
using System.Text.Json.Serialization;

namespace DummyJson.ApiTests.Models;

public record ProductItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("discountPercentage")] decimal DiscountPercentage);

public record ProductsSearchResponse(
    [property: JsonPropertyName("products")] List<ProductItem> Products,
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("skip")] int Skip,
    [property: JsonPropertyName("limit")] int Limit);

public record RawProductsPaginatedResponse(
    [property: JsonPropertyName("products")] List<JsonElement> Products,
    [property: JsonPropertyName("total")] int Total,
    [property: JsonPropertyName("skip")] int Skip,
    [property: JsonPropertyName("limit")] int Limit);

public record UpdateProductTitleRequest(
    [property: JsonPropertyName("title")] string Title);
