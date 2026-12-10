using System.Text.Json.Serialization;

namespace DummyJson.ApiTests.Models;

public record CartLineItemRequest(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("quantity")] int Quantity);

public record AddCartRequest(
    [property: JsonPropertyName("userId")] int UserId,
    [property: JsonPropertyName("products")] List<CartLineItemRequest> Products);

public record CartProductItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("total")] decimal Total,
    [property: JsonPropertyName("discountPercentage")] decimal DiscountPercentage,
    [property: JsonPropertyName("discountedTotal")] decimal DiscountedTotal);

public record CartResponse(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("products")] List<CartProductItem> Products,
    [property: JsonPropertyName("total")] decimal Total,
    [property: JsonPropertyName("discountedTotal")] decimal DiscountedTotal,
    [property: JsonPropertyName("userId")] int UserId,
    [property: JsonPropertyName("totalProducts")] int TotalProducts,
    [property: JsonPropertyName("totalQuantity")] int TotalQuantity,
    [property: JsonPropertyName("isDeleted")] bool? IsDeleted,
    [property: JsonPropertyName("deletedOn")] string? DeletedOn);
