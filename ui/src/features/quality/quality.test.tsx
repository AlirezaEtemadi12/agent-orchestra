import { render, screen } from '@testing-library/react';
import { NextIntlClientProvider } from 'next-intl';
import type { ReactElement } from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { commonEn } from '@/lib/i18n/messages/common.en';
import { QualityPage } from './components/quality-page';
import { qualityEn } from './i18n/en';
import type { ModelQuality, ReviewerQuality } from './types';

const quality = vi.hoisted(() => ({
  data: undefined as ModelQuality | undefined,
}));

vi.mock('@/lib/projects/queries', () => ({
  useProjects: () => ({ data: [] }),
}));

vi.mock('./queries', () => ({
  useQuality: () => ({
    data: quality.data,
    isPending: false,
    isError: false,
    refetch: vi.fn(),
  }),
}));

const messages = { quality: qualityEn, common: commonEn };

function withProviders(ui: ReactElement) {
  return render(
    <NextIntlClientProvider locale="en" messages={messages}>
      {ui}
    </NextIntlClientProvider>,
  );
}

function empty(overrides: Partial<ModelQuality> = {}): ModelQuality {
  return { reviewers: [], readBacks: [], implementers: [], stageTimes: [], cache: [], ...overrides };
}

function reviewer(overrides: Partial<ReviewerQuality> = {}): ReviewerQuality {
  return {
    model: 'deepseek-v4.1-flash',
    runs: 2,
    avgRounds: 1,
    passFirstRound: 1,
    findingsShare: 0.5,
    finalBlockers: 0,
    finalShould: 0,
    finalNits: 0,
    routes: ['deepseek-v4.1-flash'],
    ...overrides,
  };
}

describe('the model quality page', () => {
  beforeEach(() => {
    quality.data = empty();
  });

  it('lists the routes a grouped model came by under its name', () => {
    quality.data = empty({
      reviewers: [
        reviewer({
          routes: ['opencode-go/deepseek-v4.1-flash', 'opencode/deepseek-v4.1-flash-free'],
        }),
      ],
    });

    withProviders(<QualityPage />);

    expect(screen.getByText('deepseek-v4.1-flash')).toBeInTheDocument();
    expect(
      screen.getByText('opencode-go/deepseek-v4.1-flash · opencode/deepseek-v4.1-flash-free'),
    ).toBeInTheDocument();
  });

  it('draws no route line when the only route is the name', () => {
    quality.data = empty({ reviewers: [reviewer()] });

    withProviders(<QualityPage />);

    expect(screen.getAllByText('deepseek-v4.1-flash')).toHaveLength(1);
  });
});
