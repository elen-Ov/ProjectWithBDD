Feature: Login
  As a user
  I want to log in with valid or invalid credentials
  So that I can access the products page or see appropriate error messages

  @qa @owner:ElenaOv @suite:Login
  Scenario: Login with valid data
    Given I am on the login page
    When I login with standard user
    Then I should see the products label on the page

  @regression @trivial
  Scenario Outline: Login with invalid credentials
    Given I am on the login page
    When I enter username <username> and password <password>
    And I click the login button
    Then I should see the error message: "Epic sadface: Username and password do not match any user in this service"

    Examples:
      | username                  | password                  |
      | STANDARD_USER             | SECRET_SAUCE              |
      | ~!@#$%^&*()_+={}[]\|<>?// | ~!@#$%^&*()_+={}[]\|<>?// |
      | " "                       | " "                       |
    
    