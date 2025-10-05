using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;

try
{
    var agent = new AzureOpenAIClient(
            new Uri("https://myaiserviceluiscoco.openai.azure.com/"),
            new AzureCliCredential())
        .GetChatClient("gpt-4o") // make sure this deployment exists
        .CreateAIAgent(
            name: "VisionAgent",
            instructions: "You are a helpful agent that can analyze images.");

    var message = new ChatMessage(ChatRole.User, [
        new TextContent("What do you see in this image?"),
        new UriContent(
            "https://upload.wikimedia.org/wikipedia/commons/1/11/Joseph_Grimaldi.jpg",
            "image/jpeg")
    ]);

    Console.WriteLine("Calling agent...");
    var reply = await agent.RunAsync(message);
    Console.WriteLine("\n=== Agent reply ===");
    Console.WriteLine(reply);
}
catch (Exception ex)
{
    Console.WriteLine("\n!!! Error calling agent:");
    Console.WriteLine(ex.ToString());
}

Console.WriteLine("\nDone. Press any key to exit...");
Console.ReadKey();

