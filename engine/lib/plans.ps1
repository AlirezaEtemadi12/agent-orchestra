# lib/plans.ps1 - plan 0013: a plan is a folder (`plans/NNNN-<slug>/plan.md`) or the old flat file, and its
# OWN header is what the engine reads. Plan 0018: a finished plan is filed into `plans/done/<folder>/`, and the
# state of an open one is read from git and the runs. Nothing here calls a model or starts a run; the git helpers
# below read and move (a `git mv` and a `git add`), and never commit.

function Read-PlanHeader {
    <#
      D1-D3, D8: { Path, Number, Slug, Title, Repos[], Status, Branch } from the plan's own header.
        Number, Slug  the folder name `NNNN-slug`, else the file name.
        Title         the `# Plan NNNN — <title>` line.
        Repos         `**Repos:** Web, Ui` (comma-separated, trimmed); empty when the line is absent.
        Status        the first word after `**Status:**`.
        Branch        plan 0018: the first backtick-quoted token on `**Branch:**`, '' when absent.
      Everything is '' or @() when the plan does not say it, so an old flat plan keeps working (rule 0.3).
    #>
    param([string]$Path)
    $header = [pscustomobject]@{ Path = $Path; Number = ''; Slug = ''; Title = ''; Repos = @(); Status = ''; Branch = '' }
    if (-not $Path -or -not (Test-Path -LiteralPath $Path)) { return $header }

    $leaf = Split-Path -Leaf $Path
    $stem = if ($leaf -match '(?i)\.md$') { $leaf.Substring(0, $leaf.Length - 3) } else { $leaf }
    $parent = Split-Path -Leaf (Split-Path -Parent $Path)
    $name = if ($parent -match '^\d{4}-') { $parent } else { $stem }
    $m = [regex]::Match($name, '^(\d{4})-(\S+)$')
    if ($m.Success) {
        $header.Number = $m.Groups[1].Value
        $header.Slug = $m.Groups[2].Value
    }

    foreach ($line in @(Get-Content -LiteralPath $Path -TotalCount 25 -Encoding UTF8)) {
        if (-not $header.Title) {
            # The dash is an em dash, an en dash or a hyphen; \u escapes keep this file pure ASCII.
            $t = [regex]::Match($line, '^#\s*Plan\s+(\d{4})\s*[\u2014\u2013-]\s*(.+?)\s*$')
            if ($t.Success) {
                if (-not $header.Number) { $header.Number = $t.Groups[1].Value }
                $header.Title = $t.Groups[2].Value
                continue
            }
        }
        if (-not $header.Status) {
            $s = [regex]::Match($line, '^\s*\**\s*Status:?\s*\**\s*:?\s*\**\s*([A-Za-z]+)')
            if ($s.Success) { $header.Status = $s.Groups[1].Value; continue }
        }
        if (-not $header.Branch) {
            $b = [regex]::Match($line, '^\s*\**\s*Branch:?\s*\**\s*:?\s*`([^`]+)`')
            if ($b.Success) { $header.Branch = $b.Groups[1].Value; continue }
        }
        if (-not @($header.Repos).Count) {
            $r = [regex]::Match($line, '^\s*\**\s*Repos:?\s*\**\s*:?\s*(.+)$')
            if ($r.Success) {
                $header.Repos = @($r.Groups[1].Value -split ',' | ForEach-Object { $_.Trim() } | Where-Object { $_ })
                continue
            }
        }
    }

    return $header
}

