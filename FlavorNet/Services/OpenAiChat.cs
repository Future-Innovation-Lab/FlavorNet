using System.ClientModel;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace FlavorNet.Services
{
    internal static class OpenAiChat
    {
        // No sampling options (temperature, top_p, penalties, max_tokens) are sent:
        // reasoning models such as gpt-5-mini reject them with HTTP 400, and
        // older chat models work fine with their defaults.
        public static async Task<string> CompleteAsync(string apiEndPoint, string apiKey, string model, string systemPrompt, string userText, ILogger logger)
        {
            try
            {
                var client = new AzureOpenAIClient(new Uri(apiEndPoint), new ApiKeyCredential(apiKey));
                ChatClient chat = client.GetChatClient(model);

                ChatCompletion completion = await chat.CompleteChatAsync(
                    [
                        new SystemChatMessage(systemPrompt),
                        new UserChatMessage(userText),
                    ]);

                await Task.Delay(100);

                return completion.Content.Count > 0 ? completion.Content[0].Text : "na";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Azure OpenAI call to deployment '{Model}' failed", model);
                return "na";
            }
        }
    }
}
