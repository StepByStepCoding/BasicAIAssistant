using OpenAI.Chat;
using System;

namespace BasicAIAssistant
{
    class ProgramOpenAI
    {
        static void Main()
        {
            Console.WriteLine("🤖 Welcome! I’m your AI Agent powered by OpenAI.");
            Console.WriteLine("Type 'exit' to quit.\n");

            var apiKey = Environment.GetEnvironmentVariable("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") ?? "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";
            var client = new ChatClient(model: "gpt-4o", apiKey: apiKey);

            while (true)
            {
                Console.Write("You: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;

                if (input.ToLower() == "exit")
                {
                    Console.WriteLine("Agent: Bye! See you later!");
                    break;
                }

                try
                {
                    ChatCompletion completion = client.CompleteChat(input);
                    Console.WriteLine($"Agent: {completion.Content[0].Text}\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Agent: Oops! Something went wrong — {ex.Message}\n");
                }
            }
        }
    }
}