function Set-PlanStatus {
    <#
      D8: replaces the first word after `**Status:**` on that one line and touches nothing else - the BOM
      stays (or does not), the line endings stay, and a plan with no Status line is left alone.
    #>
    param([string]$Path, [string]$Word)
    if (-not $Path -or -not $Word) { return $false }
    if (-not (Test-Path -LiteralPath $Path)) { return $false }

    $bytes = [System.IO.File]::ReadAllBytes($Path)
    $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
    $text = [System.Text.Encoding]::UTF8.GetString($bytes)
    if ($hasBom -and $text.Length -and $text[0] -eq [char]0xFEFF) { $text = $text.Substring(1) }

    $m = [regex]::Match($text, '(?m)^[ \t]*\**\**\s*Status:?\s*\**\s*:?\s*\**\s*([A-Za-z]+)')
    if (-not $m.Success) { return $false }

    $group = $m.Groups[1]
    $updated = $text.Substring(0, $group.Index) + $Word + $text.Substring($group.Index + $group.Length)
    [System.IO.File]::WriteAllText($Path, $updated, (New-Object System.Text.UTF8Encoding($hasBom)))
    return $true
}

function Get-NextPlanNumber {
    # D2: four digits, per workspace: the highest folder or flat-file number in plans/ plus one.
    # Plan 0018: plans/done/ counts too, so a filed plan's number is never reused.
    param([string]$PlansDir)
    $max = 0
    if ($PlansDir -and (Test-Path -LiteralPath $PlansDir)) {
        foreach ($dir in @($PlansDir, (Join-Path $PlansDir 'done'))) {
            if (-not (Test-Path -LiteralPath $dir)) { continue }
            foreach ($item in @(Get-ChildItem -LiteralPath $dir -ErrorAction SilentlyContinue)) {
                $name = if ($item.PSIsContainer) { $item.Name } else { $item.Name -replace '(?i)\.md$', '' }
                $m = [regex]::Match($name, '^(\d{4})-')
                if ($m.Success) {
                    $n = [int]$m.Groups[1].Value
                    if ($n -gt $max) { $max = $n }
                }
            }
        }
    }
    return ('{0:0000}' -f ($max + 1))
}

function Get-PlansDir {
    # Plan 0018 D2: the top-level `plansDir`, as a full path. '' when the project has none, or keeps its
    # plans under each repo's name (`{repo}`) - the two shapes `plans` and `plans file` refuse.
    param($Ctx)
    if (-not $Ctx -or -not $Ctx.Config) { return '' }
    $prop = $Ctx.Config.PSObject.Properties['plansDir']
    if (-not $prop -or -not $prop.Value) { return '' }
    $dir = [string]$prop.Value
    if ($dir -match '\{repo\}') { return '' }
    return (Join-Path $Ctx.Root $dir)
}

function Get-PlanFolders {
    # Plan 0018 D1: the open plan folders and the filed ones, one plan.md each.
    param([string]$PlansDir)
    $open = @()
    $done = @()
    if ($PlansDir -and (Test-Path -LiteralPath $PlansDir)) {
        $open = @(Get-ChildItem -LiteralPath $PlansDir -Directory -ErrorAction SilentlyContinue |
            Where-Object { $_.Name -ne 'done' } |
            ForEach-Object { Join-Path $_.FullName 'plan.md' } |
            Where-Object { Test-Path -LiteralPath $_ })
        $doneDir = Join-Path $PlansDir 'done'
        if (Test-Path -LiteralPath $doneDir) {
            $done = @(Get-ChildItem -LiteralPath $doneDir -Directory -ErrorAction SilentlyContinue |
                ForEach-Object { Join-Path $_.FullName 'plan.md' } |
                Where-Object { Test-Path -LiteralPath $_ })
        }
    }
    return [pscustomobject]@{ Open = @($open); Done = @($done) }
}

function Get-PlanBaseBranch {
    # Plan 0018 D7: the run's own base branch, else the first of main, master that the repo has.
    param([string]$RepoPath, [string]$Base)
    if ($Base -and (Test-GitBranchExists $RepoPath $Base)) { return $Base }
    foreach ($candidate in @('main', 'master')) {
        if (Test-GitBranchExists $RepoPath $candidate) { return $candidate }
    }
    return ''
}

