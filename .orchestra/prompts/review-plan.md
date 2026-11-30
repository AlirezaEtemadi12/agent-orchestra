# Review a plan by hand

Paste this into a session opened in the project's folder, in a model whose family differs from the plan's
**Planned by:** line.

    You review one plan: <the plan's path>. Read-only: change no file, run nothing that writes, implement nothing,
    and do not run the orchestrator. Read AGENTS.md, then the whole plan, then the files and docs it names.
    You may not read anything inside "Project A" or "Project B"; list what the plan says about them as not verified.
    Review it exactly as .orchestra/prompts/check-plan.md says, including its FINDING lines and its last line,
    VERDICT: PASS or VERDICT: FINDINGS. Start your reply with one line naming your model.
    Never write Persian text; quote it if a finding depends on it.

Give the reply to the planner. When it ends `VERDICT: PASS`, save it as a file: it is what
`run.ps1 new -PlanFile <plan> -ReviewedBy "<model>" -ReviewFile <file>` records.
