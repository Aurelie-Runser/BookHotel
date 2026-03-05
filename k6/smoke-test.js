import http from 'k6/http';
import { check, sleep } from 'k6';
import { textSummary } from 'https://jslib.k6.io/k6-summary/0.0.2/index.js';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5005';

export const options = {
  vus: 2,
  duration: '30s',
  thresholds: {
    http_req_duration: ['p(95)<500'],
    http_req_failed: ['rate<0.01'],
  },
};

export default function () {
  const endpoints = [
    { name: 'health', url: `${BASE_URL}/health` },
    { name: 'rooms', url: `${BASE_URL}/room` },
    { name: 'room_detail', url: `${BASE_URL}/room/1` },
    { name: 'extras', url: `${BASE_URL}/extra` },
    { name: 'analyses', url: `${BASE_URL}/analyses/all?year=2026` },
  ];

  for (const endpoint of endpoints) {
    const res = http.get(endpoint.url, { tags: { name: endpoint.name } });

    check(res, {
      [`${endpoint.name} returns 200`]: (r) => r.status === 200,
      [`${endpoint.name} responds within 500ms`]: (r) => r.timings.duration < 500,
    });

    sleep(0.5);
  }
}

export function handleSummary(data) {
  const timestamp = new Date().toISOString().replace(/[:.]/g, '-');
  return {
    stdout: textSummary(data, { indent: ' ', enableColors: true }),
    [`./k6/results/smoke-test-${timestamp}.json`]: JSON.stringify(data, null, 2),
  };
}
