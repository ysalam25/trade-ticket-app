# Trade Ticket

A small brokerage-style trading app. Browse stocks, place buy and sell orders that are checked against your cash and share balances, and see your portfolio with market value and profit/loss.

The focus is **correctness**: orders are all-or-nothing, money is exact to the cent, and a retried or double-clicked order never executes twice.

## Features
- **Stock list** loaded from the API
- **Trade ticket** (buy/sell) with client-side validation, a disabled Submit button while sending, and clear error messages
- **Order rules on the server:** quantity must be positive, the symbol must exist, buys need enough cash, and sells need enough shares
- **Idempotency keys:** every order carries an `Idempotency-Key` header. If the same key arrives again (a retry after a timeout, or a double-click), the API returns the original order instead of trading again. A unique database index backs this up.
- **Portfolio:** cash, holdings, weighted average cost, market value, P/L per holding (green/red) and total value

## Stack
| Layer | Tech |
|---|---|
| Frontend | Angular 22, TypeScript, Reactive Forms, signals, HttpClient |
| Backend | C#, ASP.NET Core Web API (.NET 11, controllers), Swagger UI |
| Data | Entity Framework Core, SQLite, code-first migrations |
| Tests | xUnit with in-memory SQLite |

## Project layout
```
TradeTicket.Api/     ASP.NET Core Web API (controllers, OrderService, EF Core models, migrations)
TradeTicket.Tests/   xUnit tests for the order rules
trade-ticket-ui/     Angular front end
```

## API
| Method | Path | Description | Responses |
|---|---|---|---|
| GET | `/api/stocks` | All stocks with prices | 200 |
| GET | `/api/stocks/{id}` | One stock | 200, 404 |
| POST | `/api/orders` | Place an order. Body `{ symbol, side, quantity }`, header `Idempotency-Key` | 201 created, 400 invalid input, 409 insufficient cash or shares |
| GET | `/api/orders` | Order history, newest first | 200 |
| GET | `/api/portfolio` | Cash, holdings with P/L, total value | 200, 404 |

## Run it locally
Requirements: .NET SDK 11, Node 22+, Angular CLI.

**API** (http://localhost:5098, Swagger at `/swagger`):
```bash
cd TradeTicket.Api
dotnet tool install --global dotnet-ef   # first time only
dotnet ef database update                # creates tradeticket.db with seed data
dotnet run
```

**Angular app** (http://localhost:4200):
```bash
cd trade-ticket-ui
npm install
ng serve
```

**Tests:**
```bash
dotnet test TradeTicket.Tests
```

## Design decisions
- **`decimal` for money.** `double` is binary floating point and can't represent values like 0.10 exactly. Prices, cash and P/L all use `decimal`.
- **One transaction per order.** The cash update, holding update and new order are saved with a single `SaveChangesAsync()` call, so EF Core writes them in one database transaction. If anything fails, nothing is saved.
- **Business rules live in `OrderService`, not the controller.** The controller maps results to HTTP: `ArgumentException` becomes 400, and `InvalidOperationException` (valid request, but the rules say no) becomes 409. The service can be unit tested without HTTP.
- **Idempotency, client and server.** The Angular app creates a key with `crypto.randomUUID()` per order attempt. It keeps the same key when retrying after an error, and makes a new one after a success. The server checks the key first, before any other rule, so a retry always gets the original result.
- **The order stores its execution price.** Stock prices move, but an order is a historical record of what the trade actually cost.
- **The portfolio uses DTOs.** Market value and P/L are calculated in C# and returned as DTOs instead of exposing database entities. (SQLite has no native decimal type, so EF Core stores decimals as TEXT; the math is done in memory.)
- **CORS** allows only the Angular dev origin (`http://localhost:4200`), with headers allowed so the `Idempotency-Key` header passes the browser's preflight check.

## Tests
`TradeTicket.Tests` runs each test against a fresh in-memory SQLite database built from the same EF Core model and seed data as the app:
- Buying without enough cash throws, and nothing is saved
- Selling shares you don't own throws
- Sending the same idempotency key twice creates one order and charges once

## Limitations and next steps
- A single seeded account with no authentication. Next: user login, with the account taken from the user's claims.
- Prices are seed data. Next: live quotes from a market-data API, falling back to cached prices when the API is rate-limited or down.
- SQLite for zero setup. For production, SQL Server with `decimal(18,2)` columns; only the EF Core provider line changes.
- More tests: a concurrency test (parallel sells of the same shares) and controller-level integration tests.
- Watchlist feature.
