import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { NextIntlClientProvider } from 'next-intl';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { commonEn } from '@/lib/i18n/messages/common.en';
import { apiClient } from '@/lib/api/client';
import { AppVersion } from './app-version';

vi.mock('@/lib/api/client', () => ({
  apiClient: {
    get: vi.fn(),
  },
}));

const messages = { common: commonEn };

function withProviders() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false } } });

  return render(
    <NextIntlClientProvider locale="en" messages={messages}>
      <QueryClientProvider client={client}>
        <AppVersion />
      </QueryClientProvider>
    </NextIntlClientProvider>,
  );
}

describe('AppVersion', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('shows the build number and when it was built, with the commit as the title', async () => {
    vi.mocked(apiClient.get).mockResolvedValue({
      version: '0.1.214',
      commit: 'b1719b3',
      builtAtUtc: '2026-11-26T15:22:00Z',
    } as never);

    withProviders();

    const version = await screen.findByText('v0.1.214');
    const line = version.parentElement!;

    expect(line).toHaveAttribute('title', 'b1719b3');
    expect(line.textContent).toMatch(/^v0\.1\.214 · \S/);
    // Only the number is LTR, so a Persian date keeps its own order.
    expect(version).toHaveAttribute('data-ltr');
    expect(line).not.toHaveAttribute('data-ltr');
  });

  it('says local for a build from source', async () => {
    vi.mocked(apiClient.get).mockResolvedValue({
      version: '0.1.0',
      commit: null,
      builtAtUtc: null,
    } as never);

    withProviders();

    const version = await screen.findByText('v0.1.0');

    expect(version.parentElement!.textContent).toBe('v0.1.0 · local');
  });
});
