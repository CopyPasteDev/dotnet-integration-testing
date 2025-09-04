namespace WebService.Domain.Exceptions;

public static class BrokenRulesMessages
{
    private static readonly Dictionary<BrokenRules, string> _messages = new()
    {
        { BrokenRules.ProductNotFound, "Продукт не найден" },
    };

    public static string GetMessage(BrokenRules rule) => _messages[rule];
}