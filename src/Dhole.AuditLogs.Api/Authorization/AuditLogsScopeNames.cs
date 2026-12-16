namespace Dhole.AuditLogs.Api.Authorization;

internal static class AuditLogsScopeNames
{
    public const string EventsList = "dhole.auditlogs.events.view";
    public const string EventsSummary = "dhole.auditlogs.events.view-summary";
    public const string EntityHistory = "dhole.auditlogs.entity-history.view";
    public const string UserHistory = "dhole.auditlogs.user-history.view";
    public const string CorrelationHistory = "dhole.auditlogs.correlation-history.view";
    public const string PricingHistory = "dhole.auditlogs.pricing-rate-history.view";
    public const string EventDetail = "dhole.auditlogs.events.view-detail";
    public const string EventsView = "auditlogs.events.view";
    public const string EventsExport = "auditlogs.events.export";
    public const string EntityHistoryView = "auditlogs.entity-history.view";
    public const string UserHistoryView = "auditlogs.user-history.view";

    // Permite mostrar el historial de una cotización dentro de Pricing sin
    // conceder acceso al módulo completo de auditoría.
    public const string PricingRateView = "pricing.rate.view";
}
