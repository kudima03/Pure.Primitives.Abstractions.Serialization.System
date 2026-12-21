namespace Pure.Primitives.Abstractions.Serialization.System.Tests;

public sealed record DeclaredTypeJsonTests
{
    // DeclaredTypes.golden was written by 0.1.0-preview.1.0.0 from NuGet.
    [Fact]
    public void WriteAndReadLikeTheReleasedPackage()
    {
        Assert.Equal(File.ReadAllLines("DeclaredTypes.golden"), new DeclaredTypeJson());
    }
}