function Test-PlanMerged {
    # Plan 0018 D7: a plan is merged when every repo of its header (else of its run) shows its branch gone into
    # the base branch - by the tip being an ancestor of the base and not the base itself, or by a merge commit
    # on the base that names the branch or `plan NNNN`. $false whenever the run or the base is unknown.
    param($Ctx, $Header, $RunState)
    if (-not $Ctx -or -not $Header -or -not $RunState) { return $false }
    $repos = @($Header.Repos | Where-Object { $_ })
    if (-not $repos.Count) { $repos = @(Get-RunRepos $RunState) }
    if (-not $repos.Count) { return $false }

    $branch = [string]$Header.Branch
    $number = [string]$Header.Number
    $known = 0
    foreach ($repo in $repos) {
        $rec = Get-RepoRunState $RunState $repo
        $baseSha = ''
        $base = ''
        if ($rec -and $rec.PSObject.Properties['baseSha']) { $baseSha = [string]$rec.baseSha }
        if ($rec -and $rec.PSObject.Properties['baseBranch']) { $base = [string]$rec.baseBranch }
        if (-not $baseSha -and $RunState.PSObject.Properties['baseSha']) { $baseSha = [string]$RunState.baseSha }
        if (-not $base -and $RunState.PSObject.Properties['baseBranch']) { $base = [string]$RunState.baseBranch }
        $repoPath = Get-RepoPath $Ctx $repo
        if (-not (Test-Path -LiteralPath $repoPath)) { return $false }
        $baseBranch = Get-PlanBaseBranch -RepoPath $repoPath -Base $base
        if (-not $baseBranch) { return $false }
        if ($baseSha -or $base) { $known++ }

        $merged = $false
        $branchExists = ($branch -and (Test-GitBranchExists $repoPath $branch))
        if ($branchExists -and $baseSha) {
            $tip = (Invoke-Git $repoPath @('rev-parse', "refs/heads/$branch")).Stdout
            if ($tip -and $tip -ne $baseSha) {
                $ancestor = Invoke-Git $repoPath @('merge-base', '--is-ancestor', $tip, $baseBranch)
                if ($ancestor.Ok) { $merged = $true }
            }
        }
        if (-not $merged) {
            $grep = @('log', $baseBranch, '--merges', '--format=%s', '-i')
            if ($branch) { $grep += "--grep=$branch" }
            if ($number) { $grep += "--grep=plan $number" }
            $log = Invoke-Git $repoPath $grep
            if ($log.Ok -and $log.Stdout) { $merged = $true }
        }
        if (-not $merged) { return $false }
    }

    return ($known -gt 0)
}

function Get-PlanState {
    # Plan 0018 D8: one state per open plan, the run's own status first and git only for a `Verified` run.
    param($Ctx, $Header)
    if (-not $Header -or -not $Header.Path) { return 'no run yet' }
    $folder = Split-Path -Leaf (Split-Path -Parent $Header.Path)
    $taskJson = Join-Path (Join-Path $Ctx.RunsDir $folder) 'task.json'
    if (-not (Test-Path -LiteralPath $taskJson)) { return 'no run yet' }

    $state = $null
    try { $state = Get-Content -LiteralPath $taskJson -Raw -Encoding UTF8 | ConvertFrom-Json } catch { return 'no run yet' }
    if (-not $state) { return 'no run yet' }
    $status = [string]$state.status

    if ($status -eq 'Verified') {
        if (Test-PlanMerged -Ctx $Ctx -Header $Header -RunState $state) { return 'merged, not closed' }
        return 'verified, not merged'
    }

    if ($status -eq 'Approved' -or $status -eq 'Implemented') {
        $count = 0
        if ($state.PSObject.Properties['phaseCount'] -and $null -ne $state.phaseCount) { $count = [int]$state.phaseCount }
        $n = 0
        if ($state.PSObject.Properties['phases'] -and $state.phases) {
            $last = @($state.phases)[-1]
            if ($last -and $last.PSObject.Properties['phase']) { $n = [int]$last.phase }
        }
        if ($count -gt 0 -and $n -gt $count) { $n = $count }
        if ($count -gt 0) { return "in run: $status - phase $n of $count done" }
        if ($n -gt 0) { return "in run: $status - phase $n done" }
    }

    return "in run: $status"
}

