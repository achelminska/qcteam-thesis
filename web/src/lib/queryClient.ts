import { QueryClient } from '@tanstack/react-query'

// Jeden wspólny klient: trzyma w pamięci pobrane dane (cache) i pilnuje ich odświeżania.
export const queryClient = new QueryClient({
  defaultOptions: {
    queries: {
      // Błąd z API (np. 404 albo 409) pokazujemy od razu, bez ponawiania zapytania.
      retry: false,
      // Dane odświeżamy po zapisie, a nie przy każdym powrocie do okna przeglądarki.
      refetchOnWindowFocus: false,
    },
  },
})
