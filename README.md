# DummyJSON API Test Automation

A C# API test suite for the public [DummyJSON API](https://dummyjson.com), using .NET 8, Reqnroll/Gherkin, xUnit.net v3, `HttpClient`, and FluentAssertions.

## Prerequisites

- .NET 8 SDK
- Network access to `https://dummyjson.com`

## Run the tests

From the repository root, run:

```powershell
dotnet test .\DummyJson.ApiTests\DummyJson.ApiTests.csproj
```

To open the solution in Visual Studio, open `DummyJson.ApiTests\DummyJson.ApiTests.slnx`, build the solution, then run tests from Test Explorer. NuGet dependencies restore during the first build or test run.

## Scenarios

The Gherkin specifications are in `DummyJson.ApiTests\Features`. C# step implementations are in `DummyJson.ApiTests\StepDefinitions`.

| Feature | Coverage |
| --- | --- |
| Authentication | Login, access-token storage, and current-user profile |
| Users | Filter by hair color and create a user with profile/address details |
| Products | Search, pagination with selected fields, and update a product title |
| Cart | Create a cart and validate its discounted total; delete a cart |

## Project structure

- `DummyJson.ApiTests\Clients` — API HTTP client
- `DummyJson.ApiTests\Models` — request and response models
- `DummyJson.ApiTests\Support` — shared scenario state
- `DummyJson.ApiTests\Features` — Gherkin feature files (the `.feature.cs` files are generated)
- `DummyJson.ApiTests\StepDefinitions` — bindings connecting Gherkin steps to API calls and assertions

## Notes

The tests call the live public API; they are not isolated or mocked and require network access. DummyJSON simulates write operations rather than persisting changes, so create/update/delete scenarios validate the returned response and do not expect changes to persist between requests.

## AI Usage Disclaimer
AI assistance was used to generate Gherkin scenarios, C# models, step definitions, solution/project files, and documentation.
