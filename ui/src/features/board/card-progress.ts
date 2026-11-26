import type { BoardCard, BoardLane } from './types';

export type SegmentState = 'done' | 'current' | 'pending';

export type BarState =
  | { kind: 'none' }
  | { kind: 'queued' }
  | { kind: 'unknown' }
  | { kind: 'percent'; percent: number }
  | { kind: 'over'; overSec: number };

/** Plan 0017 D3/D8: review, read-back, phase 1 … N, verify — one segment each. */
export function cardSegments(card: BoardCard, lane: BoardLane): SegmentState[] {
  const count = Math.max(1, card.phaseCount ?? 1);
  const total = 2 + count + 1;

  if (lane === 'done') {
    return Array.from({ length: total }, () => 'done' as SegmentState);
  }

  const current = currentIndex(card, lane, count);

  return Array.from({ length: total }, (_, index) =>
    index < current ? 'done' : index === current ? 'current' : 'pending',
  );
}

/** Plan 0017 D5/D8: the bar of the running hop — percent, over typical, striped, queued or none. */
export function cardBar(card: BoardCard): BarState {
  if (!card.activity) {
    return { kind: 'none' };
  }

  if (card.queued) {
    return { kind: 'queued' };
  }

  const typical = card.typicalSec;
  const elapsed = card.hopElapsedSec;

  if (typical === null || typical <= 0 || elapsed === null) {
    return { kind: 'unknown' };
  }

  if (elapsed > typical) {
    return { kind: 'over', overSec: elapsed - typical };
  }

  return { kind: 'percent', percent: Math.min(99, Math.round((100 * elapsed) / typical)) };
}

function currentIndex(card: BoardCard, lane: BoardLane, count: number): number {
  const withoutActivity = statusIndex(card, count);

  if (lane === 'failed') {
    return withoutActivity;
  }

  const fromActivity =
    card.activity === 'review'
      ? 0
      : card.activity === 'readback'
        ? 1
        : card.activity === 'implement'
          ? 1 + (card.phase ?? card.phasesDone + 1)
          : card.activity === 'verify'
            ? count + 2
            : null;

  const index = fromActivity ?? withoutActivity;

  return Math.min(Math.max(0, index), count + 2);
}

function statusIndex(card: BoardCard, count: number): number {
  switch (card.status) {
    case 'Planning':
    case 'Reviewing':
      return 0;
    case 'AwaitingApproval':
    case 'Approved':
      return 2;
    case 'Implemented':
      return Math.min(2 + card.phasesDone, count + 2);
    case 'VerifyFailed':
    case 'Violation':
      return count + 2;
    default:
      return 0;
  }
}
