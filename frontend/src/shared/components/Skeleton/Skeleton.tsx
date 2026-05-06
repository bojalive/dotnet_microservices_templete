import { clsx } from 'clsx';

interface SkeletonProps {
  className?: string;
  width?: string | number;
  height?: string | number;
  variant?: 'text' | 'rect' | 'circle';
}

export function Skeleton({ className, width, height, variant = 'rect' }: SkeletonProps) {
  return (
    <div
      className={clsx('skeleton', `skeleton--${variant}`, className)}
      style={{ width, height }}
    />
  );
}

export function SkeletonTable({ rows = 5, cols = 4 }: { rows?: number; cols?: number }) {
  return (
    <div className="skeleton-table">
      {Array.from({ length: rows }).map((_, i) => (
        <div key={i} className="skeleton-table__row">
          {Array.from({ length: cols }).map((_, j) => (
            <Skeleton key={j} variant="text" height={16} />
          ))}
        </div>
      ))}
    </div>
  );
}
