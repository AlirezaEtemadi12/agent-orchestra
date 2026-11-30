'use client';

import { useTranslations } from 'next-intl';
import { DurationText } from '@/components/app/data-text';
import { EmptyState } from '@/components/app/empty-state';
import { ErrorState } from '@/components/app/error-state';
import { PageHeader } from '@/components/app/page-header';
import { StatusBadge } from '@/components/app/status-badge';
import { TableSkeleton } from '@/components/app/table-skeleton';
import { Badge } from '@/components/ui/badge';
import { Card, CardContent, CardFooter, CardHeader } from '@/components/ui/card';
import { useAppFormatter } from '@/lib/i18n/formatter';
import { cardBar, cardSegments } from '../card-progress';
import { useBoard } from '../queries';
import type { BoardCard, BoardLane, BoardLanes as Lanes } from '../types';

const WAITING_KEYS = {
  approval: 'waiting.approval',
  manual: 'waiting.manual',
  needInput: 'waiting.needInput',
  verifyFail: 'waiting.verifyFail',
} as const;

export function Board() {
  const t = useTranslations('board');
  const common = useTranslations('common');
  const board = useBoard();

  return (
    <div className="space-y-6">
      <PageHeader title={t('title')} />

      {board.isPending ? <TableSkeleton /> : null}

      {board.isError ? (
        <ErrorState
          title={common('errors.network')}
          retryLabel={common('actions.retry')}
          onRetry={() => void board.refetch()}
        />
      ) : null}

      {board.data ? <BoardLanes lanes={board.data.lanes} /> : null}
    </div>
  );
}

/// Props only, so a test can render the four lanes without a server (plan 0004 §7).
export function BoardLanes({ lanes }: { lanes: Lanes }) {
  const t = useTranslations('board');
  const common = useTranslations('common');

  const columns: { key: BoardLane; title: string; cards: BoardCard[] }[] = [
    { key: 'running', title: t('lanes.running'), cards: lanes.running },
    { key: 'needsYou', title: t('lanes.needsYou'), cards: lanes.needsYou },
    { key: 'done', title: t('lanes.done'), cards: lanes.done },
    { key: 'failed', title: t('lanes.failed'), cards: lanes.failed },
  ];

  if (columns.every((column) => column.cards.length === 0)) {
    return <EmptyState title={t('empty')} />;
  }

  return (
    <div className="grid gap-4 lg:grid-cols-4">
      {columns.map((column) => (
        <section key={column.key} className="space-y-3" aria-label={column.title}>
          <h2 className="flex items-center gap-2 text-sm font-medium">
            {column.title}
            <span className="tabular-nums text-xs text-muted-foreground" data-ltr>
              {column.cards.length}
            </span>
          </h2>

          {column.cards.length === 0 ? (
            <p className="rounded-lg border border-dashed p-3 text-xs text-muted-foreground">
              {common('states.empty')}
            </p>
          ) : (
            column.cards.map((card) => (
              <BoardCardView key={`${card.projectId}.${card.taskId}`} card={card} lane={column.key} />
            ))
          )}
        </section>
      ))}
    </div>
  );
}

const STATUS_KEYS = {
  Planning: 'status.Planning',
  Reviewing: 'status.Reviewing',
  AwaitingApproval: 'status.AwaitingApproval',
  Approved: 'status.Approved',
  Implemented: 'status.Implemented',
  Verified: 'status.Verified',
  DoneByHand: 'status.DoneByHand',
  VerifyFailed: 'status.VerifyFailed',
  Violation: 'status.Violation',
  Closed: 'status.Closed',
} as const;

const LANE_TINT: Record<BoardLane, { done: string; current: string }> = {
  running: { done: 'bg-primary', current: 'bg-primary/50' },
  needsYou: { done: 'bg-warning', current: 'bg-warning/50' },
  done: { done: 'bg-success', current: 'bg-success/50' },
  failed: { done: 'bg-destructive', current: 'bg-destructive/50' },
};

