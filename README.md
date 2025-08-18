
# Nextens Advice Challenge — .NET 8 + Angular 17

This solution reads the provided JSON blobs (one per client/year) and produces a report per **client** using the indicators from the assignment:

- **Wealth Tax indicator** — latest year's TotalCapital > €200,000
- **Real estate value growth** — latest year's property value at least **+15%** versus any of the prior **3** years

Only clients with at least one triggered indicator are shown. Results are ordered by relevance (wealth tax first by total capital; then income volatility by max % change; then real estate growth by max % gain).

## How to run

### 1) Backend
```bash
cd Backend
dotnet restore
dotnet run
```
Swagger: http://localhost:5000/swagger


The Angular dev server proxies `/api` calls to the backend (`http://localhost:5000`).

## Notes & Assumptions
- The backend reads **all** `*.json` files under `Backend/Data`.
- The data is treated as-is; malformed files are skipped.
- Percentages are displayed as absolute values when relevant (e.g., volatility is |Δ|/previous).
- Code is structured for extensibility (indicators are encapsulated in the service and models).
- The code is divided into two, front and back, to allow separate development without independence and to facilitate parallel development or future updating of the code without independence between projects.
