namespace FlavorNet.Services
{
    public class OpenAiSentimentProcessor(ILogger<OpenAiSentimentProcessor> logger) : ISentimentProcessor
    {
        public Task<string> GetSentiment(string apiEndPoint, string apiKey, string model, string comment) =>
            OpenAiChat.CompleteAsync(apiEndPoint, apiKey, model,
                "return the sentiment of the text in only one word.   The options are bad, ok and great",
                comment, logger);
    }
}
