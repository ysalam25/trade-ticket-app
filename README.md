# Trade Ticket & Watchlist

A small brokerage-style app: browse stocks, keep a watchlist, and place buy/sell orders that check cash and share balances. Repeated submits are made safe with idempotency keys.

**Status:** in progress.

## Stack
- **Backend:** C#, ASP.NET Core Web API (controllers), Entity Framework Core, SQLite, Swagger
- **Frontend:** Angular, TypeScript (coming soon)
- **Tests:** xUnit (coming soon)

## Run the API
```bash
cd TradeTicket.Api
dotnet run
```
Then open `http://localhost:<port>/swagger`.
