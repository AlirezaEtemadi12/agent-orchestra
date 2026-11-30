# How work moves through Orchestra

This guide draws both ways work moves through Orchestra - the orchestrator and the manual route - and what to say
to an agent at each step. The rules live in the linked docs; this page only shows the way through them.

## The whole flow

```mermaid
flowchart TD
    U["Understanding + preview"] --> P["Write the plan"]
    P --> A{"Owner: plan approved?"}
    A -- "no, revise" --> P
    A -- "yes" --> B{"Owner: orchestrator or by hand?"}
    B -- "orchestrator" --> R["Review loop"]
    R --> AP["Approve with the nits"]
    AP --> I["Implement every phase"]
    I --> V["Verify"]
    B -- "by hand" --> H1["Review with another model"]
    H1 --> H2["Planner fixes until no blocker or should"]
    H2 --> C{"Owner: continue how?"}
    C -- "record the review" --> REC["new ... -ReviewedBy ... -ReviewFile ..."]
    REC --> AP
    C -- "implement by hand" --> IH["Implement by hand"]
    IH --> VH["Verify by hand"]
    V --> CL["Owner closes the plan"]
    VH --> CL
    classDef owner fill:#fff4ce,stroke:#b8860b,stroke-width:2px,color:#000
    class A,B,C owner
```

## The review loop

```mermaid
flowchart TD
    R["Review"] --> D{"Blocker or should?"}
    D -- "yes" --> F["Fix the plan"]
    F --> R
    D -- "no" --> RB["Read-back"]
    RB --> E{"Blocker or should?"}
    E -- "no" --> AP["Approve"]
    E -- "yes" --> F2["Fix it"]
    F2 --> O["One review"]
    O --> E2{"Blocker or should?"}
    E2 -- "no" --> AP
    E2 -- "yes" --> F3["Fix it"]
    F3 --> RB
```

Nits never make a round; at most three cycles, then the owner decides.

## Words

| Word | Means |
|---|---|
| `blocker` | The implementer cannot proceed as written, or would break something. |
| `should` | Implementable, but the implementer would have to guess, or a stale rule would be left behind. |
| `nit` | Wording, a link, a nicety; never a reason for another round. |
| `PASS` | The review verdict with no blocker and no should (nits allowed). |
| `FINDINGS` | The review verdict when a blocker or a should is open. |
| read-back | The implementer's read-only pass over the plan before approval; it reports where it would have to guess. |

## Commands

| Command | What it does |
|---|---|
| `run.ps1 health` | Free model-name check, then ping every agent. |
| `run.ps1 agents` | List roles, fallback chains and model families. |
| `run.ps1 graph [-Check] [repo]` | Free graph age vs HEAD; `-Check` writes nothing, otherwise refresh that repo (AST only, no model). |
| `run.ps1 pools` | Free: the quota pools - tier, slots in use, who holds one, and cool-down. |
| `run.ps1 plans` | Free: the open plans and their state from git and runs. |
| `run.ps1 plans file <NNNN>` | Move a Done/Dropped plan into `plans/done/` and fix every link (staged, never committed). |
| `run.ps1 new <taskId> <repo> "<task>"` | Gate 1+2: auto planner, review, auto-revise (capped), read-back. |
| `run.ps1 new <taskId> <repo> "<task>" -PlanFile plan.md` | Conductor mode: your plan enters at gate 2; findings stop for you to revise (or `-AutoRevise`). |
| `run.ps1 new -PlanFile <folder>/plan.md` | The plan's own header gives the id, the repos and the task text; the plan folder name is the run id. |
| `run.ps1 new … -ReviewedBy "<model>" -ReviewFile <review.md>` | A review done outside the orchestrator is recorded as review v1; the run waits for approve, and no model is called. |
| `run.ps1 new … -DryRun` | Build the prompts only; no model calls, no repo writes. |
| `run.ps1 revise <taskId> ["notes"] [-PlanFile v2.md]` | One more round: your new plan file, or the planner with your notes; refused after a PASS with nothing open (`-Force`). |
| `run.ps1 review <taskId>` | Gate 2 again for the plan already on disk; it writes no new version, so a deferred reviewer answer still matches. |
| `run.ps1 readback <taskId>` | The implementer (read-only) reports where it would have to guess. |
| `run.ps1 approve <taskId> ["notes"]` | Gate 2: freeze `plan.approved.md` (plus your notes) and pick the branch. |
| `run.ps1 implement <taskId> [phase] ["answer"]` | Gate 3: the orchestrator creates the branch, the agent edits, checks run. |
| `run.ps1 verify <taskId>` | Gate 4: run `verifyCommands`, then the verifier reads the diff. |
| `run.ps1 status <taskId>` | Summary plus the run's `task.json`. |
| `run.ps1 watch [taskId] [-Every 90] [-Once]` | Read `progress.json` and print what each running hop is doing (free, read-only). |
| `run.ps1 watch <taskId> -ThenResume` | Wait for that run's pending answer, then run the command that consumes it. |
| `run.ps1 queue [taskId]` | Free: manual requests still waiting for an answer, with the paths and the key. |
| `run.ps1 answer <taskId> <key> <file>` | Give the answer a `manual` hop is waiting for. |
| `run.ps1 close <taskId> [-Force]` | After the plan is filed, delete the run's own working files; a run not Verified closes as `DoneByHand`. |

## What to tell an agent

| The job | What to say |
|---|---|
| Review a plan by hand | Paste the block from [`prompts/review-plan.md`](prompts/review-plan.md) into a session opened in the project's folder, in another model family. |
| Record the review and run the orchestrator | `run.ps1 new -PlanFile <plan> -ReviewedBy "<model>" -ReviewFile <review.md>`, then "run the orchestrator". |
| Run the orchestrator | Say "run the orchestrator on plan NNNN" (or pick "orchestrator" in `skills/pick-plan`). |
| Implement a phase by hand | `Read .orchestra/prompts/implement-by-hand.md and implement phase <N> of <the plan's path>.` |
| Verify by hand | `Read .orchestra/prompts/verify-by-hand.md and verify <the plan's path>.` |
| Pick a plan | "plans", "pick a plan", "what's open". |
| Close a plan | "close the plan". |

## Where the rules live

- The gates: [`workflow.md`](workflow.md)
- The run: [`skills/orchestrate/SKILL.md`](skills/orchestrate/SKILL.md)
- Review only: [`skills/review-plan/SKILL.md`](skills/review-plan/SKILL.md)
- Choosing a plan: [`skills/pick-plan/SKILL.md`](skills/pick-plan/SKILL.md)
- Closing: [`skills/close-plan/SKILL.md`](skills/close-plan/SKILL.md)
- What a reviewer checks: [`prompts/check-plan.md`](prompts/check-plan.md)
- The conductor's procedure: [`../engine/docs/CONDUCTOR.md`](../engine/docs/CONDUCTOR.md)
