# Verify a plan by hand

For an agent working outside the orchestrator. Say: "Read .orchestra/prompts/verify-by-hand.md and verify
<the plan's path>."

Read-only. Read the plan and `git diff <the plan's Base>` on its branch. Then:
1. Run every command in the plan's definition of done and the project's gates; report each exit code.
2. Every file in the diff is in the manifest, or a test or style file beside one; list any other file.
3. Every decision and every test the plan promises is in the diff; list what is missing.
End with `VERDICT: PASS` or `VERDICT: FAIL` and the reasons. Fix nothing.
