@api @auth
Feature: DummyJSON Authentication and Current User Profile

  Background:
    Given the DummyJSON API base URL is configured

  @scenario-1
  Scenario: Authenticate user and store the access token
    When I send a login request with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And the response should contain a non-empty access token
    And the access token should be stored in the test context

  @scenario-2
  Scenario: Validate Id, first name, and last name of the current authenticated user
    Given I have an authenticated access token for username "emilys" and password "emilyspass"
    When I request the current authenticated user profile using the stored access token
    Then the response status code should be 200
    And the authenticated user "id" should be a positive integer
    And the authenticated user "firstName" should be "Emily"
    And the authenticated user "lastName" should be "Johnson"
