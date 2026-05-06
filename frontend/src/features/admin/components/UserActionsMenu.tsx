import { useState } from 'react';
import type { AdminUser } from '../types';

interface Props {
  user: AdminUser;
  onDeactivate: () => void;
  onPromote: () => void;
}

export function UserActionsMenu({ user, onDeactivate, onPromote }: Props) {
  const [open, setOpen] = useState(false);

  return (
    <div className="actions-menu">
      <button className="btn btn--sm btn--ghost" onClick={() => setOpen(o => !o)}>
        ···
      </button>
      {open && (
        <div className="actions-menu__dropdown" onMouseLeave={() => setOpen(false)}>
          {user.isActive && (
            <button
              className="actions-menu__item actions-menu__item--danger"
              onClick={() => { onDeactivate(); setOpen(false); }}
            >
              Deactivate
            </button>
          )}
          {user.role !== 'Admin' && (
            <button
              className="actions-menu__item"
              onClick={() => { onPromote(); setOpen(false); }}
            >
              Promote to Admin
            </button>
          )}
        </div>
      )}
    </div>
  );
}
