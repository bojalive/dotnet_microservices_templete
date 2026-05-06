import { useRef, useEffect } from 'react';

interface SearchInputProps {
  value: string;
  onChange: (value: string) => void;
  placeholder?: string;
  autoFocus?: boolean;
  className?: string;
}

export function SearchInput({ value, onChange, placeholder = 'Search...', autoFocus, className }: SearchInputProps) {
  const ref = useRef<HTMLInputElement>(null);

  useEffect(() => {
    if (autoFocus) ref.current?.focus();
  }, [autoFocus]);

  return (
    <div className={`search-input ${className ?? ''}`}>
      <span className="search-input__icon">🔍</span>
      <input
        ref={ref}
        type="text"
        value={value}
        onChange={e => onChange(e.target.value)}
        placeholder={placeholder}
        className="search-input__field"
      />
      {value && (
        <button className="search-input__clear" onClick={() => onChange('')}>✕</button>
      )}
    </div>
  );
}
