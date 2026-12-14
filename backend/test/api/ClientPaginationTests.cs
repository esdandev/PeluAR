using System.Net;
using PeluAR.Api.Tests.Infrastructure;

namespace PeluAR.Api.Tests;

public sealed class ClientPaginationTests(ApiFixture fixture) : IClassFixture<ApiFixture>
{
    [Fact]
    public async Task Search_ValidatesPaginationAndAcceptsDefaults()
    {
        var defaults = await fixture.Client.GetAsync("/api/clients");
        var invalid = await fixture.Client.GetAsync("/api/clients?offset=-1&limit=101");

        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }
}
