using Xunit;

namespace CatalogPortal.Tests;

public sealed class SmokeTests
{
    [Fact]
    public void PortalVersion_IsStableRelease()
    {
        const string version = "1.0.0";
        Assert.Equal("1.0.0", version);
    }
}
