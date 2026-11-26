import { StatusChip } from '../../../components/page/Badges';
import { statusMeta } from '../statusMeta';
import type { RequestStatus } from '../types';

export function RequestStatusChip({
  status,
}: {
  status: RequestStatus;
}) {
  const meta = statusMeta[status];

  return (
    <StatusChip
      tone={meta.tone}
      label={meta.label}
      icon={meta.icon}
    />
  );
}
