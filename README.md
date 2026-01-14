# API Login using C# and JWT

## Running Locally

To run the application directly on your machine:

Database: Ensure SQL Server is running and import the .bacpac file located in the DB folder.

Execution:

```
dotnet run
```

[API Documentation](http://localhost:5299/swagger/index.html)

Default Test Credentials:

Username: teste

Email: teste@email

## Password: 1234

## Running with Docker

To run the entire environment (API + Database) using containers:

Update Configuration: In appsettings.json, change the connection string to point to the Docker service name (usually sqlserver):

```
"DefaultConnection": "Server=sqlserver;Database=Users;User Id=sa;Password=Teste123!;TrustServerCertificate=True;"
```

Launch:

```
docker compose up -d --build
```

[API Documentation](http://localhost:5000/swagger/index.html)

Note: Make sure Docker Desktop is installed and running. The --build flag ensures your latest code changes are included in the container.
