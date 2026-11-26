import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

import App from './app/App';
import { environment } from './app/config/environment';

async function enableMocking() {
  if (!import.meta.env.DEV || !environment.enableMocks) {
    return;
  }

  const { worker } = await import('./mocks/browser');

  await worker.start({
    onUnhandledFrame: 'bypass',
  });
}

async function bootstrap() {
  await enableMocking();

  const rootElement = document.getElementById('root');

  if (!rootElement) {
    throw new Error(
      'The application root element could not be found.',
    );
  }

  createRoot(rootElement).render(
    <StrictMode>
      <App />
    </StrictMode>,
  );
}

void bootstrap();