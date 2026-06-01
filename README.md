# Currency Exchange Office System

## Course
Network Application Development

## Project Title
Currency Exchange Office System

## Author
Mustafa Kemal Eryilmaz

## Student ID
39001

## Project Description
A web-based currency exchange office simulation built with ASP.NET Core Web API and a browser client. The system connects to the National Bank of Poland (NBP) public API to retrieve real-time exchange rates. Users can register an account, top up a virtual PLN balance, buy and sell foreign currencies, view current and historical exchange rates, and track their full transaction history. All data is persisted in a SQL Server database.

## How to Run

### Requirements
- .NET 10 SDK — https://dotnet.microsoft.com/download
- Docker Desktop — https://www.docker.com/products/docker-desktop

### Step 1 — Start the Database
Open Terminal and run:
```
docker run -e ACCEPT_EULA=Y -e SA_PASSWORD=YourPass123x -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```
If the container already exists, just start it:
```
docker start sqlserver
```

### Step 2 — Run the API
```
cd ExchangeAPI
dotnet restore
dotnet run
```
The API will start at: http://localhost:5000
Swagger documentation: http://localhost:5000/swagger

### Step 3 — Open the Client
Open `ExchangeWeb/index.html` in your browser (double-click the file).

## API Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/rates | All current exchange rates |
| GET | /api/rates/{code} | Single currency rate |
| GET | /api/rates/{code}/history | Historical rates |
| POST | /api/users/register | Register a new user |
| POST | /api/users/login | Login |
| GET | /api/users/{id}/balance | Get account balance |
| POST | /api/users/{id}/topup | Top up PLN balance |
| POST | /api/transactions/buy | Buy foreign currency |
| POST | /api/transactions/sell | Sell foreign currency |
| GET | /api/transactions | Transaction history |

## Project Structure
```
CurrencyExchangeMac/
├── ExchangeAPI/               ← ASP.NET Core Web API
│   ├── Controllers/           ← RatesController, UsersController, TransactionsController
│   ├── Data/                  ← Entity Framework DbContext and models
│   ├── Models/                ← DTOs and request/response models
│   ├── Services/              ← NBP API integration
│   ├── Program.cs             ← App entry point and configuration
│   └── appsettings.json       ← Database connection string
└── ExchangeWeb/
    ├── index.html             ← Browser client UI
    └── style.css              ← Stylesheet
```