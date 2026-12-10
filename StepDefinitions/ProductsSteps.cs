using System.Net.Http.Json;
using System.Text.Json;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Support;
using FluentAssertions;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class ProductsSteps(TestContextState state) : IDisposable
{
    private readonly DummyJsonApiClient _client = new();
    private ProductsSearchResponse? _searchResponse;
    private RawProductsPaginatedResponse? _paginatedResponse;
    private ProductItem? _updatedProduct;

    [When("I search for products matching {string}")]
    public async Task WhenISearchForProductsMatching(string query)
    {
        state.LastResponse = await _client.SearchProductsAsync(query);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _searchResponse = await state.LastResponse.Content.ReadFromJsonAsync<ProductsSearchResponse>();
        }
    }

    [Then("the search results should contain a product with title {string}")]
    public void ThenSearchResultsShouldContainProductWithTitle(string title)
    {
        _searchResponse.Should().NotBeNull();
        _searchResponse!.Products.Should().Contain(p =>
            string.Equals(p.Title, title, StringComparison.OrdinalIgnoreCase));
    }

    [Then("that product should have a valid positive price")]
    public void ThenThatProductShouldHaveAValidPositivePrice()
    {
        _searchResponse.Should().NotBeNull();
        var product = _searchResponse!.Products.First(p =>
            p.Title.Contains("iPhone 13 Pro", StringComparison.OrdinalIgnoreCase));
        product.Price.Should().BeGreaterThan(0m);
    }

    [When("I request products with pagination limit {int} and skip {int} selecting fields {string}")]
    public async Task WhenIRequestProductsWithPaginationAndSelect(int limit, int skip, string select)
    {
        state.LastResponse = await _client.GetPaginatedProductsAsync(limit, skip, select);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _paginatedResponse = await state.LastResponse.Content.ReadFromJsonAsync<RawProductsPaginatedResponse>();
        }
    }

    [Then("the response products array should contain exactly {int} product")]
    public void ThenResponseProductsArrayShouldContainExactlyNProducts(int expectedCount)
    {
        _paginatedResponse.Should().NotBeNull();
        _paginatedResponse!.Products.Should().HaveCount(expectedCount);
        _paginatedResponse.Products[0].ValueKind.Should().Be(JsonValueKind.Object);
    }

    [Then("that product should have a valid {string}, non-empty {string}, and positive {string}")]
    public void ThenThatProductShouldHaveIdTitleAndPrice(string idField, string titleField, string priceField)
    {
        var item = _paginatedResponse!.Products[0];
        item.GetProperty(idField).GetInt32().Should().BeGreaterThan(0);
        item.GetProperty(titleField).GetString().Should().NotBeNullOrWhiteSpace();
        item.GetProperty(priceField).GetDecimal().Should().BeGreaterThan(0m);
    }

    [Then("that product object should contain only the requested fields {string}, {string}, and {string}")]
    public void ThenThatProductObjectShouldContainOnlyRequestedFields(string f1, string f2, string f3)
    {
        var item = _paginatedResponse!.Products[0];
        var actualKeys = item.EnumerateObject().Select(prop => prop.Name).OrderBy(k => k).ToArray();
        var expectedKeys = new[] { f1, f2, f3 }.OrderBy(k => k).ToArray();
        actualKeys.Should().Equal(expectedKeys);
    }

    [Given("I prepare an update payload setting product title to {string}")]
    public void GivenIPrepareAnUpdatePayloadSettingProductTitle(string newTitle)
    {
        state.PendingProductUpdate = new UpdateProductTitleRequest(newTitle);
    }

    [When("I update product with id {int}")]
    public async Task WhenIUpdateProductWithId(int productId)
    {
        state.PendingProductUpdate.Should().NotBeNull();
        state.LastResponse = await _client.UpdateProductAsync(productId, state.PendingProductUpdate!);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _updatedProduct = await state.LastResponse.Content.ReadFromJsonAsync<ProductItem>();
        }
    }

    [Then("the updated product response {string} should be {int}")]
    public void ThenUpdatedProductResponseIdShouldBe(string fieldName, int expectedId)
    {
        fieldName.Should().Be("id");
        _updatedProduct.Should().NotBeNull();
        _updatedProduct!.Id.Should().Be(expectedId);
    }

    [Then("the updated product response {string} should be {string}")]
    public void ThenUpdatedProductResponseTitleShouldBe(string fieldName, string expectedTitle)
    {
        fieldName.Should().Be("title");
        _updatedProduct.Should().NotBeNull();
        _updatedProduct!.Title.Should().Be(expectedTitle);
    }

    public void Dispose() => _client.Dispose();
}
