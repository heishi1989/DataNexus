# DataNexus

Nền tảng Edge/Cloud cho ingest & xử lý dữ liệu thiết bị (CSV, REST, MQTT, gRPC…), kiến trúc theo mô hình **Domain – Application – Infrastructure – Edge/Cloud**. Hướng đến khả năng mở rộng bằng **Plugin Drivers** và quan sát được (OTEL, Serilog, Prometheus/Grafana).

---

## 🗂️ Cấu trúc solution

DataNexus/
├─ src/
│ ├─ DataNexus.Domain/ # Entities, ValueObjects, Domain Events, Interfaces
│ ├─ DataNexus.Application/ # Use cases, DTOs, Mediators, Validation
│ ├─ DataNexus.Infrastructure/ # EF Core/Timescale, Redis, MQTT, OTEL, Serilog, Drivers loader
│ │ ├─ Persistence/
│ │ ├─ Messaging/
│ │ ├─ Observability/
│ │ └─ Plugins/ # AssemblyLoadContext + plugin runtime
│ ├─ DataNexus.EdgeHost/ # Worker Service (Windows Service / Docker)
│ ├─ DataNexus.Edge.WebApi/ # Admin API (config, health, metrics, drivers mgmt) + Swagger
│ ├─ DataNexus.Cloud.Api/ # Cloud ingest/query API (ASP.NET Core)
│ ├─ DataNexus.Cloud.Grpc/ # gRPC contracts + server (ingest stream, duplex command)
│ ├─ DataNexus.Shared/ # Contracts chung: DTOs, Result, Errors, Abstractions
│ └─ Drivers/ # Plugins (project riêng build ra DLL)
│ ├─ Driver.Abstractions/
│ ├─ Driver.ModbusTcp/
│ ├─ Driver.OpcUa/
│ ├─ Driver.Mqtt/
│ ├─ Driver.HttpRest/
│ └─ Driver.Custom.ReverseLab/
├─ tests/
│ ├─ DataNexus.UnitTests/
│ ├─ DataNexus.IntegrationTests/
│ └─ DataNexus.E2E/
├─ deploy/
│ ├─ docker-compose.yml # Postgres+Timescale, Redis, Mosquitto, MinIO, Prometheus, Grafana
│ ├─ grafana/ # Dashboards JSON
│ ├─ prometheus/ # prometheus.yml
│ └─ k8s/ # manifests (optional)
├─ config/
│ ├─ appsettings.Template.json # MẪU cấu hình (không chứa secret)
│ ├─ appsettings.Development.json # (local - KHÔNG commit)
│ ├─ edgedev.devices.yaml # danh mục devices + mapping (ví dụ)
│ └─ drivers/ # nơi thả .dll plugin (runtime)
├─ docs/
│ ├─ BRD.md
│ ├─ ADRs/
│ ├─ PROTOCOLS.md
│ ├─ DRIVERS.md
│ ├─ REVERSE-LAB.md
│ └─ DEMO-SCRIPTS.md
└─ DataNexus.sln


---

## 🚀 Chạy nhanh (Dev Quickstart)

1) **Copy cấu hình mẫu**:
- Sao chép `config/appsettings.Template.json` → `config/appsettings.Development.json`
- Cập nhật:
  ```json
  {
    "ConnectionStrings": {
      "Default": "Server=.\\SQLEXPRESS;Database=DataNexus;Trusted_Connection=True;TrustServerCertificate=True"
    },
    "Jwt": {
      "Key": "CHANGE_ME_MIN_32_BYTES",
      "Issuer": "DataNexus.Edge",
      "Audience": "DataNexus.Client",
      "AccessTokenMinutes": 120
    }
  }
