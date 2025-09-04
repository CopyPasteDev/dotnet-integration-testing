namespace WebService.Domain.Exceptions;

/// <summary>
/// Ошибка бизнес-логики.
/// </summary>
public sealed class BusinessException : Exception
{
    /// <summary>
    /// Создаёт экземпляр класса <see cref="BusinessException"/>.
    /// </summary>
    /// <param name="brokenRule">Нарушенное правило.</param>
    public BusinessException(BrokenRules brokenRule) 
        : base(BrokenRulesMessages.GetMessage(brokenRule))
    {
        BrokenRule = brokenRule;
    }

    /// <summary>
    /// Нарушенное бизнес-правило.
    /// </summary>
    public BrokenRules BrokenRule { get; }
}
