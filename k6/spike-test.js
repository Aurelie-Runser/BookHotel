import http from 'k6/http';
import { check, sleep } from 'k6';
import { textSummary } from 'https://jslib.k6.io/k6-summary/0.0.2/index.js';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5005';

export const options = {
  stages: [
    { duration: '30s', target: 1 },
    { duration: '10s', target: 500 },
    { duration: '1m', target: 500 },
    { duration: '10s', target: 1 },
    { duration: '30s', target: 1 },
  ],
  thresholds: {
    http_req_duration: ['p(95)<5000'],
    http_req_failed: ['rate<0.20'],
  },
};

export default function () {
  const healthRes = http.get(`${BASE_URL}/health`, { tags: { name: 'health' } });
  check(healthRes, {
    'health returns 200': (r) => r.status === 200,
    'health responds under 5s': (r) => r.timings.duration < 5000,
  });

  sleep(0.3);

  const roomsRes = http.get(`${BASE_URL}/room`, { tags: { name: 'list_rooms' } });
  check(roomsRes, {
    'rooms returns 200': (r) => r.status === 200,
    'rooms responds under 5s': (r) => r.timings.duration < 5000,
  });

  sleep(0.3);

  const roomDetailRes = http.get(`${BASE_URL}/room/1`, { tags: { name: 'room_detail' } });
  check(roomDetailRes, {
    'room detail returns 200': (r) => r.status === 200,
  });

  sleep(0.2);
}

export function handleSummary(data) {
  const timestamp = new Date().toISOString().replace(/[:.]/g, '-');
  return {
    stdout: textSummary(data, { indent: ' ', enableColors: true }),
    [`./k6/results/spike-test-${timestamp}.json`]: JSON.stringify(data, null, 2),
  };
}
