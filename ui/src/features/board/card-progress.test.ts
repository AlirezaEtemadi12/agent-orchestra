import { describe, expect, it } from 'vitest';
import { cardBar, cardSegments } from './card-progress';
import type { BoardCard, BoardLane } from './types';

function card(overrides: Partial<BoardCard> = {}): BoardCard {
  return {
    projectId: 'project-b',
    runKey: 'T-AGENT-031.1',
    taskId: 'T-AGENT-031',
    status: 'Implementing',
    planNumber: '0159',
    planTitle: 'The live plan',
    stage: null,
    model: 'opencode:glm-5.3',
    startedAt: '2026-11-20T06:00:00Z',
    elapsedSec: 3720,
    lastLine: null,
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

describe('the card strip', () => {
  it('marks the review while it runs', () => {
    const lane: BoardLane = 'running';

    expect(cardSegments(card({ activity: 'review' }), lane)).toEqual([
      'current',
      'pending',
      'pending',
      'pending',
    ]);
  });

  it('marks phase 2 of 3 as the current segment', () => {
    const segments = cardSegments(
      card({ activity: 'implement', phase: 2, phaseCount: 3 }),
      'running',
    );

    // review, read-back, phase 1 … 3, verify
    expect(segments).toEqual(['done', 'done', 'done', 'current', 'pending', 'pending']);
  });

  it('follows the status when no hop runs', () => {
    const segments = cardSegments(
      card({ status: 'Implemented', phaseCount: 3, phasesDone: 2 }),
      'running',
    );

    expect(segments).toEqual(['done', 'done', 'done', 'done', 'current', 'pending']);
  });

  it('is all done for a card in Done', () => {
    expect(cardSegments(card({ status: 'Verified' }), 'done')).toEqual([
      'done',
      'done',
      'done',
      'done',
    ]);
  });

  it('puts a failed verify on the last segment', () => {
    const segments = cardSegments(card({ status: 'VerifyFailed', phaseCount: 3 }), 'failed');

    expect(segments).toEqual(['done', 'done', 'done', 'done', 'done', 'current']);
  });
});

describe('the card bar', () => {
  it('is a percentage of the typical time', () => {
    expect(cardBar(card({ activity: 'implement', hopElapsedSec: 600, typicalSec: 1200 }))).toEqual({
      kind: 'percent',
      percent: 50,
    });
  });

  it('reports the time over the typical', () => {
    expect(cardBar(card({ activity: 'implement', hopElapsedSec: 2000, typicalSec: 1200 }))).toEqual({
      kind: 'over',
      overSec: 800,
    });
  });

  it('never reaches 100 while the hop runs', () => {
    expect(cardBar(card({ activity: 'implement', hopElapsedSec: 1199.9, typicalSec: 1200 }))).toEqual({
      kind: 'percent',
      percent: 99,
    });
  });

  it('is striped without a typical time', () => {
    expect(cardBar(card({ activity: 'implement', hopElapsedSec: 600 }))).toEqual({ kind: 'unknown' });
  });

  it('is empty while the hop waits for a pool slot', () => {
    expect(cardBar(card({ activity: 'implement', queued: true, hopElapsedSec: 600 }))).toEqual({
      kind: 'queued',
    });
  });

  it('is none without an activity', () => {
    expect(cardBar(card())).toEqual({ kind: 'none' });
  });
});
