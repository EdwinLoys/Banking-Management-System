import { render, screen } from '@testing-library/react';
import App from './App';

test('redirects the root route to the banking login page', () => {
  render(<App />);
  expect(screen.getByText(/welcome back/i)).toBeInTheDocument();
  expect(screen.getByText(/sign in to your banking dashboard/i)).toBeInTheDocument();
});
