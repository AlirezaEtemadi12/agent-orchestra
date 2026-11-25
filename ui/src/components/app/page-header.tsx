import type { ReactNode } from 'react';

type PageHeaderProps = {
  title: string;
  /** Plan 0015 D19: the muted line under the title (a run's key). */
  subtitle?: ReactNode;
  description?: string;
  actions?: ReactNode;
};

export function PageHeader({ title, subtitle, description, actions }: PageHeaderProps) {
  return (
    <div className="flex flex-wrap items-start justify-between gap-3">
      <div className="space-y-1">
        <h1 className="text-xl font-semibold tracking-tight">{title}</h1>
        {subtitle ? <p className="text-sm text-muted-foreground">{subtitle}</p> : null}
        {description ? <p className="text-sm text-muted-foreground">{description}</p> : null}
      </div>
      {actions ? <div className="flex items-center gap-2">{actions}</div> : null}
    </div>
  );
}
