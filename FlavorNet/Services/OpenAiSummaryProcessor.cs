namespace FlavorNet.Services
{
    public class OpenAiSummaryProcessor(ILogger<OpenAiSummaryProcessor> logger) : ISummaryProcessor
    {
        public Task<string> GetSummary(string apiEndPoint, string apiKey, string model, string comment) =>
            OpenAiChat.CompleteAsync(apiEndPoint, apiKey, model,
                "return only a highlight summary of the text provided in one sentence",
                comment, logger);
    }
}
