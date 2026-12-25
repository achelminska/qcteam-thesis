namespace QCteam.SharedKernel.Http;

// Body dla PATCH, który włącza lub wyłącza rekord. Pole jest nullable, żeby pusty body {}
// nie zadziałał jak "false" i nie dezaktywował rekordu przez pomyłkę (handler zwraca wtedy 400).
public record SetActiveRequest(bool? IsActive);
