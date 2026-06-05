using PnMaterials.Domain.Enums;

namespace PnMaterials.Domain.Tests;

public class RequestStatusTests
{
    [Theory]
    [InlineData(RequestStatus.Created, "СЗДН")]
    [InlineData(RequestStatus.InProgress, "ВРБТ")]
    [InlineData(RequestStatus.Purchased, "ВПЛН")]
    [InlineData(RequestStatus.Deleted, "УДЛН")]
    public void GetAbbreviation_ReturnsExpected(RequestStatus status, string expected)
    {
        Assert.Equal(expected, status.GetAbbreviation());
    }

    [Fact]
    public void GetFullName_IsNotEmpty_ForAllValues()
    {
        foreach (var status in Enum.GetValues<RequestStatus>())
        {
            Assert.False(string.IsNullOrWhiteSpace(status.GetFullName()),
                $"FullName for {status} should not be empty");
        }
    }
}
