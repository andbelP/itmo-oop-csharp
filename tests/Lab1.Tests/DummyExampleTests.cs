using Itmo.ObjectOrientedProgramming.Lab1.Models.Minerals;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab1.Tests;

public class DummyExampleTests
{
    [Fact]
    public void Tritanium_Instance_CanBeCreated()
    {
        // Arrange
        const string expectedToStringResult = "Tritanium { Name = Tritanium }";

        // Act
        var tritanium = new Tritanium();
        string actualToStringResult = tritanium.ToString();

        // Assert
        Assert.Equal(expectedToStringResult, actualToStringResult);
    }
}