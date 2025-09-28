Feature: Google search from Excel by TC
  As a tester
  I want to read search text from Excel by TC column

  Scenario Outline: Search with text mapped by TC from Excel-<Description>
    Given I load Excel "tests/e2e-ui/Features/Google/testdata.xlsx"
    And I take the search text for "<TC>" from sheet "Sheet1"
    When I search on Google with that text
    Then the search box should contain that text

    Examples:
      | TC  | Description |
      | 1 | Test case 1 |


  Scenario: Search by string from DB
    Given I get a string from database
    When I search on Google
    Then the search box should contain that string
