using QCteam.Modules.Forms.Domain;
using QCteam.Modules.Forms.Features.FormTemplates.SetFormTemplateOverrides;

namespace Tests.Unit;

public class SetFormTemplateOverridesHandlerTests
{
    private static async Task<(bool Success, bool Called)> RunAsync(FormTemplateOverrides overrides)
    {
        var fake = new FakeFormTemplateService();

        var result = await new SetFormTemplateOverridesHandler(fake).HandleAsync(Guid.NewGuid(), overrides);

        return (result.IsSuccess, fake.Called);
    }

    [Fact]
    public async Task Set_Empty_ReturnsSuccess()
    {
        var (success, called) = await RunAsync(new FormTemplateOverrides());

        Assert.True(success);
        Assert.True(called);
    }

    [Fact]
    public async Task Set_HiddenFieldsAndTolerance_ReturnsSuccess()
    {
        var overrides = new FormTemplateOverrides
        {
            Hidden = { Guid.NewGuid() },
            Fields = { [Guid.NewGuid()] = new FieldOverride { Required = true, SortOrder = 2 } },
            Tolerances = { new ToleranceOverride { DefectTypeId = Guid.NewGuid(), Tolerance = 5 } }
        };

        var (success, _) = await RunAsync(overrides);

        Assert.True(success);
    }

    [Fact]
    public async Task Set_MissingParts_ReturnsValidationError()
    {
        var (success, called) = await RunAsync(new FormTemplateOverrides { Hidden = null! });

        Assert.False(success);
        Assert.False(called);
    }

    [Fact]
    public async Task Set_EmptyElementId_ReturnsValidationError()
    {
        var (success, called) = await RunAsync(new FormTemplateOverrides { Hidden = { Guid.Empty } });

        Assert.False(success);
        Assert.False(called);
    }

    [Fact]
    public async Task Set_NegativeSortOrder_ReturnsValidationError()
    {
        var overrides = new FormTemplateOverrides { Fields = { [Guid.NewGuid()] = new FieldOverride { SortOrder = -1 } } };

        var (success, called) = await RunAsync(overrides);

        Assert.False(success);
        Assert.False(called);
    }

    [Fact]
    public async Task Set_SpecificationByIdAndName_ReturnsValidationError()
    {
        var overrides = new FormTemplateOverrides
        {
            Fields = { [Guid.NewGuid()] = new FieldOverride { SpecificationId = Guid.NewGuid(), SpecName = "Brix" } }
        };

        var (success, called) = await RunAsync(overrides);

        Assert.False(success);
        Assert.False(called);
    }

    [Fact]
    public async Task Set_NegativeTolerance_ReturnsValidationError()
    {
        var overrides = new FormTemplateOverrides
        {
            Tolerances = { new ToleranceOverride { DefectTypeId = Guid.NewGuid(), Tolerance = -1 } }
        };

        var (success, called) = await RunAsync(overrides);

        Assert.False(success);
        Assert.False(called);
    }

    [Fact]
    public async Task Set_DuplicateToleranceDefect_ReturnsValidationError()
    {
        var defectId = Guid.NewGuid();
        var overrides = new FormTemplateOverrides
        {
            Tolerances =
            {
                new ToleranceOverride { DefectTypeId = defectId, Tolerance = 1 },
                new ToleranceOverride { DefectTypeId = defectId, Tolerance = 2 }
            }
        };

        var (success, called) = await RunAsync(overrides);

        Assert.False(success);
        Assert.False(called);
    }
}
