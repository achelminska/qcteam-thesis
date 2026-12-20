import { ChevronDown } from 'lucide-react'
import type { SelectHTMLAttributes } from 'react'

// Lista rozwijana z wlasna strzalka (natywna siedzi przy samej krawedzi i wyglada inaczej w kazdej przegladarce).
// className dotyczy obudowy, wiec np. "mt-1 w-full" dziala tak jak przy zwyklym inpucie.
export default function SelectInput({ className = '', children, ...props }: SelectHTMLAttributes<HTMLSelectElement>) {
  return (
    <span className={`relative block ${className}`}>
      <select {...props} className="w-full appearance-none pr-9">
        {children}
      </select>
      <ChevronDown
        size={16}
        className="pointer-events-none absolute top-1/2 right-3 -translate-y-1/2 text-muted"
      />
    </span>
  )
}
