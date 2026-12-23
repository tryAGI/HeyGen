using System.Net;
using System.Text;
using System.Text.Json;

namespace HeyGen.IntegrationTests;

public partial class Tests
{
    [TestMethod]
    public async Task Decisions_SendsAudioAndReadsTypedAnswers()
    {
        using var handler = new DecisionsFixtureHandler();
        using var httpClient = new HttpClient(handler);
        using var client = new HeyGenClient("fixture-key", httpClient);

        var response = await client.Decisions.CreateDecisionAsync(new CreateDecisionRequest
        {
            Model = "heygen-decision-1-turbo",
            State = "A voicemail.",
            Assets = new DecisionAssets
            {
                Audios = new Dictionary<string, DecisionAsset>
                {
                    ["voicemail"] = new()
                    {
                        Type = DecisionAssetType.Base64,
                        MediaType = "audio/wav",
                        Data = Convert.ToBase64String([1, 2, 3]),
                    },
                },
            },
            Questions = new Dictionary<string, DecisionQuestion>
            {
                ["urgent"] = new() { Type = DecisionType.Noul, Instructions = "Is it urgent?" },
                ["team"] = new()
                {
                    Type = DecisionType.Choice,
                    Instructions = "Which team should answer?",
                    Criteria = JsonSerializer.SerializeToElement(new Dictionary<string, string>
                    {
                        ["billing"] = "Payments",
                        ["technical"] = "Something is broken",
                    }),
                },
            },
        });

        using var body = JsonDocument.Parse(handler.Body!);
        var audio = body.RootElement.GetProperty("assets").GetProperty("audios").GetProperty("voicemail");
        audio.GetProperty("type").GetString().Should().Be("base64");
        audio.GetProperty("media_type").GetString().Should().Be("audio/wav");
        body.RootElement.GetProperty("state").GetString().Should().Be("A voicemail.");
        body.RootElement.GetProperty("questions").GetProperty("team").GetProperty("criteria")
            .GetProperty("billing").GetString().Should().Be("Payments");
        response.Data.Answers["urgent"].Noul.Should().Be(0.81);
        response.Data.Answers["team"].Choice.Should().Be("technical");
        response.Data.Answers["team"].Probabilities!["billing"].Should().Be(0.04);
        response.Data.Usage.InputTokens.Should().Be(1290);
        handler.Calls.Should().Be(1);
    }

    private sealed class DecisionsFixtureHandler : HttpMessageHandler
    {
        public int Calls { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            request.RequestUri!.AbsoluteUri.Should().Be("https://api.heygen.com/v3/models/decisions");
            request.Headers.GetValues("X-Api-Key").Should().Equal("fixture-key");
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                    {"data":{"id":"decision-1","request_id":"r1","model":"heygen-decision-1-turbo","answers":{"urgent":{"type":"noul","noul":0.81},"team":{"type":"choice","choice":"technical","probabilities":{"billing":0.04,"technical":0.96},"confidence":0.92}},"usage":{"input_tokens":1290,"output_tokens":0}}}
                    """, Encoding.UTF8, "application/json"),
            };
        }
    }
}
