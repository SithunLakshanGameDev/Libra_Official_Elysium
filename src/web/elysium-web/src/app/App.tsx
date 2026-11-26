import { AppRouter } from '../routes/AppRouter';
import { AppProviders } from './AppProviders';

export default function App() {
  return (
    <AppProviders>
      <AppRouter />
    </AppProviders>
  );
}