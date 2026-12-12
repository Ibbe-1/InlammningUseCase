import { useCallback, useEffect, useState } from 'react'
import { ApiFel } from './klient'

interface Tillstånd<T> {
  data: T | null
  laddar: boolean
  fel: ApiFel | null
  laddaOm: () => void
}

/**
 * Laddnings- och feltillstånd på ett ställe. Uppgiften kräver att vyerna har
 * båda, och tre vyer som var för sig kommer ihåg att sätta `laddar = false` i
 * en `finally` är tre chanser att glömma det.
 */
export function useHämta<T>(hämta: () => Promise<T>, beroenden: unknown[] = []): Tillstånd<T> {
  const [data, setData] = useState<T | null>(null)
  const [laddar, setLaddar] = useState(true)
  const [fel, setFel] = useState<ApiFel | null>(null)
  const [version, setVersion] = useState(0)

  const laddaOm = useCallback(() => setVersion((v) => v + 1), [])

  useEffect(() => {
    let avbruten = false
    setLaddar(true)
    setFel(null)

    hämta()
      .then((resultat) => {
        if (!avbruten) setData(resultat)
      })
      .catch((e: unknown) => {
        if (avbruten) return
        setFel(e instanceof ApiFel ? e : new ApiFel(0, 'Kunde inte nå servern.'))
      })
      .finally(() => {
        if (!avbruten) setLaddar(false)
      })

    return () => {
      avbruten = true
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [...beroenden, version])

  return { data, laddar, fel, laddaOm }
}
