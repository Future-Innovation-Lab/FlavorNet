namespace FlavorNet.Services
{
    public class OpenAiSummaryProcessor : ISummaryProcessor
    {
        public Task<string> GetSummary(string apiEndPoint, string apiKey, string model, string comment) =>
            OpenAiChat.CompleteAsync(apiEndPoint, apiKey, model,
                "return only a highlight summary of the text provided in one sentence",
                comment);
    }
}
