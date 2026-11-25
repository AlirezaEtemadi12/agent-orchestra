'use client';

import { useTranslations } from 'next-intl';
import { Badge } from '@/components/ui/badge';
import type { FolderCheck, FolderCheckItem } from '../types';

export function CheckResult({ check }: { check: FolderCheck }) {
  const t = useTranslations('projects');

  // Plan 0015 D1/D2: what Orchestra needs is listed with found/missing; what an agent writes for itself
  // comes back only when it is there, so it is named under "Also found" and never called missing.
  const required = check.items.filter((item) => item.required);
  const found = check.items.filter((item) => !item.required && item.found);
  const rootRepo = check.repos.length === 1 && check.repos[0] === '.';

  const item = (entry: FolderCheckItem) => {
    const missing = entry.required && !entry.found;

    return (
      <li key={entry.name} className="flex items-center justify-between gap-2 text-sm">
        <span data-ltr>
          {entry.name}
          {entry.inEachRepo ? <span className="ms-2 text-xs text-muted-foreground">{t('form.inEachRepo')}</span> : null}
          {entry.name === 'orchestrator/' ? (
            <span className="ms-2 text-xs text-muted-foreground">{t('form.oldLayout')}</span>
          ) : null}
        </span>
        <Badge variant={missing ? 'outline' : 'secondary'}>{missing ? t('missing') : t('found')}</Badge>
      </li>
    );
  };

  return (
    <div className="space-y-3 rounded-xl border bg-card/40 p-4">
      {check.isReady ? <p className="text-sm font-medium text-emerald-600 dark:text-emerald-400">{t('form.ready')}</p> : null}

      <ul className="grid gap-2 sm:grid-cols-2">{required.map(item)}</ul>

      {found.length > 0 ? (
        <div className="space-y-2">
          <h3 className="text-xs font-medium text-muted-foreground">{t('form.alsoFound')}</h3>
          <ul className="grid gap-2 sm:grid-cols-2">{found.map(item)}</ul>
          <p className="text-xs text-muted-foreground">{t('form.alsoFoundNote')}</p>
        </div>
      ) : null}

      {check.repos.length > 0 ? (
        rootRepo ? (
          <p className="text-xs text-muted-foreground">{t('form.rootIsRepo')}</p>
        ) : (
          <p className="text-xs text-muted-foreground" data-ltr>
            {check.repos.join(', ')}
          </p>
        )
      ) : null}
    </div>
  );
}
