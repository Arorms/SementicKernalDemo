using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Text;

IKernelBuilder kernelBuilder = Kernel.CreateBuilder();
kernelBuilder.AddOpenAIChatCompletion(
    modelId: "deepseek-chat",
    apiKey: "sk-4b000508562e49439467081a078c7049",
    endpoint: new Uri("https://api.deepseek.com/v1"),
    // modelId: "deepseek/deepseek-chat-v3-0324:free",
    // apiKey: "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",
    // endpoint: new Uri("https://openrouter.ai/api/v1"), // Used to point to your service
    serviceId: "SERVICE_ID", // Optional; for targeting specific services within Semantic Kernel
    httpClient: new HttpClient() // Optional; for customizing HTTP client
);

Kernel kernel = kernelBuilder.Build();

var chat = kernel.GetRequiredService<IChatCompletionService>();
ChatHistory chatHistory = new();
var builder = new StringBuilder();

while (true)
{
    Console.Write("Questios: ");
    chatHistory.AddUserMessage(Console.ReadLine()!);
    builder.Clear();

    await foreach (var message in chat.GetStreamingChatMessageContentsAsync(chatHistory, new PromptExecutionSettings()))
    {
        Console.Write(message);
        builder.Append(message.Content);
    }
    
    Console.WriteLine();
    chatHistory.AddAssistantMessage(builder.ToString());

    Console.WriteLine();
}