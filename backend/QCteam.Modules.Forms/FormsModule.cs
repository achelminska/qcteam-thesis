using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Forms.Features.InspectionTypes;
using QCteam.Modules.Forms.Features.InspectionTypes.CreateInspectionType;
using QCteam.Modules.Forms.Features.InspectionTypes.GetInspectionType;
using QCteam.Modules.Forms.Features.InspectionTypes.ListInspectionTypes;
using QCteam.Modules.Forms.Features.InspectionTypes.SetInspectionTypeActive;
using QCteam.Modules.Forms.Features.InspectionTypes.UpdateInspectionType;

namespace QCteam.Modules.Forms;

// Rejestracja wszystkiego, co należy do modułu Forms. Program.cs woła tylko AddFormsModule().
public static class FormsModule
{
    public static IServiceCollection AddFormsModule(this IServiceCollection services)
    {
        // InspectionTypes
        services.AddScoped<IInspectionTypeService, InspectionTypeService>();
        services.AddScoped<CreateInspectionTypeHandler>();
        services.AddScoped<GetInspectionTypeHandler>();
        services.AddScoped<ListInspectionTypesHandler>();
        services.AddScoped<UpdateInspectionTypeHandler>();
        services.AddScoped<SetInspectionTypeActiveHandler>();

        return services;
    }
}