/** Plan 0017: project, plan, where the run is and how far the current step is. */
export function BoardCardView({ card, lane }: { card: BoardCard; lane: BoardLane }) {
  const t = useTranslations('board');
  const format = useAppFormatter();
  const statusKey = STATUS_KEYS[card.status as keyof typeof STATUS_KEYS];
  const activity = lane === 'running' ? card.activity : null;
  const segments = cardSegments(card, lane);
  const bar = cardBar(card);
  const tint = LANE_TINT[lane];
  const count = Math.max(1, card.phaseCount ?? 1);
  const phase = card.phase ?? card.phasesDone + 1;

  const stepText =
    activity === 'review'
      ? t('step.review')
      : activity === 'readback'
        ? t('step.readback')
        : activity === 'implement'
          ? t('step.phaseOf', { phase: format.number(phase), count: format.number(count) })
          : activity === 'verify'
            ? t('step.verify')
            : null;

  const barText =
    bar.kind === 'percent'
      ? t('progress.percent', { value: format.percent(bar.percent / 100) })
      : bar.kind === 'unknown'
        ? t('progress.noHistory')
        : bar.kind === 'over'
          ? t('progress.over', { time: format.duration(bar.overSec) })
          : null;

  return (
    <Card size="sm">
      <CardHeader className="flex items-start justify-between gap-2 border-b">
        <p className="truncate text-base font-semibold">{card.projectName}</p>
        {activity ? (
          <StatusBadge
            status={card.queued ? 'Planning' : 'Implementing'}
            label={card.queued ? t('activity.queued') : t(`activity.${activity}`)}
          />
        ) : (
          <StatusBadge status={card.status} label={statusKey ? t(statusKey) : undefined} />
        )}
      </CardHeader>

      <CardContent className="space-y-2">
        <p className="line-clamp-2 text-sm font-semibold text-foreground/85" data-ltr>
          {card.planNumber ? `${card.planNumber} · ${card.planTitle ?? card.taskId}` : card.taskId}
        </p>

        {card.waitingFor && !activity ? <WaitingBadge card={card} /> : null}

        {card.repos.length ? (
          <div className="flex flex-wrap gap-1">
            {card.repos.map((repo) => (
              <Badge key={repo.name} variant="outline" className="text-xs" data-ltr>
                {repo.status ? `${repo.name} · ${repo.status}` : repo.name}
              </Badge>
            ))}
          </div>
        ) : null}

        <div className="flex gap-0.5" aria-hidden>
          {segments.map((segment, index) => (
            <span
              key={index}
              className={`h-1 flex-1 rounded-full ${
                segment === 'pending'
                  ? 'bg-muted'
                  : segment === 'current'
                    ? tint.current
                    : tint.done
              }`}
            />
          ))}
        </div>

        {activity ? (
          <>
            <div className="flex items-center justify-between gap-2 text-xs text-muted-foreground">
              <span>{stepText}</span>
              <span className={bar.kind === 'over' ? 'tabular-nums text-warning' : 'tabular-nums'}>
                {card.queued
                  ? t('waiting.pool', { pool: card.pool ?? '—', heldBy: card.heldBy ?? '—' })
                  : barText}
              </span>
            </div>

            <div className="h-2 overflow-hidden rounded-full bg-muted">
              {bar.kind === 'percent' ? (
                <div className="h-full bg-primary" style={{ inlineSize: `${bar.percent}%` }} />
              ) : bar.kind === 'over' ? (
                <div className="h-full w-full bg-warning" />
              ) : bar.kind === 'unknown' ? (
                <div className="h-full w-full bg-[repeating-linear-gradient(45deg,var(--muted-foreground)_0_6px,transparent_6px_12px)] opacity-40" />
              ) : null}
            </div>
          </>
        ) : null}
      </CardContent>

      {/* The footer: how long, on which model, and the last line; set off from the body by a border. */}
      <CardFooter className="flex-col items-stretch gap-1">
        {lane === 'done' ? (
          <div className="flex items-center justify-between gap-2 text-xs text-muted-foreground">
            <span>{t('closed')}</span>
            <span className="tabular-nums">
              {t('totalTime', { time: format.duration(card.elapsedSec) })}
            </span>
          </div>
        ) : activity ? (
          <div className="flex items-center justify-between gap-2 text-xs text-muted-foreground">
            <span className="truncate" data-ltr>
              {card.model}
            </span>
            {card.hopElapsedSec !== null ? (
              <span className="tabular-nums">
                {card.typicalSec !== null && card.typicalSec > 0
                  ? t('progress.ofTypical', {
                      elapsed: format.duration(card.hopElapsedSec),
                      typical: format.duration(card.typicalSec),
                    })
                  : format.duration(card.hopElapsedSec)}
              </span>
            ) : null}
          </div>
        ) : (
          <div className="flex flex-wrap gap-x-3 gap-y-1 text-xs text-muted-foreground">
            {card.stage ? <span data-ltr>{card.stage}</span> : null}
            {card.model ? (
              <span className="truncate" data-ltr>
                {card.model}
              </span>
            ) : null}
            <span>
              {t('elapsed')}: <DurationText seconds={card.elapsedSec} />
            </span>
          </div>
        )}

        {card.lastLine && lane !== 'done' ? (
          <p className="line-clamp-2 font-mono text-xs text-muted-foreground" data-ltr>
            {card.lastLine}
          </p>
        ) : null}
      </CardFooter>
    </Card>
  );
}

function WaitingBadge({ card }: { card: BoardCard }) {
  const t = useTranslations('board');
  const waiting = card.waitingFor;

  if (!waiting) {
    return null;
  }

  const text =
    waiting === 'pool'
      ? t('waiting.pool', { pool: card.pool ?? '—', heldBy: card.heldBy ?? '—' })
      : t(WAITING_KEYS[waiting]);

  return (
    <Badge variant="secondary" className="bg-warning/15 text-warning">
      {text}
    </Badge>
  );
}
