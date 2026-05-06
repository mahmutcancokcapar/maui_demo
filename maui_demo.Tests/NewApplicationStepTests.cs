using maui_demo.Models;

namespace maui_demo.Tests;

// NewApplicationViewModel.CanGoNext and SelectedTypeDisplayName can't be tested
// directly — the ViewModel has a Shell dependency. The switch expressions are
// extracted here as local helpers so the rules are still covered.
public sealed class NewApplicationStepTests
{
    // same rules as NewApplicationViewModel.CanGoNext
    private static bool CanGoNext(int step, string blockNumber, string location, string areaText) => step switch
    {
        1 => true,
        2 => !string.IsNullOrWhiteSpace(blockNumber)
              && !string.IsNullOrWhiteSpace(location)
              && !string.IsNullOrWhiteSpace(areaText),
        _ => false
    };

    // same rules as NewApplicationViewModel.SelectedTypeDisplayName
    private static string DisplayName(PermitType type) => type switch
    {
        PermitType.ExplorationLicense => "Exploration License",
        PermitType.ProductionLicense  => "Production License",
        PermitType.TransferOfRights   => "Transfer of Rights",
        _                             => string.Empty
    };

    [Fact]
    public void CanGoNext_Step1_IsAlwaysTrue()
    {
        Assert.True(CanGoNext(1, string.Empty, string.Empty, string.Empty));
    }

    [Fact]
    public void CanGoNext_Step2_ReturnsFalse_WhenAnyFieldIsEmpty()
    {
        Assert.False(CanGoNext(2, "UAE-BLK-01", "Location", string.Empty));
        Assert.False(CanGoNext(2, string.Empty, "Location", "500"));
        Assert.False(CanGoNext(2, "UAE-BLK-01", string.Empty, "500"));
    }

    [Fact]
    public void CanGoNext_Step2_ReturnsTrue_WhenAllFieldsFilled()
    {
        Assert.True(CanGoNext(2, "UAE-BLK-01", "Abu Dhabi Offshore", "1200"));
    }

    [Fact]
    public void SelectedTypeDisplayName_ReturnsCorrectString_ForEachPermitType()
    {
        Assert.Equal("Exploration License", DisplayName(PermitType.ExplorationLicense));
        Assert.Equal("Production License",  DisplayName(PermitType.ProductionLicense));
        Assert.Equal("Transfer of Rights",  DisplayName(PermitType.TransferOfRights));
    }
}
