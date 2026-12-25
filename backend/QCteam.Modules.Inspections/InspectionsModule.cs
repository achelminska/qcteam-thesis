using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Inspections.Features.Inspections;
using QCteam.Modules.Inspections.Features.Inspections.CancelInspection;
using QCteam.Modules.Inspections.Features.Inspections.CompleteInspection;
using QCteam.Modules.Inspections.Features.Inspections.CreateInspection;
using QCteam.Modules.Inspections.Features.Inspections.DeleteInspection;
using QCteam.Modules.Inspections.Features.Inspections.GetInspection;
using QCteam.Modules.Inspections.Features.Inspections.ListInspections;
using QCteam.Modules.Inspections.Features.Inspections.RestoreInspection;
using QCteam.Modules.Inspections.Features.Inspections.SaveInspection;

namespace QCteam.Modules.Inspections;

// Rejestracja wszystkiego, co należy do modułu Inspections. Program.cs woła tylko AddInspectionsModule().
public static class InspectionsModule
{
    public static IServiceCollection AddInspectionsModule(this IServiceCollection services)
    {
        services.AddScoped<IInspectionService, InspectionService>();
        services.AddScoped<CreateInspectionHandler>();
        services.AddScoped<GetInspectionHandler>();
        services.AddScoped<ListInspectionsHandler>();
        services.AddScoped<SaveInspectionHandler>();
        services.AddScoped<CompleteInspectionHandler>();
        services.AddScoped<CancelInspectionHandler>();
        services.AddScoped<DeleteInspectionHandler>();
        services.AddScoped<RestoreInspectionHandler>();

        return services;
    }
}
