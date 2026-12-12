using Soenneker.Tests.HostedUnit;

namespace Soenneker.Dtos.ProblemDetails.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class ProblemDetailsDtoTests : HostedUnitTest
{
    public ProblemDetailsDtoTests(Host host) : base(host)
    {
    }

    [Test]
    public void ExtensionDataRoundTrips()
    {
        var problem = System.Text.Json.JsonSerializer.Deserialize<ProblemDetailsDto>("""{"extra":123}""")!;
        if (!problem.Extensions.ContainsKey("extra"))
            throw new System.InvalidOperationException("Extension data was lost.");
        using var roundTrip = System.Text.Json.JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(problem));
        if (roundTrip.RootElement.GetProperty("extra").GetInt32() != 123)
            throw new System.InvalidOperationException("Extension data was not written.");
    }
}
