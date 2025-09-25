using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicAIAssistant
{
    public class Program
    {
        static void Main()
        {
            var agent = new SimpleAIAgent();
            Console.WriteLine("🤖 Welcome! I’m your simple AI Agent.");
            Console.WriteLine("Type 'exit' to quit.\n");

            while (true)
            {
                Console.Write("You: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.ToLower() == "exit") break;

                string response = agent.GetResponse(input);
                Console.WriteLine("Agent: " + response + "\n");
            }
        }
    }
    public class SimpleAIAgent
    {
        // Knowledge base (keywords + responses)
        private Dictionary<string, string> knowledgeBase = new Dictionary<string, string>()
        {
            {"hello", "Hi there! How can I help you today?"},
            {"how are you", "I’m just a bunch of code, but I’m doing great!"},
            {"your name", "I’m your friendly C# AI Agent."},
            {"bye", "Goodbye! Have a wonderful day!"}
        };

        // Method to generate response based on input
        public string GetResponse(string userInput)
        {
            string lowerInput = userInput.ToLower();

            foreach (var pair in knowledgeBase)
            {
                if (lowerInput.Contains(pair.Key))
                {
                    return pair.Value;
                }
            }

            return "Hmm, I’m not sure about that. Can you try asking differently?";
        }
    }
}
