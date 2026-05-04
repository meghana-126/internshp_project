Feature: Automated End-to-End Testing of an E-Commerce Website Using Playwright and ReqnRoll

  As a user of an e-commerce website
  I want to perform common shopping actions
  So that I can verify the website works correctly

  Background:
    Given the user opens the SauceDemo website

  @smoke @login
  Scenario: Verify valid user can login successfully
    When the user logs in with username "standard_user" and password "secret_sauce"
    Then the user should be redirected to the products page
    And the products page title should be "Products"

  @regression @login
  Scenario: Verify login fails with invalid credentials
    When the user logs in with username "invalid_user" and password "wrong_password"
    Then the login error message should be displayed

  @regression @login
  Scenario: Verify login fails with empty username and password
    When the user clicks on the login button without entering credentials
    Then the login error message should be displayed

  @regression @products
  Scenario: Verify products are displayed after login
    When the user logs in with username "standard_user" and password "secret_sauce"
    Then the products list should be visible
    And the product count should be greater than 0

  @regression @cart
  Scenario: Verify user can add a single product to cart
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    Then the cart badge should show "1"

  @regression @cart
  Scenario: Verify user can remove a product from cart
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user removes product "Sauce Labs Backpack" from the cart
    Then the cart badge should not be visible

  @regression @cart
  Scenario: Verify user can add multiple products to cart
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user adds product "Sauce Labs Bike Light" to the cart
    Then the cart badge should show "2"

  @regression @cart
  Scenario: Verify added product is displayed in cart page
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user opens the cart page
    Then product "Sauce Labs Backpack" should be visible in the cart

  @regression @checkout
  Scenario: Verify checkout form validation for empty details
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user opens the cart page
    And the user proceeds to checkout
    And the user clicks continue without entering checkout information
    Then the checkout error message should be displayed

  @smoke @checkout
  Scenario: Verify user can complete checkout successfully
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user opens the cart page
    And the user proceeds to checkout
    And the user enters checkout information with first name "John", last name "Doe", and postal code "12345"
    And the user continues to checkout overview
    And the user finishes the order
    Then the order confirmation message should be "Thank you for your order!"

  @regression @checkout
  Scenario: Verify checkout overview displays selected product
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user adds product "Sauce Labs Backpack" to the cart
    And the user opens the cart page
    And the user proceeds to checkout
    And the user enters checkout information with first name "John", last name "Doe", and postal code "12345"
    And the user continues to checkout overview
    Then product "Sauce Labs Backpack" should be visible in the checkout overview

  @regression @navigation
  Scenario: Verify user can logout successfully
    When the user logs in with username "standard_user" and password "secret_sauce"
    And the user logs out
    Then the user should be redirected to the login page

  @smoke @regression @completeflow

  Scenario: Complete user journey from login to checkout and logout
    Given the user opens the SauceDemo website
    When the user logs in with username "standard_user" and password "secret_sauce"
    Then the user should be redirected to the products page
    And the products page title should be "Products"
    And the products list should be visible
    And the product count should be greater than 0

    When the user sorts products by "Price (low to high)"
    Then the products should be sorted by price from low to high

    When the user opens product details for "Sauce Labs Onesie"
    Then the product details page should display product "Sauce Labs Onesie"

    When the user adds the current product to the cart from details page
    Then the cart badge should show "1"

    When the user goes back to the products page
    And the user adds product "Sauce Labs Backpack" to the cart
    Then the cart badge should show "2"

    When the user removes product "Sauce Labs Backpack" from the cart
    Then the cart badge should show "1"

    When the user opens the cart page
    Then product "Sauce Labs Onesie" should be visible in the cart

    When the user continues shopping from cart
    Then the user should be redirected to the products page

    When the user sorts products by "Name (Z to A)"
    Then the products should be sorted by name from Z to A

    When the user adds product "Test.allTheThings() T-Shirt (Red)" to the cart
    Then the cart badge should show "2"

    When the user opens the cart page
    Then product "Sauce Labs Onesie" should be visible in the cart
    And product "Test.allTheThings() T-Shirt (Red)" should be visible in the cart

    When the user proceeds to checkout
    And the user clicks continue without entering checkout information
    Then the checkout error message should be displayed

    When the user enters checkout information with first name "John", last name "Doe", and postal code "12345"
    And the user continues to checkout overview
    Then product "Sauce Labs Onesie" should be visible in the checkout overview
    And product "Test.allTheThings() T-Shirt (Red)" should be visible in the checkout overview
    And the checkout overview should display payment information
    And the checkout overview should display shipping information
    And the checkout overview should display total price

    When the user finishes the order
    Then the order confirmation message should be "Thank you for your order!"

    When the user returns back home after checkout
    Then the user should be redirected to the products page

    When the user logs out
    Then the user should be redirected to the login page