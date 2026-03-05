import http from 'k6/http';
import { check, sleep, group } from 'k6';
import { Counter, Rate, Trend } from 'k6/metrics';
import { textSummary } from 'https://jslib.k6.io/k6-summary/0.0.2/index.js';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5005';
const TEST_EMAIL = __ENV.TEST_EMAIL || 'test@test.com';
const TEST_PASSWORD = __ENV.TEST_PASSWORD || 'Test1234!';

const loginDuration = new Trend('login_duration');
const bookingErrors = new Counter('booking_errors');
const bookingSuccess = new Rate('booking_success_rate');

export const options = {
  stages: [
    { duration: '2m', target: 10 },
    { duration: '2m', target: 50 },
    { duration: '2m', target: 100 },
    { duration: '2m', target: 200 },
    { duration: '2m', target: 0 },
  ],
  thresholds: {
    http_req_duration: ['p(95)<2000'],
    http_req_failed: ['rate<0.15'],
  },
};

function login() {
  const payload = JSON.stringify({
    userEmail: TEST_EMAIL,
    userPassword: TEST_PASSWORD,
  });

  const params = { headers: { 'Content-Type': 'application/json' } };
  const res = http.post(`${BASE_URL}/user/login`, payload, params);

  loginDuration.add(res.timings.duration);

  const success = check(res, {
    'login returns 200': (r) => r.status === 200,
    'login returns token': (r) => {
      try {
        return JSON.parse(r.body).token !== undefined;
      } catch {
        return false;
      }
    },
  });

  if (!success) return null;

  try {
    return JSON.parse(res.body).token;
  } catch {
    return null;
  }
}

function authHeaders(token) {
  return {
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'application/json',
    },
  };
}

function browseRooms() {
  group('Browse Rooms', function () {
    const roomsRes = http.get(`${BASE_URL}/room`, { tags: { name: 'list_rooms' } });
    check(roomsRes, { 'rooms list 200': (r) => r.status === 200 });
    sleep(0.5);

    const extrasRes = http.get(`${BASE_URL}/extra`, { tags: { name: 'list_extras' } });
    check(extrasRes, { 'extras list 200': (r) => r.status === 200 });
    sleep(0.3);

    let roomIds = [1];
    try {
      const rooms = JSON.parse(roomsRes.body);
      if (Array.isArray(rooms) && rooms.length > 0) {
        roomIds = rooms.map((r) => r.roomId || r.id);
      }
    } catch { /* use default */ }

    const randomId = roomIds[Math.floor(Math.random() * roomIds.length)];
    const detailRes = http.get(`${BASE_URL}/room/${randomId}`, { tags: { name: 'room_detail' } });
    check(detailRes, { 'room detail 200': (r) => r.status === 200 });
    sleep(0.5);
  });
}

function loginAndViewProfile() {
  group('Login + View Profile', function () {
    const token = login();
    if (!token) return;
    sleep(0.5);

    const profileRes = http.get(`${BASE_URL}/user/profil`, authHeaders(token));
    check(profileRes, { 'profile 200': (r) => r.status === 200 });
    sleep(0.5);
  });
}

function createBooking() {
  group('Create Booking', function () {
    const token = login();
    if (!token) return;
    sleep(0.5);

    const booking = JSON.stringify({
      bookingStartDate: '2026-04-01',
      bookingEndDate: '2026-04-05',
      bookingRoomId: 1,
      extrasId: [1, 2],
    });

    const res = http.post(`${BASE_URL}/booking`, booking, authHeaders(token));
    const ok = check(res, {
      'booking created (200 or 201)': (r) => r.status === 200 || r.status === 201,
    });

    if (ok) {
      bookingSuccess.add(1);
    } else {
      bookingSuccess.add(0);
      bookingErrors.add(1);
    }

    sleep(1);

    const bookingsRes = http.get(`${BASE_URL}/booking/user`, authHeaders(token));
    check(bookingsRes, { 'user bookings 200': (r) => r.status === 200 });
    sleep(0.5);
  });
}

export default function () {
  const rand = Math.random();

  if (rand < 0.70) {
    browseRooms();
  } else if (rand < 0.85) {
    loginAndViewProfile();
  } else {
    createBooking();
  }
}

export function handleSummary(data) {
  const timestamp = new Date().toISOString().replace(/[:.]/g, '-');
  return {
    stdout: textSummary(data, { indent: ' ', enableColors: true }),
    [`./k6/results/stress-test-${timestamp}.json`]: JSON.stringify(data, null, 2),
  };
}
