using System.Net.Http.Json;
using DummyJson.ApiTests.Clients;
using DummyJson.ApiTests.Models;
using DummyJson.ApiTests.Support;
using FluentAssertions;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CartSteps(TestContextState state) : IDisposable
{
    private readonly DummyJsonApiClient _client = new();
    private CartResponse? _cartResponse;

    [Given("I prepare a cart for user id {int} with {int} products:")]
    public void GivenIPrepareACartWithProducts(int userId, int expectedCount, Table table)
    {
        table.Rows.Should().HaveCount(expectedCount);
        var items = table.Rows.Select(row => new CartLineItemRequest(
            int.Parse(row["ProductId"]),
            int.Parse(row["Quantity"]))).ToList();

        state.PendingCartRequest = new AddCartRequest(userId, items);
    }

    [When("I add the products to a new cart")]
    public async Task WhenIAddTheProductsToANewCart()
    {
        state.PendingCartRequest.Should().NotBeNull();
        state.LastResponse = await _client.AddCartAsync(state.PendingCartRequest!);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _cartResponse = await state.LastResponse.Content.ReadFromJsonAsync<CartResponse>();
        }
    }

    [Then("the response status code should be {int} or {int}")]
    public void ThenTheResponseStatusCodeShouldBeOneOf(int codeA, int codeB)
    {
        state.LastResponse.Should().NotBeNull();
        ((int)state.LastResponse!.StatusCode).Should().BeOneOf(codeA, codeB);
    }

    [Then("the cart should contain {int} products")]
    public void ThenTheCartShouldContainProducts(int expectedCount)
    {
        _cartResponse.Should().NotBeNull();
        _cartResponse!.Products.Should().HaveCount(expectedCount);
        _cartResponse.TotalProducts.Should().Be(expectedCount);
    }

    [Then("the cart total discounted percentage calculated from line items should match the expected total discounted percentage")]
    public void ThenTheCartTotalDiscountedPercentageShouldMatch()
    {
        _cartResponse.Should().NotBeNull();
        _cartResponse!.Total.Should().BeGreaterThan(0m);

        var totalDiscountPercentage =
            ((_cartResponse.Total - _cartResponse.DiscountedTotal) / _cartResponse.Total) * 100m;

        var averageLineItemDiscount =
            _cartResponse.Products.Average(p => p.DiscountPercentage);

        var isWithinTolerance = Math.Abs(totalDiscountPercentage - averageLineItemDiscount) <= 2.0m;
        isWithinTolerance.Should().BeTrue(
            $"calculated cart discount percentage ({totalDiscountPercentage:F2}%) should align with product discount percentages (avg {averageLineItemDiscount:F2}%)");
    }

    [Given("I target an existing cart with id {int}")]
    public void GivenITargetAnExistingCartWithId(int cartId) => state.TargetCartId = cartId;

    [When("I send a delete request for cart id {int}")]
    public async Task WhenISendADeleteRequestForCartId(int cartId)
    {
        state.TargetCartId = cartId;
        state.LastResponse = await _client.DeleteCartAsync(cartId);
        state.LastRawBody = await state.LastResponse.Content.ReadAsStringAsync();
        if (state.LastResponse.IsSuccessStatusCode)
        {
            _cartResponse = await state.LastResponse.Content.ReadFromJsonAsync<CartResponse>();
        }
    }

    [Then("the deleted cart response should confirm {string} is true")]
    public void ThenTheDeletedCartResponseShouldConfirmIsDeletedIsTrue(string field)
    {
        field.Should().Be("isDeleted");
        _cartResponse.Should().NotBeNull();
        _cartResponse!.IsDeleted.Should().BeTrue();
    }

    [Then("the deleted cart response should contain a non-empty {string} timestamp")]
    public void ThenTheDeletedCartResponseShouldContainNonEmptyTimestamp(string field)
    {
        field.Should().Be("deletedOn");
        _cartResponse.Should().NotBeNull();
        _cartResponse!.DeletedOn.Should().NotBeNullOrWhiteSpace();
    }

    public void Dispose() => _client.Dispose();
}