function Get-PlanLinks {
    # Plan 0018 D3: every link target in a plan file - Markdown `](target)`, HTML href="..." and src="...".
    # Skipped: a URI scheme, `#` and `/`; Markdown also skips fenced blocks and inline code spans. The span
    # is the target itself, so a rewrite replaces only those characters.
    param([string]$File, [string]$Text)
    if (-not $File -or -not $Text) { return @() }
    $isMd = ([string]$File) -match '(?i)\.md$'
    $fences = @()
    if ($isMd) { $fences = @([regex]::Matches($Text, '(?ms)^```.*?^```')) }

    $patterns = if ($isMd) { @('\]\(([^)\s]+)') } else { @('(?:href|src)\s*=\s*"([^"]+)"') }
    $links = @()
    foreach ($pattern in $patterns) {
        foreach ($m in [regex]::Matches($Text, $pattern)) {
            $g = $m.Groups[1]
            $target = $g.Value
            if (-not $target) { continue }
            if ($target -match '^[A-Za-z][A-Za-z0-9+.-]*:') { continue }
            if ($target.StartsWith('#') -or $target.StartsWith('/')) { continue }
            $inFence = $false
            foreach ($f in $fences) {
                if ($m.Index -ge $f.Index -and ($m.Index + $m.Length) -le ($f.Index + $f.Length)) { $inFence = $true; break }
            }
            if ($inFence) { continue }
            if ($isMd) {
                $lineStart = $Text.LastIndexOf("`n", [Math]::Max(0, $m.Index - 1)) + 1
                $lineEnd = $Text.IndexOf("`n", $m.Index)
                if ($lineEnd -lt 0) { $lineEnd = $Text.Length }
                $inCode = $false
                foreach ($c in [regex]::Matches($Text.Substring($lineStart, $lineEnd - $lineStart), '`[^`]*`')) {
                    $cs = $c.Index + $lineStart
                    if ($cs -le $m.Index -and ($cs + $c.Length) -ge ($m.Index + $m.Length)) { $inCode = $true; break }
                }
                if ($inCode) { continue }
            }
            $links += [pscustomobject]@{ Start = $g.Index; Length = $g.Length; Target = $target }
        }
    }
    return $links
}

