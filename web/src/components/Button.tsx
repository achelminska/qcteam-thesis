import type { ButtonHTMLAttributes } from 'react'

// Wspólne wyglądy przycisków. Wszystko poza wyglądem (onClick, type, disabled...) leci prosto do <button>.
const variants = {
  primary: 'rounded-xl bg-ink px-4 py-2 text-sm font-medium text-white disabled:opacity-60',
  ghost: 'rounded-xl px-4 py-2 text-sm text-muted',
  link: 'text-muted',
  danger: 'font-medium text-bad',
}

type Props = ButtonHTMLAttributes<HTMLButtonElement> & { variant?: keyof typeof variants }

export default function Button({ variant = 'primary', className = '', ...rest }: Props) {
  return <button className={`${variants[variant]} ${className}`.trim()} {...rest} />
}
