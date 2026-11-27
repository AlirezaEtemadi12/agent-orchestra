'use client';

import { useQuery } from '@tanstack/react-query';
import { useLocale } from 'next-intl';
import { apiClient } from '@/lib/api/client';
import type { Locale } from '@/lib/i18n/config';
import { useAppFormatter } from '@/lib/i18n/formatter';

type AppVersionResponse = {
  version: string;
  commit: string | null;
  builtAtUtc: string | null;
};

/// Plan 0019 D11: which build this is, at the bottom of the sidebar. A build from source has no build
/// time and says "local"; nothing is shown until the API answers.
export function AppVersion() {
  const locale = useLocale() as Locale;
  const formatter = useAppFormatter();
  const { data } = useQuery({
    queryKey: ['version'],
    queryFn: () => apiClient.get<AppVersionResponse>('version', locale),
    staleTime: Infinity,
  });

  if (!data) {
    return null;
  }

  const built = data.builtAtUtc === null ? 'local' : formatter.dateTime(data.builtAtUtc);

  return (
    <p
      className="mt-auto border-t border-sidebar-border pt-3 text-xs text-sidebar-foreground/60"
      title={data.commit ?? undefined}
    >
      {/* Only the number is LTR: a Persian date inside an LTR run comes out scrambled. */}
      <span data-ltr>{`v${data.version}`}</span>
      {' · '}
      <bdi>{built}</bdi>
    </p>
  );
}
