import { useCallback, useEffect, useState } from 'react'

const secondsUntil = (until: number) => Math.max(0, Math.ceil((until - Date.now()) / 1000))

// Call start(seconds); secondsLeft then goes down every second
export function useCountdown() {
  const [until, setUntil] = useState<number | null>(null)
  const [secondsLeft, setSecondsLeft] = useState(0)

  const start = useCallback((seconds: number) => {
    setUntil(seconds > 0 ? Date.now() + seconds * 1000 : null)
    setSecondsLeft(seconds)
  }, [])

  useEffect(() => {
    if (until === null) return
    // counted from the end time, so it stays right even if the browser slows the timer down
    const timer = setInterval(() => setSecondsLeft(secondsUntil(until)), 1000)
    return () => clearInterval(timer)
  }, [until])

  return { secondsLeft, start }
}

// 872 -> "14:32"
export const formatMinutes = (seconds: number) => `${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, '0')}`
