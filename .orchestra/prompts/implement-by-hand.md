# Implement a phase by hand

For an agent working outside the orchestrator. Say: "Read .orchestra/prompts/implement-by-hand.md and implement
phase <N> of <the plan's path>."

1. Read AGENTS.md, then the whole plan, then the docs its rules section names.
2. Phase 1 only: check `git status` is clean apart from plans, ideas, research and session logs, and create the
   plan's branch (its **Branch:** line) from the plan's **Base:**. Later phases: stay on that branch.
3. Do exactly that phase, as .orchestra/prompts/implement.md says (files, decisions, gates, no commit).
4. Run the phase's gate commands and report: the files changed, the gate output with counts, and what you could
   not verify. End with `VERDICT: PASS`, `VERDICT: BLOCKED <reason>` or `VERDICT: NEED_INPUT <question>`.
5. Stop after the phase. The owner starts the next one.
