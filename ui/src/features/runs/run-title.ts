/**
 * Plan 0015 D19: a run is titled like its board card — the plan number and its title, with the run key as
 * a muted line under it; a run without a plan number keeps its run key as the title. One helper, so the
 * list and the run page cannot drift.
 */
export type RunTitle = {
  title: string;
  subtitle: string | null;
};

export function runTitle(run: {
  runKey: string;
  planNumber: string | null;
  planTitle: string | null;
  task: string | null;
}): RunTitle {
  if (run.planNumber) {
    return {
      title: `${run.planNumber} · ${run.planTitle ?? run.task ?? ''}`,
      subtitle: run.runKey,
    };
  }

  return { title: run.runKey, subtitle: run.task };
}
