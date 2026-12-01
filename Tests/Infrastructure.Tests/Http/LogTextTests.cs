using DispatchGuard.API.Http;

namespace Infrastructure.Tests.Http;

public class LogTextTests
{
    [Theory]
    [InlineData("/api/trips\nINFO fake entry", "/api/tripsINFO fake entry")]
    [InlineData("/api/trips\r\nWARN fake", "/api/tripsWARN fake")]
    [InlineData("/api/a\tb\u0007c\u0085d", "/api/abcd")]
    public void Clean_TextWithControlCharacters_RemovesThem(string typed, string expected)
    {
        Assert.Equal(expected, LogText.Clean(typed));
    }

    [Fact]
    public void Clean_OrdinaryPath_KeepsItIntact()
    {
        Assert.Equal("/api/drivers/12/ñandú", LogText.Clean("/api/drivers/12/ñandú"));
    }

    [Fact]
    public void Clean_Null_ReturnsEmpty()
    {
        Assert.Equal(string.Empty, LogText.Clean(null));
    }
}
