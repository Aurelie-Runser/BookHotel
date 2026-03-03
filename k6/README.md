# k6 Load Testing

Load testing scripts for the BookHotel API using [k6](https://k6.io).

## Prerequisites

Install k6: https://k6.io/docs/get-started/installation/

```bash
# macOS
brew install k6

# Windows (chocolatey)
choco install k6

# Docker
docker pull grafana/k6
```

Ensure the API is running on `http://localhost:5005` (or set `BASE_URL`).

A test user must exist with credentials `test@test.com` / `Test1234!` (or override via `TEST_EMAIL` / `TEST_PASSWORD`).

## Test Scripts

| Script | Purpose | VUs | Duration |
|---|---|---|---|
| `smoke-test.js` | Verify endpoints work | 2 | 30s |
| `load-test.js` | Normal traffic simulation | up to 50 | ~8 min |
| `stress-test.js` | Find breaking points | up to 200 | ~10 min |
| `spike-test.js` | Sudden traffic spikes | up to 500 | ~2.5 min |

## Running Tests

Run from the `back/` directory so results save into `k6/results/`.

```bash
# Smoke test — run first to validate everything works
k6 run k6/smoke-test.js

# Load test — normal traffic patterns
k6 run k6/load-test.js

# Stress test — progressive overload
k6 run k6/stress-test.js

# Spike test — sudden burst
k6 run k6/spike-test.js
```

### Custom Base URL

```bash
k6 run -e BASE_URL=http://staging-api.example.com k6/smoke-test.js
```

### Custom Credentials

```bash
k6 run -e TEST_EMAIL=user@example.com -e TEST_PASSWORD=MyPass123! k6/load-test.js
```

### Docker

```bash
docker run --rm -i --network=host \
  -v $(pwd)/k6:/scripts \
  -v $(pwd)/k6/results:/scripts/results \
  grafana/k6 run /scripts/smoke-test.js
```

## Interpreting Results

### Key Metrics

| Metric | Description |
|---|---|
| `http_req_duration` | Total request time (includes DNS, TLS, transfer) |
| `http_req_failed` | Percentage of non-2xx responses |
| `http_reqs` | Total number of requests made |
| `vus` | Current number of virtual users |
| `iterations` | Completed test iterations |

### Thresholds

Each test defines pass/fail thresholds:

- **Smoke**: p95 < 500ms, error rate < 1%
- **Load**: p95 < 800ms, p99 < 1500ms, error rate < 5%
- **Stress**: p95 < 2000ms, error rate < 15%
- **Spike**: p95 < 5000ms, error rate < 20%

If a threshold is breached, k6 exits with a non-zero code — useful for CI/CD gating.

### JSON Reports

Each run saves a JSON report to `k6/results/` with a timestamped filename, e.g. `load-test-2026-03-01T10-30-00-000Z.json`.

## Rate Limiting

The API enforces rate limits:

- **Global**: 100 requests/minute
- **Auth endpoints** (`/user/login`, `/user`): 5 requests/minute
- **Booking creation** (`POST /booking`): 3 requests/hour

The load/stress tests include `sleep()` calls to stay within reasonable bounds during smoke and load tests. The stress and spike tests are designed to intentionally exceed limits to observe how the API degrades.

## Scenarios

The load and stress tests distribute traffic across three scenarios:

- **Browse Rooms (70%)**: GET /room → GET /extra → GET /room/{id}
- **Login + Profile (15%)**: POST /user/login → GET /user/profil
- **Create Booking (15%)**: POST /user/login → POST /booking → GET /booking/user

## CI/CD Integration

```bash
# Run smoke test as a gate — fails the pipeline if thresholds are breached
k6 run k6/smoke-test.js || exit 1
```
