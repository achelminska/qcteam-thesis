using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.EffectiveForms;

namespace Tests.Unit;

public class EffectiveFormBuilderTests
{
    private static FormTemplate Template(FormTemplateScope scope, FormTemplateOverrides? overrides = null) =>
        new() { Id = Guid.NewGuid(), Scope = scope, Overrides = overrides ?? new FormTemplateOverrides() };

    private static FormModule Module(FormTemplate template, string name, int sortOrder = 0) =>
        new() { Id = Guid.NewGuid(), TemplateId = template.Id, Name = name, SortOrder = sortOrder };

    private static FormField Field(FormModule module, string label, int sortOrder = 0) =>
        new() { Id = Guid.NewGuid(), ModuleId = module.Id, Type = FieldType.Text, Label = label, SortOrder = sortOrder };

    private static FormLayer Layer(FormTemplate template, FormModule[] modules, FormField[]? fields = null, FormModuleDefect[]? defects = null) =>
        new(template, modules.ToList(), (fields ?? []).ToList(), (defects ?? []).ToList());

    [Fact]
    public void Build_GlobalOnly_ReturnsItsModulesAndFields()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var field = Field(module, "Colour");

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(), [Layer(global, [module], [field])]);

        Assert.Equal(new List<Guid> { global.Id }, form.TemplateIds);
        Assert.Equal("Quality", Assert.Single(form.Modules).Name);
        Assert.Equal("Colour", Assert.Single(form.Modules[0].Fields).Label);
    }

    [Fact]
    public void Build_LayerBelow_AddsItsOwnModules()
    {
        var global = Template(FormTemplateScope.Global);
        var category = Template(FormTemplateScope.Category);
        var globalModule = Module(global, "Quality", 0);
        var categoryModule = Module(category, "Bananas only", 1);

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [globalModule]), Layer(category, [categoryModule])]);

        Assert.Equal(new[] { "Quality", "Bananas only" }, form.Modules.Select(m => m.Name));
    }

    [Fact]
    public void Build_HiddenField_IsRemoved()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var kept = Field(module, "Colour");
        var hidden = Field(module, "Smell");
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides { Hidden = { hidden.Id } });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [kept, hidden]), Layer(product, [])]);

        Assert.Equal("Colour", Assert.Single(form.Modules[0].Fields).Label);
    }

    [Fact]
    public void Build_HiddenModule_RemovesItsFieldsToo()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var field = Field(module, "Colour");
        var category = Template(FormTemplateScope.Category, new FormTemplateOverrides { Hidden = { module.Id } });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [field]), Layer(category, [])]);

        Assert.Empty(form.Modules);
    }

    [Fact]
    public void Build_InactiveField_IsLeftOut()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var field = Field(module, "Colour");
        field.IsActive = false;

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(), [Layer(global, [module], [field])]);

        Assert.Empty(form.Modules[0].Fields);
    }

    [Fact]
    public void Build_FieldOverride_ChangesRequiredAndOrder()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var first = Field(module, "A", 0);
        var second = Field(module, "B", 1);
        var category = Template(FormTemplateScope.Category, new FormTemplateOverrides
        {
            Fields = { [second.Id] = new FieldOverride { Required = true, SortOrder = 0 } }
        });
        category.Overrides.Fields[first.Id] = new FieldOverride { SortOrder = 5 };

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [first, second]), Layer(category, [])]);

        var fields = form.Modules[0].Fields;
        Assert.Equal(new[] { "B", "A" }, fields.Select(f => f.Label));
        Assert.True(fields[0].Required);
    }

    [Fact]
    public void Build_LowerLayerOverride_WinsOverUpperOne()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var field = Field(module, "Colour");
        var category = Template(FormTemplateScope.Category, new FormTemplateOverrides
        {
            Fields = { [field.Id] = new FieldOverride { Required = true, AllowPhotos = true } }
        });
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides
        {
            Fields = { [field.Id] = new FieldOverride { Required = false } }
        });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [field]), Layer(category, []), Layer(product, [])]);

        var result = form.Modules[0].Fields[0];
        Assert.False(result.Required);
        Assert.True(result.AllowPhotos);
    }

    [Fact]
    public void Build_SpecificationById_ClearsSpecificationName()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var field = Field(module, "Brix");
        field.Type = FieldType.Number;
        field.SpecName = "Brix";
        var specificationId = Guid.NewGuid();
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides
        {
            Fields = { [field.Id] = new FieldOverride { SpecificationId = specificationId } }
        });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [field]), Layer(product, [])]);

        var result = form.Modules[0].Fields[0];
        Assert.Equal(specificationId, result.SpecificationId);
        Assert.Null(result.SpecName);
    }

    [Fact]
    public void Build_ModuleOverride_ChangesOrder()
    {
        var global = Template(FormTemplateScope.Global);
        var first = Module(global, "First", 0);
        var second = Module(global, "Second", 1);
        var category = Template(FormTemplateScope.Category, new FormTemplateOverrides
        {
            Fields = { [first.Id] = new FieldOverride { SortOrder = 9 } }
        });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [first, second]), Layer(category, [])]);

        Assert.Equal(new[] { "Second", "First" }, form.Modules.Select(m => m.Name));
    }

    [Fact]
    public void Build_DefectGroupOverride_ChangesOrderAndHidden_IsRemoved()
    {
        var global = Template(FormTemplateScope.Global);
        var module = Module(global, "Quality");
        var moved = new FormModuleDefect { Id = Guid.NewGuid(), ModuleId = module.Id, DefectTypeId = Guid.NewGuid(), SortOrder = 0 };
        var gone = new FormModuleDefect { Id = Guid.NewGuid(), ModuleId = module.Id, DefectTypeId = Guid.NewGuid(), SortOrder = 1 };
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides
        {
            Hidden = { gone.Id },
            Fields = { [moved.Id] = new FieldOverride { SortOrder = 4 } }
        });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], null, [moved, gone]), Layer(product, [])]);

        var group = Assert.Single(form.Modules[0].Defects);
        Assert.Equal(moved.Id, group.Id);
        Assert.Equal(4, group.SortOrder);
    }

    [Fact]
    public void Build_Tolerances_LowestLayerWins()
    {
        var defectId = Guid.NewGuid();
        var global = Template(FormTemplateScope.Global);
        var category = Template(FormTemplateScope.Category, new FormTemplateOverrides
        {
            Tolerances = { new ToleranceOverride { DefectTypeId = defectId, Tolerance = 10 } }
        });
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides
        {
            Tolerances = { new ToleranceOverride { DefectTypeId = defectId, Tolerance = 3 } }
        });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, []), Layer(category, []), Layer(product, [])]);

        var tolerance = Assert.Single(form.Tolerances);
        Assert.Equal(3, tolerance.Tolerance);
    }

    [Fact]
    public void Build_ExtendingModule_AddsFieldsToTheModuleAbove()
    {
        var global = Template(FormTemplateScope.Global);
        var category = Template(FormTemplateScope.Category);
        var module = Module(global, "Quality");
        var extension = Module(category, "Quality");
        extension.ExtendsModuleId = module.Id;
        var own = Field(module, "Colour", 0);
        var added = Field(extension, "Ripeness", 1);

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module], [own]), Layer(category, [extension], [added])]);

        var merged = Assert.Single(form.Modules);
        Assert.Equal(new[] { "Colour", "Ripeness" }, merged.Fields.Select(f => f.Label));
    }

    [Fact]
    public void Build_ExtendingHiddenModule_AddsNothing()
    {
        var global = Template(FormTemplateScope.Global);
        var category = Template(FormTemplateScope.Category);
        var module = Module(global, "Quality");
        var extension = Module(category, "Quality");
        extension.ExtendsModuleId = module.Id;
        var added = Field(extension, "Ripeness");
        var product = Template(FormTemplateScope.Product, new FormTemplateOverrides { Hidden = { module.Id } });

        var form = EffectiveFormBuilder.Build(Guid.NewGuid(),
            [Layer(global, [module]), Layer(category, [extension], [added]), Layer(product, [])]);

        Assert.Empty(form.Modules);
    }
}