function Test-PlanPathUnder {
    # True when $Path is $Dir or sits inside it (case-insensitive on Windows paths).
    param([string]$Path, [string]$Dir)
    if (-not $Path -or -not $Dir) { return $false }
    $p = [System.IO.Path]::GetFullPath($Path)
    $d = [System.IO.Path]::GetFullPath($Dir).TrimEnd('\', '/')
    if ($p.Equals($d, [StringComparison]::OrdinalIgnoreCase)) { return $true }
    return $p.StartsWith($d + [System.IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)
}

function Get-RelativePlanPath {
    # A forward-slash relative path from one directory to a full path (`..` segments, no drive). A local
    # implementation: .NET Framework (Windows PowerShell 5.1) has no Path.GetRelativePath.
    param([string]$FromDir, [string]$ToPath)
    $from = @([System.IO.Path]::GetFullPath($FromDir) -split '[\\/]+' | Where-Object { $_ })
    $to = @([System.IO.Path]::GetFullPath($ToPath) -split '[\\/]+' | Where-Object { $_ })
    $i = 0
    while ($i -lt $from.Count -and $i -lt $to.Count -and $from[$i] -eq $to[$i]) { $i++ }
    $parts = @()
    for ($j = $i; $j -lt $from.Count; $j++) { $parts += '..' }
    for ($j = $i; $j -lt $to.Count; $j++) { $parts += $to[$j] }
    if (-not $parts.Count) { return '.' }
    return ($parts -join '/')
}

function Move-PlanToDone {
    # Plan 0018 D2-D6: move one Done/Dropped plan folder into plans/done/ and fix every link to and from it.
    # Nothing is written before every rewrite is known good; a link that was already broken is rewritten the
    # same way and does not block. Nothing is committed.
    param($Ctx, [string]$Number)
    $result = [pscustomobject]@{
        Moved = $false; Old = ''; New = ''; Inside = 0; Incoming = 0; IncomingFiles = @()
        Broken = @(); AlreadyBroken = 0; Files = @(); Staged = $false
    }
    $plansDir = Get-PlansDir $Ctx
    if (-not $plansDir) { throw "this project keeps its plans under each repo's name or has no plansDir" }

    $folders = Get-PlanFolders $plansDir
    $key = '^' + [regex]::Escape($Number) + '-'
    $open = @($folders.Open | Where-Object { (Split-Path -Leaf (Split-Path -Parent $_)) -match $key })
    if (-not $open.Count) {
        if (@($folders.Done | Where-Object { (Split-Path -Leaf (Split-Path -Parent $_)) -match $key }).Count) {
            throw "plan $Number is already in plans/done/"
        }
        throw "no open plan $Number in $plansDir"
    }
    if ($open.Count -gt 1) { throw "more than one open plan $Number in $plansDir" }

    $oldPlan = $open[0]
    $oldDir = Split-Path -Parent $oldPlan
    $header = Read-PlanHeader $oldPlan
    if (@('Done', 'Dropped') -notcontains $header.Status) {
        throw "plan $Number is '$($header.Status)', not Done or Dropped; nothing was moved"
    }

    $folderName = Split-Path -Leaf $oldDir
    $doneRoot = Join-Path $plansDir 'done'
    $newDir = Join-Path $doneRoot $folderName
    if (Test-Path -LiteralPath $newDir) { throw "$newDir already exists; nothing was moved" }

    # D3: every .md and .html file git tracks in the repo that holds plansDir (no git: under .orchestra/),
    # plus the files inside the moving folder.
    $repoRoot = ''
    if (Test-IsGitRepo $plansDir) {
        $top = Invoke-Git $plansDir @('rev-parse', '--show-toplevel')
        if ($top.Ok -and $top.Stdout) { $repoRoot = $top.Stdout }
    }
    $scan = @()
    if ($repoRoot) {
        $tracked = Invoke-Git $repoRoot @('ls-files', '--', '*.md', '*.html')
        $scan = @($tracked.Stdout -split "`n" | Where-Object { $_.Trim() } | ForEach-Object { Join-Path $repoRoot $_.Trim() })
    } else {
        $orch = Join-Path $Ctx.Root '.orchestra'
        if (Test-Path -LiteralPath $orch) {
            $scan = @(Get-ChildItem -LiteralPath $orch -Recurse -File -ErrorAction SilentlyContinue |
                Where-Object { $_.Extension -in @('.md', '.html') } | ForEach-Object { $_.FullName })
        }
    }
    $insideFiles = @(Get-ChildItem -LiteralPath $oldDir -Recurse -File -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName })
    $files = @(@($scan) + @($insideFiles) | Where-Object { $_ } | Sort-Object -Unique)

    $edits = @()
    $already = 0
    foreach ($f in $files) {
        if (-not (Test-Path -LiteralPath $f)) { continue }
        $bytes = [System.IO.File]::ReadAllBytes($f)
        $hasBom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
        $text = [System.Text.Encoding]::UTF8.GetString($bytes)
        if ($hasBom -and $text.Length -and $text[0] -eq [char]0xFEFF) { $text = $text.Substring(1) }
        $links = @(Get-PlanLinks -File $f -Text $text)
        if (-not $links.Count) { continue }

        $fileIn = Test-PlanPathUnder $f $oldDir
        $sub = if ($fileIn) { $f.Substring($oldDir.Length).TrimStart('\', '/') } else { '' }
        $newFile = if ($fileIn) { Join-Path $newDir $sub } else { $f }
        $newFileDir = Split-Path -Parent $newFile
        $spans = @()
        foreach ($link in $links) {
            $split = [regex]::Match($link.Target, '^([^#?]*)([#?].*)$')
            $pathPart = if ($split.Success) { $split.Groups[1].Value } else { $link.Target }
            $suffix = if ($split.Success) { $split.Groups[2].Value } else { '' }
            $decoded = [System.Uri]::UnescapeDataString($pathPart)
            if (-not $decoded) { continue }
            # A placeholder such as `roles/<Repo>/README.md` is not a path (.NET Framework throws on `<`, `|`,
            # `*`): it cannot point into the moving folder, so it is left as it is.
            try { $resolved = [System.IO.Path]::GetFullPath((Join-Path (Split-Path -Parent $f) $decoded)) }
            catch [System.ArgumentException], [System.NotSupportedException] { continue }
            $targetIn = Test-PlanPathUnder $resolved $oldDir
            if ($fileIn -eq $targetIn) { continue }

            $existsBefore = Test-Path -LiteralPath $resolved
            if (-not $existsBefore) { $already++ }
            $newTargetFull = if ($targetIn) {
                Join-Path $newDir ($resolved.Substring($oldDir.Length).TrimStart('\', '/'))
            } else { $resolved }

            $rel = Get-RelativePlanPath $newFileDir $newTargetFull
            # A folder link (`../prompts/Ui/`) keeps its trailing slash; the check compares without it.
            if ($pathPart -match '[\\/]$' -and $rel -ne '.') { $rel += '/' }
            if ($pathPart -match '%20') { $rel = $rel -replace ' ', '%20' }
            $check = [System.IO.Path]::GetFullPath((Join-Path $newFileDir ([System.Uri]::UnescapeDataString($rel))))
            if (-not $check.TrimEnd('\', '/').Equals($newTargetFull.TrimEnd('\', '/'), [StringComparison]::OrdinalIgnoreCase)) {
                $result.Broken += ("{0}: {1}" -f $f, $link.Target)
                continue
            }

            $newTarget = $rel + $suffix
            if ($newTarget -eq $link.Target) { continue }
            if ($fileIn) { $result.Inside++ } else {
                $result.Incoming++
                if ($result.IncomingFiles -notcontains $f) { $result.IncomingFiles += $f }
            }
            $spans += [pscustomobject]@{ Start = $link.Start; Length = $link.Length; Text = $newTarget }
        }
        if ($spans.Count) {
            $edits += [pscustomobject]@{ Old = $f; New = $newFile; Text = $text; Spans = @($spans); Bom = $hasBom }
        }
    }

    if ($result.Broken.Count) { return $result }

    if (-not (Test-Path -LiteralPath $doneRoot)) { New-Item -ItemType Directory -Force -Path $doneRoot | Out-Null }
    if ($repoRoot) {
        $relOld = ($oldDir.Substring($repoRoot.Length).TrimStart('\', '/') -replace '\\', '/')
        $relNew = ($newDir.Substring($repoRoot.Length).TrimStart('\', '/') -replace '\\', '/')
        $mv = Invoke-Git $repoRoot @('mv', '--', $relOld, $relNew)
        if (-not $mv.Ok) { throw "git mv failed: $($mv.Stderr)" }
        $result.Staged = $true
    } else {
        Move-Item -LiteralPath $oldDir -Destination $newDir
    }

    $written = @()
    foreach ($e in $edits) {
        $text = $e.Text
        foreach ($span in @($e.Spans | Sort-Object -Property Start -Descending)) {
            $text = $text.Substring(0, $span.Start) + $span.Text + $text.Substring($span.Start + $span.Length)
        }
        [System.IO.File]::WriteAllText($e.New, $text, (New-Object System.Text.UTF8Encoding($e.Bom)))
        $written += $e.New
    }
    if ($repoRoot -and $written.Count) {
        $paths = @($written | ForEach-Object { ($_.Substring($repoRoot.Length).TrimStart('\', '/') -replace '\\', '/') })
        [void](Invoke-Git $repoRoot (@('add', '--') + $paths))
    }

    $result.Moved = $true
    $result.Old = $oldDir
    $result.New = $newDir
    $result.Files = @($written)
    $result.AlreadyBroken = $already
    return $result
}
