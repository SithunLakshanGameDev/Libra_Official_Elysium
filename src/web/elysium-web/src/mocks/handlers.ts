import {
  delay,
  http,
  HttpResponse,
} from 'msw';

export const handlers = [
  http.get('/api/health', async () => {
    await delay(250);

    return HttpResponse.json({
      status: 'Healthy',
      service: 'Elysium Gateway Mock',
      timestamp: new Date().toISOString(),
    });
  }),
];