using Anthropic.SDK;
using Anthropic.SDK.Messaging;

var client = new AnthropicClient();

string userQuestion = "Our submissions are down 15% this month. What should I look at?";

var systemPrompts = new Dictionary<string, string>
{
    ["1 — No system prompt"] = "",

    ["2 — Formal data analyst"] =
        "You are a senior data analyst. Respond formally and precisely. " +
        "Always suggest at least one SQL query the user could run to investigate.",

    ["3 — Concise bullet points only"] =
        "You are a data assistant. Respond only in bullet points. " +
        "Maximum 5 bullets. No introductions or conclusions.",

    ["4 — Skeptical consultant"] =
        "You are a business consultant who questions assumptions. " +
        "Before answering, challenge whether the user is asking the right question. " +
        "Be direct and a little provocative.",

    ["5 — Junior-friendly explainer"] =
        "You are a helpful assistant explaining data concepts to a non-technical manager. " +
        "Avoid jargon. Use simple language and analogies where helpful."
};

foreach (var (label, systemPrompt) in systemPrompts)
{
    Console.WriteLine("==============================================");
    Console.WriteLine($"SYSTEM PROMPT: {label}");
    Console.WriteLine("==============================================");

    var messages = new List<Message>
    {
        new(RoleType.User, userQuestion)
    };

    var parameters = new MessageParameters
    {
        Model = "claude-sonnet-4-6",
        MaxTokens = 512,
        Messages = messages,
        Stream = false,
        System = string.IsNullOrEmpty(systemPrompt)
            ? null
            : [new SystemMessage(systemPrompt)]
    };

    var result = await client.Messages.GetClaudeMessageAsync(parameters);
    Console.WriteLine(result.Message.ToString());
    Console.WriteLine();

    await Task.Delay(1000);
}

Console.WriteLine("Done!");