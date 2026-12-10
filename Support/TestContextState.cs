using DummyJson.ApiTests.Models;

namespace DummyJson.ApiTests.Support;

public class TestContextState
{
    public string? AccessToken { get; set; }
    public HttpResponseMessage? LastResponse { get; set; }
    public string? LastRawBody { get; set; }
    public CreateUserRequest? PendingUserRequest { get; set; }
    public UpdateProductTitleRequest? PendingProductUpdate { get; set; }
    public AddCartRequest? PendingCartRequest { get; set; }
    public int TargetCartId { get; set; } = 1;
}
