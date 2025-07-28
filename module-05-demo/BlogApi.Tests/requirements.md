# Blog App Requirements

## Create Blog Features

```gherkin
Feature: Create blog
  As an API client
  I want to create a new blog entry
  So that I can retrieve it later during the application's lifetime

  Scenario: Successfully create a blog
    Given I have a valid blog title and body
    When I send a POST request to /blogs with the blog data
    Then the response status should be 201 Created
    And the response body should include the new blog's ID
    And the blog should be retrievable by that ID while the app is running
```

## Retrieve Blog Features

```gherkin
Feature: Get blog by ID
  As an API client
  I want to retrieve a blog post by its ID
  So that I can view its contents while the app is running

  Scenario: Successfully retrieve an existing blog
    Given a blog post exists with ID 1
    When I send a GET request to /blogs/1
    Then the response status should be 200 OK
    And the response body should contain the blog's title and body

  Scenario: Attempt to retrieve a non-existent blog
    Given no blog exists with ID 999
    When I send a GET request to /blogs/999
    Then the response status should be 404 Not Found
    And the response body should contain an appropriate error message
```
