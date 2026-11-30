import { NextIntlClientProvider } from 'next-intl';
import { render, screen, within } from '@testing-library/react';
import type { ReactElement } from 'react';
import { describe, expect, it } from 'vitest';
import { BoardCardView, BoardLanes } from './components/board';
import { boardEn } from './i18n/en';
import { boardFa } from './i18n/fa';
import type { BoardCard, BoardLanes as Lanes } from './types';

const messages = { board: boardEn, common: { states: { empty: 'Nothing here yet.' } } };
const messagesFa = { board: boardFa, common: { states: { empty: 'Nothing here yet.' } } };

function withProviders(ui: ReactElement, locale: 'en' | 'fa' = 'en') {
  return render(
    <NextIntlClientProvider locale={locale} messages={locale === 'fa' ? messagesFa : messages}>
      {ui}
    </NextIntlClientProvider>,
  );
}

function card(overrides: Partial<BoardCard> = {}): BoardCard {
  return {
    projectId: 'project-b',
    runKey: 'T-AGENT-031.1',
    taskId: 'T-AGENT-031',
    status: 'Implementing',
    planNumber: '0159',
    planTitle: 'The live plan',
    stage: 'review',
    model: 'opencode:glm-5.3',
    startedAt: '2026-11-20T06:00:00Z',
    elapsedSec: 3720,
    lastLine: 'reading src/app.tsx',
    waitingFor: null,
    pool: null,
    heldBy: null,
    repos: [],
    projectName: 'Project The89Group',
    activity: null,
    queued: false,
    phase: null,
    phaseCount: null,
    phasesDone: 0,
    hopElapsedSec: null,
    typicalSec: null,
    ...overrides,
  };
}

function lanes(overrides: Partial<Lanes> = {}): Lanes {
  return { running: [], needsYou: [], done: [], failed: [], ...overrides };
}

describe('the runs board', () => {
  it('renders the four lanes and a card inside its lane', () => {
    withProviders(<BoardLanes lanes={lanes({ running: [card()] })} />);

    expect(screen.getByRole('region', { name: 'Running' })).toBeInTheDocument();
    expect(screen.getByRole('region', { name: 'Needs you' })).toBeInTheDocument();
    expect(screen.getByText('0159 · The live plan')).toBeInTheDocument();
    expect(screen.getByText('reading src/app.tsx')).toBeInTheDocument();
    expect(screen.getByText('1:02:00')).toBeInTheDocument();
  });

  it('turns the waiting state into its own badge', () => {
    withProviders(
      <BoardCardView
        card={card({ status: 'AwaitingApproval', waitingFor: 'approval' })}
        lane="needsYou"
      />,
    );

    expect(screen.getByText('Waiting for your approval')).toBeInTheDocument();
  });

  it('shows one chip per repo of the plan', () => {
    withProviders(
      <BoardCardView
        card={card({
          repos: [
            { name: 'Web', status: 'Implemented' },
            { name: 'Ui', status: null },
          ],
        })}
        lane="running"
      />,
    );

    expect(screen.getByText('Web · Implemented')).toBeInTheDocument();
    expect(screen.getByText('Ui')).toBeInTheDocument();
  });

  it('names the pool it waits for', () => {
    withProviders(
      <BoardCardView
        card={card({ waitingFor: 'pool', pool: 'agent', heldBy: 'T-AGENT-040' })}
        lane="running"
      />,
    );

    expect(screen.getByText('Waiting for agent, held by T-AGENT-040')).toBeInTheDocument();
  });

  it('puts the project first and the plan under it', () => {
    withProviders(<BoardCardView card={card()} lane="running" />);

    expect(screen.getByText('Project The89Group')).toBeInTheDocument();
    expect(screen.getByText('0159 · The live plan')).toBeInTheDocument();
  });

  it('shows the activity and the phase of a running implement hop in Persian', () => {
    withProviders(
      <BoardCardView
        card={card({
          activity: 'implement',
          phase: 2,
          phaseCount: 3,
          phasesDone: 1,
          hopElapsedSec: 600,
          typicalSec: 1200,
        })}
        lane="running"
      />,
      'fa',
    );

    expect(screen.getByText(boardFa.activity.implement)).toBeInTheDocument();
    expect(screen.getByText('فاز 2 از 3')).toBeInTheDocument();
  });

  it('shows the English activity label', () => {
    withProviders(
      <BoardCardView card={card({ activity: 'implement', phase: 2, phaseCount: 3 })} lane="running" />,
    );

    expect(screen.getByText(boardEn.activity.implement)).toBeInTheDocument();
  });

  it('shows only the outcome of a done card', () => {
    withProviders(
      <BoardCardView card={card({ status: 'Verified', lastLine: 'reading src/app.tsx' })} lane="done" />,
    );

    expect(screen.getByText(boardEn.closed)).toBeInTheDocument();
    expect(screen.queryByText('reading src/app.tsx')).not.toBeInTheDocument();
  });

  it('shows a plan finished by hand as done by hand, not verified', () => {
    withProviders(<BoardCardView card={card({ status: 'DoneByHand' })} lane="done" />);

    expect(screen.getByText('Done by hand')).toBeInTheDocument();
    expect(screen.queryByText('Verified')).not.toBeInTheDocument();
  });

  it('says a closed card is closed, inside its status badge', () => {
    const { container } = withProviders(<BoardCardView card={card({ status: 'Closed' })} lane="done" />);
    const badge = container.querySelector('[data-slot="badge"]');

    expect(badge).not.toBeNull();
    expect(within(badge as HTMLElement).getByText('Closed')).toBeInTheDocument();
  });

  it('says a closed card is closed in Persian, inside its status badge', () => {
    const { container } = withProviders(
      <BoardCardView card={card({ status: 'Closed' })} lane="done" />,
      'fa',
    );
    const badge = container.querySelector('[data-slot="badge"]');

    expect(badge).not.toBeNull();
    expect(within(badge as HTMLElement).getByText(boardFa.status.Closed)).toBeInTheDocument();
  });

  it('says so when no run reported in a day', () => {
    withProviders(<BoardLanes lanes={lanes()} />);

    expect(screen.getByText('No run had an event in the last 24 hours.')).toBeInTheDocument();
  });
});
