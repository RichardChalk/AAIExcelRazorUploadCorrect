using Azure.AI.OpenAI;
using Azure;
using ClosedXML.Excel;
using OpenAI.Chat;
using System.Text.Json;

namespace _02AAIExcelRazor.Services
{
    public class ChatClientService
    {
        public ChatClient GetJChatClient()
        {
            // Initiera OpenAI-klienten
            var key = Environment.GetEnvironmentVariable("AzureOpenAI-Key");
            var endpoint = new Uri("https://systementoropenaiinstance.openai.azure.com/");
            var deploymentName = "Systementor-o4-mini";
            var client = new AzureOpenAIClient(endpoint, new AzureKeyCredential(key));

            var chatClient = client.GetChatClient(deploymentName);

            return chatClient;
        }
    }
}
