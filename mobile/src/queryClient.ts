import { QueryClient } from '@tanstack/react-query'

// Jeden wspólny klient: trzyma w pamięci pobrane dane (cache) i pilnuje ich odświeżania.
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      // Błąd z API (np. 404 albo brak sieci) pokazujemy od razu, bez ponawiania zapytania.
      retry: false,
    },
  },
})
