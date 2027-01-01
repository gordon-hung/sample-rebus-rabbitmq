# sample-rebus-rabbitmq

[![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-rebus-rabbitmq) [![codecov](https://codecov.io/gh/gordon-hung/sample-rebus-rabbitmq/graph/badge.svg)](https://codecov.io/gh/gordon-hung/sample-rebus-rabbitmq) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-rebus-rabbitmq&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-rebus-rabbitmq) [![OSV-Scanner](https://github.com/gordon-hung/sample-rebus-rabbitmq/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-rebus-rabbitmq/actions/workflows/osv-scanner.yml)

[English](README.md) | **繁體中文**

採用 **領域驅動設計（DDD）** 的通知服務：以 SQLite（EF Core）儲存通知，並透過 **[Rebus](https://github.com/rebus-org/Rebus)** 經由 **RabbitMQ** 傳送領域事件。

## 訊息傳遞

`Program.cs` 註冊三個具名的 Rebus bus，`RebusEventBus` 透過 `IBusRegistry` 依 key 選擇：

| Bus key | 輸入佇列 | 用途 |
|---|---|---|
| `notification_service_bus` | `notification_service` | `Publish` `NotificationSentEvent` |
| `notification_bus` | `notification_queue` | `Send` `NotificationSentEvent` |
| `urgent_notification_bus` | `urgent_notification_queue` | `Send` `UrgentNotificationEvent` |

基礎設施層的處理器（`NotificationSentEventHandler`、`NotificationSentHandler`、`UrgentNotificationEventHandler`）實作 `IHandleMessages<T>`，並以 `AutoRegisterHandlersFromAssemblyOf` 註冊。

## 端點

| 方法 | 路徑 | 說明 |
|---|---|---|
| `POST` | `/api/Notification/notification` | 儲存通知並 send／publish `NotificationSentEvent` |
| `POST` | `/api/Notification/urgent-notification` | 儲存緊急通知並 send `UrgentNotificationEvent` |
| `GET` | `/api/Notification/{id}` | 取得通知（找不到回傳 404） |

Swagger UI：`/swagger`（Development 環境）。

## 專案結構

| 專案 | 分層 |
|---|---|
| `SampleRebusRabbitMQ.Domain` | `Notification` 實體、領域事件、`INotificationRepository`，不依賴外部套件 |
| `SampleRebusRabbitMQ.Application` | `INotificationService`／`NotificationService`、DTO |
| `SampleRebusRabbitMQ.Infrastructure` | `NotificationDbContext`、持久化實體、repository、`SqlUnitOfWork`、`RebusEventBus`、訊息處理器 |
| `SampleRebusRabbitMQ.SharedKernel` | `IDomainEvent`、`IEventBus`、`IGuidGenerator`、`ISqlUnitOfWork` |
| `SampleRebusRabbitMQ.WebApi` | `NotificationController`、`Program.cs` |
| `tests/*` | `DomainTests`、`ApplicationTests`、`WebApiTests`（xUnit + NSubstitute），不需要 RabbitMQ 伺服器 |

相依方向由外向內：WebApi → Application → Domain。Domain 層不得引用 Infrastructure。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與位於 `localhost:5672` 的 RabbitMQ（`guest`／`guest`）。SQLite 檔案 `notification.db` 會在啟動時建立（`EnsureCreated`）。

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:management
dotnet build
dotnet test
dotnet run --project src/SampleRebusRabbitMQ.WebApi
```

## 給 AI agent

架構規則、測試規則與指令請見 [AGENTS.md](AGENTS.md)。
