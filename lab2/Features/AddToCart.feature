Feature: Add products to cart on SauceDemo

  Scenario: Logged-in user adds an item to the cart
    Given the user is on the SauceDemo login page
    When the user logs in with username "performance_glitch_user" and password "secret_sauce"
    And the user adds a product to the cart
    Then the cart should contain 1 item
