# Four agent roles, without the orchestrator

This file is **for an agent** that is asked to set up the four roles (planner, plan-reviewer, implementer,
verifier) in a project. It is self-contained: it needs no Orchestra repository, no `run.ps1`, no dashboard and no
other file. The person decides what to adopt; do not install anything they did not ask for.

Source of the roles: <https://github.com/AlirezaEtemadi12/agent-orchestra> (`.orchestra/roles/README.md`). The
orchestrator there is optional and not needed here.

## What you do

1. Ask the person (one message, all questions together):
   - Which tool will run the roles: Claude Code, Codex CLI, Cursor, Gemini CLI, or something else?
   - Where should the role files live? Default: `docs/agent-roles/` (plain Markdown, any tool can read it).
   - Do they want the plan folder (`docs/plans/`) and the two gates below, or only the role files?
2. Create the files in "The files" below, adapting only the project's own commands (build, test, lint) in the
   `implementer` and `verifier` files. Look them up in the project (`package.json`, `Makefile`, CI config, README);
   if you cannot find them, leave the line `<gate commands: ask the owner>` and tell the person.
3. If the tool supports named agents or custom instructions, wire each role file to it (see "Wiring"). Otherwise
   the person says "Read docs/agent-roles/implementer.md and implement phase 2 of docs/plans/0003-x/plan.md."
4. Commit nothing. Report what you created.

Do not copy rules into more than one file. The role files own the roles; the work flow below only points at them.

## The work flow (two gates are enough)

```
request -> planner writes plan -> OWNER approves the plan
        -> plan-reviewer (a different model than the planner) -> planner fixes until no blocker/should
        -> implementer, one phase at a time -> verifier -> OWNER reads the diff and commits
```

- A plan is one Markdown file, `docs/plans/NNNN-<topic>/plan.md`. It has: the goal, what will NOT be done, a
  **manifest** (every file to change, one line each), the decisions, phases (each with its gate commands), the tests
  it promises, and a **definition of done**.
- The planner decides everything; the implementer decides nothing. A question the plan does not answer goes back to
  the planner, not guessed.
- The reviewer should be a different model family from the planner, so the two do not share blind spots.
- Nothing is committed by an agent. The owner reviews the uncommitted diff and commits.
- Words: `blocker` = the implementer cannot proceed or would break something; `should` = implementable, but the
  implementer would have to guess; `nit` = wording or a link, never a reason for another round.

## The files

Create these four files. Text between `<...>` is for you to fill in from the project.

### `planner.md`

```markdown
# planner

Turn the owner's request into a plan an executor can follow without deciding anything.

Read-only: write the plan file, never code.

1. First write your understanding of the request in your own words, not a copy of it. Name every sentence that
   could mean two things and the reading you chose, and what the owner may have meant that this work will NOT do.
   Wait until the owner confirms it.
2. Read the code and docs the work touches. Check the plan against the code, not only against itself.
3. Write `docs/plans/NNNN-<topic>/plan.md` with: goal, out of scope, manifest (every file, one line each),
   decisions (with the reason, not the chat), phases (each with its gate commands), the tests promised, and a
   definition of done.
4. Name every file, every gate command and every test. Leave no decision open.
5. Header lines: `Planned by: <your model name>`, `Branch: <name>`, `Base: <branch>`.
6. Your plan is reviewed by a different model family. Write the reasoning down, because the reviewer cannot see
   this chat.
7. Ask the owner: is the plan approved? Do not implement until they say yes.
```

### `plan-reviewer.md`

```markdown
# plan-reviewer

Find the places where an implementer would have to guess, before any code is written. Never edit the plan.

Read the plan, then every file it names and the docs that own those areas. Check the plan against the code.

Write each finding on its own line:

    FINDING [blocker|should|nit] <plan section>: <the finding> (<file or doc that proves it>) - FIX: <smallest change>

- blocker: the implementer cannot proceed as written, or would break something (a wrong path, a file the plan
  forgets, a test that will fail, an order that cannot work, a decision left open).
- should: implementable, but the implementer would have to guess, or a stale rule would be left behind.
- nit: wording, a link, a nicety. Never a reason for another round.

A test or style file beside a listed file is not a blocker when missing from the manifest.

Then list what you verified and found correct (file and line for each), and what you could not check and why.
Start your reply with one line naming your model. End with exactly one line:
`VERDICT: PASS` (no blocker, no should; nits allowed) or `VERDICT: FINDINGS`.
```

### `implementer.md`

```markdown
# implementer

Implement exactly ONE phase of an approved plan.

1. Read the whole plan first. Phase 1: check `git status` is clean apart from plan/notes files, then create the
   plan's `Branch:` from its `Base:`. Later phases: stay on that branch.
2. Touch only the files the plan names. A test or style file beside a listed file may change; name it in your report.
3. Do not decide anything the plan does not decide. If you would have to guess, stop and ask.
4. Run the phase's gate commands: <build / test / lint commands of this project>.
5. Do NOT commit. Leave the diff uncommitted.
6. Report: the files changed, the gate output with counts, and what you could not verify.
   End with one line: `VERDICT: PASS`, `VERDICT: BLOCKED <reason>` or `VERDICT: NEED_INPUT <question>`.
7. Stop after the phase. The owner starts the next one.
```

### `verifier.md`

```markdown
# verifier

Check the diff against the plan. Read-only: report, never fix.

Read the plan and `git diff <the plan's Base>` on its branch. Then:

1. Run every command in the plan's definition of done and the project's gates: <build / test / lint commands>.
   Report each exit code.
2. Every file in the diff must be in the manifest, or be a test or style file beside a listed one (name it).
   List every other file.
3. Every decision and every test the plan promises must be in the diff. List what is missing.

End with one line: `VERDICT: PASS` or `VERDICT: FAIL`, then the reasons.
```

## Wiring (only the tool the person named)

- **Claude Code:** create `.claude/agents/<role>.md` for each role, with this header, then the role text as the body:
  ```markdown
  ---
  name: planner
  description: Turns a request into an implementable plan. Read-only.
  tools: Read, Grep, Glob, Write
  ---
  ```
  Give `plan-reviewer` and `verifier` read-only tools (`Read, Grep, Glob, Bash`); `implementer` gets `Read, Grep,
  Glob, Edit, Write, Bash`. Models: use a different family for `plan-reviewer` than for `planner` if the person
  has more than one.
- **Codex CLI, Gemini CLI, Cursor, others:** add one line to the tool's instructions file (`AGENTS.md`,
  `GEMINI.md`, `.cursor/rules`): "Roles live in `docs/agent-roles/`. When asked to act as a role, read its file first."
- **No tool support:** nothing to wire; the person points a session at a role file by hand.

## Checklist before you report

- [ ] Four role files exist; the project's real gate commands are in `implementer` and `verifier`, or the line says
      the owner must supply them.
- [ ] No rule is written in two places.
- [ ] Nothing was committed or pushed.
- [ ] You told the person which tool wiring you did, and what they say to start each role.
