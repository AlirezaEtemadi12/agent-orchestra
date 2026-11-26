# Plans

A plan is a spec an executor (often a cheaper model, possibly through the orchestrator) can follow
without deciding anything. The process is [`../workflow.md`](../workflow.md); the shape is
[`TEMPLATE.md`](TEMPLATE.md).

- One plan is one folder: `NNNN-<topic>/plan.md`, with its page at `NNNN-<topic>/preview.html` and its
  evidence at `NNNN-<topic>/evidence/` (git-ignored). The number is the plan's identity and is reserved
  when the folder is made. Old flat plans (`NNNN-<topic>.md`) keep working; new ones are folders.
- An open plan lives in `NNNN-<topic>/`; a `Done` or `Dropped` one in `done/NNNN-<topic>/`, moved there by
  `run.ps1 plans file NNNN` when it is closed - the engine fixes every link to and from it. Its header carries
  `Status` (`Draft` · `Approved` · `Running` · `Done` · `Dropped`) and the dates `Created`, `Updated`, `Done`;
  `run.ps1 plans` lists the open ones with their state from git. A `Done` plan also records the commit and merge.
- The header names the author on a **`Planned by:`** line: the orchestrator reads the author's model
  family from it and keeps the review on another family.
- The header names the repos on a **`Repos:`** line, in the order their phases run. One name for a
  single-repo project; a plan that names none runs in the repo its run was started for.

| # | Plan | Status | Created | Updated |
|---|---|---|---|---|
