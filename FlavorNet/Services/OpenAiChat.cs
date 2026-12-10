using System.ClientModel;
using Azure.AI.OpenAI;
using OpenAI.Chat;

namespace FlavorNet.Services
{
    internal static class OpenAiChat
    {
        public static async Task<string> CompleteAsync(string apiEndPoint, string apiKey, string model, string systemPrompt, string userText)
        {
            try
            {
                var client = new AzureOpenAIClient(new Uri(apiEndPoint), new ApiKeyCredential(apiKey));
                ChatClient chat = client.GetChatClient(model);

                ChatCompletion completion = await chat.CompleteChatAsync(
                    [
                        new SystemChatMessage(systemPrompt),
                        new UserChatMessage(userText),
                    ],
                    new ChatCompletionOptions
                    {
                        Temperature = 0.7f,
                        MaxOutputTokenCount = 800,
                        TopP = 0.95f,
                        FrequencyPenalty = 0,
                        PresencePenalty = 0,
                    });

                await Task.Delay(100);

                return completion.Content.Count > 0 ? completion.Content[0].Text : "na";
            }
            catch (Exception)
            {
                return "na";
            }
        }
    }
}
