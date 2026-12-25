using Microsoft.Extensions.DependencyInjection;
using QCteam.Modules.Forms.Features.EffectiveForms;
using QCteam.Modules.Forms.Features.EffectiveForms.GetEffectiveForm;
using QCteam.Modules.Forms.Features.FormFields;
using QCteam.Modules.Forms.Features.FormFields.CreateFormField;
using QCteam.Modules.Forms.Features.FormFields.DeleteFormField;
using QCteam.Modules.Forms.Features.FormFields.UpdateFormField;
using QCteam.Modules.Forms.Features.FormModuleDefects;
using QCteam.Modules.Forms.Features.FormModuleDefects.CreateFormModuleDefect;
using QCteam.Modules.Forms.Features.FormModuleDefects.DeleteFormModuleDefect;
using QCteam.Modules.Forms.Features.FormModuleDefects.UpdateFormModuleDefect;
using QCteam.Modules.Forms.Features.FormModules;
using QCteam.Modules.Forms.Features.FormModules.CreateFormModule;
using QCteam.Modules.Forms.Features.FormModules.DeleteFormModule;
using QCteam.Modules.Forms.Features.FormModules.UpdateFormModule;
using QCteam.Modules.Forms.Features.FormTemplates;
using QCteam.Modules.Forms.Features.FormTemplates.CreateFormTemplate;
using QCteam.Modules.Forms.Features.FormTemplates.GetFormTemplate;
using QCteam.Modules.Forms.Features.FormTemplates.ListFormTemplates;
using QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateActive;
using QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateOverrides;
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

        // FormTemplates
        services.AddScoped<IFormTemplateService, FormTemplateService>();
        services.AddScoped<CreateFormTemplateHandler>();
        services.AddScoped<GetFormTemplateHandler>();
        services.AddScoped<ListFormTemplatesHandler>();
        services.AddScoped<SetFormTemplateActiveHandler>();
        services.AddScoped<SetFormTemplateOverridesHandler>();

        // FormModules
        services.AddScoped<IFormModuleService, FormModuleService>();
        services.AddScoped<CreateFormModuleHandler>();
        services.AddScoped<UpdateFormModuleHandler>();
        services.AddScoped<DeleteFormModuleHandler>();

        // FormModuleDefects
        services.AddScoped<IFormModuleDefectService, FormModuleDefectService>();
        services.AddScoped<CreateFormModuleDefectHandler>();
        services.AddScoped<UpdateFormModuleDefectHandler>();
        services.AddScoped<DeleteFormModuleDefectHandler>();

        // FormFields
        services.AddScoped<IFormFieldService, FormFieldService>();
        services.AddScoped<CreateFormFieldHandler>();
        services.AddScoped<UpdateFormFieldHandler>();
        services.AddScoped<DeleteFormFieldHandler>();

        // EffectiveForms
        services.AddScoped<IEffectiveFormService, EffectiveFormService>();
        services.AddScoped<GetEffectiveFormHandler>();

        return services;
    }
}
