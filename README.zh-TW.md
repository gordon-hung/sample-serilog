# sample-serilog

[![GitHub Actions](https://github.com/gordon-hung/sample-serilog/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/sample-serilog/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://img.shields.io/badge/Ask-DeepWiki-blue)](https://deepwiki.com/gordon-hung/sample-serilog) [![codecov](https://codecov.io/github/gordon-hung/sample-serilog/graph/badge.svg)](https://codecov.io/github/gordon-hung/sample-serilog) [![Quality gate status](https://sonarcloud.io/api/project_badges/measure?project=gordon-hung_sample-serilog&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gordon-hung_sample-serilog) [![OSV-Scanner](https://github.com/gordon-hung/sample-serilog/actions/workflows/osv-scanner.yml/badge.svg)](https://github.com/gordon-hung/sample-serilog/actions/workflows/osv-scanner.yml)

[English](README.md) | **繁體中文**

## 目的與範圍

SampleSerilog 示範如何將 .NET 的結構化記錄函式庫 **Serilog** 整合到各種輸出與監控系統。每個範例應用程式示範一種不同的整合方式。

## 範例應用程式

| 專案 | Sink |
|---|---|
| `SampleSerilog.AppConsole` | 主控台（compact JSON 格式） |
| `SampleSerilog.AppSeq` | Seq（`Serilog.Sinks.Seq`） |
| `SampleSerilog.AppOpenTelemetry` | OpenTelemetry／OTLP（`Serilog.Sinks.OpenTelemetry`） |
| `SampleSerilog.AppGoogleChat` | Google Chat 警示（`Serilog.Sinks.GoogleChat`） |
| `SampleSerilog.WebApi` | 整合上述所有 sink，並加上 trace identifier enrichment |

各 `Program.cs` 保留完整的 Serilog 設定流程，sink 列在 `appsettings.json` 的 `Serilog:WriteTo`。所有應用程式相同的 Web API 基礎設定（controller、OpenAPI、Correlation ID、健康檢查與共用的 enricher）放在 `SampleSerilog.ServiceDefaults`。

每個應用程式都會加上 Correlation ID（`Serilog.Enrichers.CorrelationId`、`CustomCorrelationIdProvider`、`HandleCorrelationActionFilter`）與例外詳細資訊（`Serilog.Exceptions`）。

## 核心概念

1. **結構化記錄**：記錄帶有語意屬性，而非純文字。
2. **多個 Sink 目標**：將記錄資料送往不同輸出（主控台、檔案、專用系統）。
3. **Correlation ID 追蹤**：跨服務邊界保留請求脈絡。
4. **記錄擴充（Enrichment）**：為每筆記錄加上脈絡資訊。
5. **整合監控工具**：將記錄串接到監控與警示平台。

## Correlation ID

1. **請求追蹤**：在分散式系統中追蹤請求。
2. **記錄關聯**：以 ID 關聯不同服務的記錄。
3. **除錯**：每條請求鏈都有唯一識別碼，簡化問題排查。
4. **分散式追蹤**：整合 .NET `Activity` API，提升可觀測性。

當用戶端在請求中帶入 Correlation ID 時，系統會保留並傳遞該 ID；否則會自動產生新的 ID，確保每個請求在整個生命週期中都能被唯一識別。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download)，並依應用程式準備 Seq、OTLP collector 或 Google Chat webhook（可參考 [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)）。設定位於各專案的 `appsettings.json`。

```bash
dotnet build
dotnet test
dotnet run --project src/SampleSerilog.AppConsole
```

執行測試不需要上述服務：所有 sink 都改為輸出到主控台，並停用 Sentry。

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
