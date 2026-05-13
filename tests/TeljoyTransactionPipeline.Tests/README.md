# Teljoy Transaction Processing Pipeline

## Overview

This solution is a .NET 8 Azure Functions application that implements a simplified event-driven transaction processing pipeline.

Transactions are accepted through an HTTP endpoint, validated, placed onto an Azure Storage Queue, processed by a queue-triggered function, enriched by converting the amount to ZAR, and saved into Azure Table Storage.

## Technologies Used

- .NET 8
- Azure Functions v4 isolated worker
- Azure Storage Queues
- Azure Table Storage
- Azurite
- xUnit
- Moq
- FluentAssertions

## How to Run Locally

### Start Azurite

```bash
azurite
```

### Run the Function App

```bash
cd src/TeljoyTransactionPipeline.Functions
func start
```

### Test the Endpoint

POST request:

```http
POST http://localhost:7071/api/IngestTransaction
Content-Type: application/json
```

Sample body:

```json
{
  "transactionId": "22222222-2222-2222-2222-222222222222",
  "amount": 100,
  "currency": "USD",
  "merchantId": "MERCHANT-001",
  "timestamp": "2026-05-13T10:00:00Z"
}
```

## Running Tests

```bash
dotnet test
```

## Assumptions

- Currency conversion uses fixed mock rates.
- Supported currencies are USD, EUR, GBP and ZAR.
- transactionId is used for idempotent upserts.
- Azurite is used for local development.

## Improvements With More Time

- Real exchange rate integration
- Swagger/OpenAPI
- Integration tests
- Better retry handling
- Poison queue monitoring
- Authentication/authorization