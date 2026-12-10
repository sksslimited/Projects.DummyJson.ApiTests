@api @products
Feature: DummyJSON Products Lookup, Pagination, and Update

  Background:
    Given the DummyJSON API base URL is configured

  @scenario-5
  Scenario: Verify and validate the price of iPhone 13 Pro
    When I search for products matching "iPhone 13 Pro"
    Then the response status code should be 200
    And the search results should contain a product with title "iPhone 13 Pro"
    And that product should have a valid positive price

  @scenario-6
  Scenario: Retrieve the 15th product using pagination and validate sole response product
    When I request products with pagination limit 1 and skip 14 selecting fields "id,title,price"
    Then the response status code should be 200
    And the response products array should contain exactly 1 product
    And that product should have a valid "id", non-empty "title", and positive "price"
    And that product object should contain only the requested fields "id", "title", and "price"

  @scenario-7
  Scenario: Update the title of product Id 121 and validate the response
    Given I prepare an update payload setting product title to "Updated Product Title 121"
    When I update product with id 121
    Then the response status code should be 200
    And the updated product response "id" should be 121
    And the updated product response "title" should be "Updated Product Title 121"
