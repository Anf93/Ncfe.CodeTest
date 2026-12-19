# Coding Assessment: Refactoring and Technical Improvements

## 1. AI Usage

AI assistance was used to support the development and testing process in the following areas:

- **Test Project Setup:** Assisted with creating and configuring a dedicated test project for the existing library.

- **Mocking the Data Access Layer:** Assisted with implementing a mocked version of the underlying data access layer. The purpose of the tests was to validate the behaviour of the `GetLearner` method rather than the data retrieval process itself.

- **Introducing Interfaces for Testability:** To enable effective mocking, interfaces were introduced for the relevant data access components. This allowed dependencies to be isolated during testing without altering the existing method signatures or their expected inputs and outputs.

- **Documentation:** AI was used to review and improve the clarity, structure and professionalism of this README.

## 2. Refactoring and Application of SOLID Principles

The primary objective of the refactoring was to improve code maintainability, testability and performance while preserving existing functionality.

### Preserving Existing Behaviour

The `GetLearner` method was refactored without changing its intended behaviour or public method signature.

Unit tests were created before making modifications to establish a baseline of expected behaviour. These tests helped ensure that the refactoring did not introduce unintended changes.


### Optimising Failover Checks

The original implementation performed a check for whether failover mode was enabled within a process that could execute up to 100 times.

This introduced unnecessary execution overhead when failover mode was disabled.

To improve efficiency, the check was repositioned to avoid repeated evaluations when failover functionality was not required.

### Separation of Concerns: Failover Service

The original `GetLearner` method contained logic responsible for handling failover operations.

Following the **Single Responsibility Principle (SRP)**, this functionality was extracted into a dedicated failover service.

This change ensures that:

- The `GetLearner` method remains focused on retrieving learner information.
- Failover functionality is managed independently.
- The code is easier to maintain, test and extend.
- Changes to failover behaviour can be made without unnecessarily modifying the learner retrieval logic.

This approach provides a clearer separation of responsibilities and improves the overall structure of the implementation.

## 3. Further Improvements Within Scope

Given additional development time, I would consider the following improvements.

### Improving Failover State Management

Introduce a mechanism to track whether the application is currently operating in failover mode.

Rather than repeatedly checking the failover condition, the application could maintain a failover state and periodically reassess whether normal operation can resume.

For example:

- Introduce a flag indicating whether failover mode is active.
- Avoid unnecessary repeated checks while the application remains in failover mode.
- Implement a configurable recheck interval, initially set to approximately one minute.
- Re-evaluate the availability of the primary data source before returning to normal operation.

This would help reduce redundant operations while maintaining the ability to recover from failover conditions.


## 4. Improvements Outside the Current Scope

While the assessment focused on the existing implementation, I identified several opportunities to improve the wider application architecture.

### Introducing Interfaces and Dependency Injection

Further abstraction of the service and data access layers through interfaces would improve flexibility and testability.

This would enable:

- **Dependency Injection:** Allowing implementations to be supplied through dependency injection rather than directly instantiated.
- **Improved Unit Testing:** Making it easier to substitute real dependencies with mocks or test implementations.
- **Loose Coupling:** Reducing dependencies between components and their concrete implementations.
- **Maintainability:** Allowing individual components to be modified or replaced with minimal impact on the wider application.

These changes would further support SOLID principles, particularly the Dependency Inversion Principle (DIP).

### Improving Project Structure

A clearer folder and project structure would help establish boundaries between the application's responsibilities.

I would recommend separating components into logical areas, including:

- **Entities:** Domain models and core business objects.
- **Contracts:** Interfaces and abstractions defining component interactions.
- **Services:** Application logic and service implementations.
- **Data Access:** Components responsible for interacting with underlying data sources.
- **Tests:** Unit tests organised around the components and behaviours being validated.


