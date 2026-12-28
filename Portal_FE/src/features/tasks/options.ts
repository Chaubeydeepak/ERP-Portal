export type Option = { number: number; label: string }

// A task may point to a project or user that is not in the list (for example an inactive user).
// It is added, otherwise saving the form would silently remove it.
export function withCurrent(options: Option[], number: number | null | undefined, label: string | null | undefined) {
  return number && !options.some((o) => o.number === number) ? [...options, { number, label: label ?? String(number) }] : options
}
