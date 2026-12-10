@api @users
Feature: DummyJSON Users Filtering and Creation

  Background:
    Given the DummyJSON API base URL is configured

  @scenario-3
  Scenario: Verify and validate how many users have red hair
    When I filter users by "hair.color" equal to "Red"
    Then the response status code should be 200
    And the total count of users with red hair should match the returned users list count
    And every returned user should have hair color "Red"

  @scenario-4
  Scenario: Add a new user with full profile and address details
    Given I prepare a new user payload with:
      | Field      | Value          |
      | FirstName  | Clara          |
      | LastName   | Vance          |
      | Age        | 29             |
      | Gender     | female         |
      | HairColor  | Red            |
      | HairType   | Wavy           |
      | Address    | 742 Evergreen  |
      | City       | Reading        |
      | State      | Berkshire      |
      | StateCode  | BRK            |
      | PostalCode | RG1 7AA        |
      | Country    | United Kingdom |
      | Latitude   | 51.4543        |
      | Longitude  | -0.9781        |
    When I send a request to add the new user
    Then the response status code should be 200 or 201
    And the created user response should contain a generated "id"
    And the created user should match the submitted profile and full address attributes
