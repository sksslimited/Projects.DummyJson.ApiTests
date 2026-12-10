@api @cart
Feature: DummyJSON Cart Creation and Deletion

  Background:
    Given the DummyJSON API base URL is configured

  @scenario-8
  Scenario: Add 5 products to a cart and validate the total discounted percentage
    Given I prepare a cart for user id 1 with 5 products:
      | ProductId | Quantity |
      | 1         | 1        |
      | 2         | 2        |
      | 3         | 1        |
      | 4         | 1        |
      | 5         | 2        |
    When I add the products to a new cart
    Then the response status code should be 200 or 201
    And the cart should contain 5 products
    And the cart total discounted percentage calculated from line items should match the expected total discounted percentage

  @scenario-9
  Scenario: Delete an existing cart
    Given I target an existing cart with id 1
    When I send a delete request for cart id 1
    Then the response status code should be 200
    And the deleted cart response should confirm "isDeleted" is true
    And the deleted cart response should contain a non-empty "deletedOn" timestamp
