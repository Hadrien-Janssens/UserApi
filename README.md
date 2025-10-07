# User API

This is a simple REST API to manage users, built with ASP.NET 9, Entity Framework Core, and SQLite. This project was created as a solution to a technical test.

## Features

-   **CRUD Operations**: Full support for creating, reading, updating, and deleting users.
-   **Filtering**: The user list endpoint (`GET /api/Users`) supports filtering by `Firstname` and `Lastname`. The search is case-insensitive and matches if the term starts or ends with the provided value.
-   **Database Seeding**: The database can be easily populated with initial data using a command-line argument.
-   **Logging**: All important events are logged to the console and a rolling log file using Serilog.
-   **Unit Tests**: The project includes a comprehensive test suite for the API controller, ensuring reliability.

## Prerequisites

-   [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

## How to Run

1.  **Clone the repository**
    ```bash
    git clone <repository-url>
    cd UserApi
    ```

2.  **Restore dependencies**
    Navigate to the `UserApi` directory and run:
    ```bash
    dotnet restore
    ```

3.  **Build the project**
    ```bash
    dotnet build
    ```

4.  **(Optional) Seed the database**
    To populate the database with some sample users, run the following command from the `UserApi` directory:
    ```bash
    dotnet run -- --seed
    ```

5.  **Run the application**
    ```bash
    dotnet run
    ```
    The API will be available at `https://localhost:7199` (or another port specified in `launchSettings.json`).

## How to Run Tests

1.  Navigate to the test project directory:
    ```bash
    cd ../UserApi.Tests
    ```

2.  Run the tests:
    ```bash
    dotnet test
    ```

## API Endpoints

The base URL is `/api/Users`.

| Method | URL | Description |
| :--- | :--- | :--- |
| `GET` | `/` | Retrieves a list of all users. |
| `GET` | `?Firstname={name}&Lastname={name}` | Filters the user list by first name and/or last name. |
| `GET` | `/{id}` | Retrieves a specific user by their ID. |
| `POST` | `/` | Creates a new user. |
| `PUT` | `/{id}` | Updates an existing user. |
| `DELETE` | `/{id}` | Deletes a user. |

