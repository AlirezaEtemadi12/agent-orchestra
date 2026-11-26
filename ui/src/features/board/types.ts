export type BoardWaitingFor = 'approval' | 'manual' | 'needInput' | 'verifyFail' | 'pool';

/** Plan 0017 D3: the four lanes, and the tint of a segment follows its lane. */
export type BoardLane = 'running' | 'needsYou' | 'done' | 'failed';

export type BoardRepo = {
  name: string;
  status: string | null;
};

export type BoardCard = {
  projectId: string;
  runKey: string | null;
  taskId: string;
  status: string;
  planNumber: string | null;
  planTitle: string | null;
  stage: string | null;
  model: string | null;
  startedAt: string;
  elapsedSec: number;
  lastLine: string | null;
  waitingFor: BoardWaitingFor | null;
  pool: string | null;
  heldBy: string | null;
  repos: BoardRepo[];
  /** Plan 0017: the strip and the bar. */
  projectName: string;
  activity: 'review' | 'readback' | 'implement' | 'verify' | null;
  queued: boolean;
  phase: number | null;
  phaseCount: number | null;
  phasesDone: number;
  hopElapsedSec: number | null;
  typicalSec: number | null;
};

export type BoardLanes = {
  running: BoardCard[];
  needsYou: BoardCard[];
  done: BoardCard[];
  failed: BoardCard[];
};

export type BoardResponse = {
  lanes: BoardLanes;
};
