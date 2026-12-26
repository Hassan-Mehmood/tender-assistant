import { useEffect, useState } from 'react'

type Status = 'checking' | 'connected' | 'problem'

const messages: Record<Status, string> = {
  checking: 'Checking the .NET app and the database…',
  connected: 'The .NET app and the database are connected.',
  problem: "Can't reach the .NET app or the database. Check that both are running, then reload.",
}

export default function App() {
  const [status, setStatus] = useState<Status>('checking')

  useEffect(() => {
    const controller = new AbortController()

    fetch('/api/health', { signal: controller.signal })
      .then((response) => setStatus(response.ok ? 'connected' : 'problem'))
      .catch(() => {
        if (!controller.signal.aborted) setStatus('problem')
      })

    return () => controller.abort()
  }, [])

  return (
    <main>
      <h1>Tender Assistant</h1>
      <p role="status" data-status={status}>
        {messages[status]}
      </p>
    </main>
  )
}
