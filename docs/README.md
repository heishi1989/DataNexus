# DataNexus

## Cấu trúc
Xem `docs/` và thư mục `src/` theo kiến trúc Domain–Application–Infrastructure–Edge/Cloud.

## Chạy nhanh (dev)
1. Copy `config/appsettings.Template.json` → `config/appsettings.Development.json`, cập nhật connection string + JWT Key.
2. Chạy `docker-compose` (nếu dùng) trong `deploy/` (Postgres/Redis/…).
3. `dotnet build` → chạy `DataNexus.EdgeHost` hoặc `DataNexus.Edge.WebApi`.

## Migrations (EF Core)
Tại `src/DataNexus.Infrastructure`:
