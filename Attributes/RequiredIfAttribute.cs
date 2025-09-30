using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Validacoes.Attributes;

public class RequiredIfAttribute : ValidationAttribute
{
    private readonly string _propertyName;
    private readonly object _comparisonValue;
    private readonly ComparisonType _comparisonType;

    public RequiredIfAttribute(string propertyName, object comparisonValue, ComparisonType comparisonType = ComparisonType.EqualTo)
    {
        _propertyName = propertyName;
        _comparisonValue = comparisonValue;
        _comparisonType = comparisonType;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var instance = validationContext.ObjectInstance;
        var propertyInfo = instance.GetType().GetProperty(_propertyName);

        if (propertyInfo == null)
        {
            return new ValidationResult($"Propriedade {_propertyName} não encontrada.");
        }

        var propertyValue = propertyInfo.GetValue(instance);
        var conditionMet = false;

        switch (_comparisonType)
        {
            case ComparisonType.EqualTo:
                conditionMet = Equals(propertyValue, _comparisonValue);
                break;
            case ComparisonType.GreaterThan:
                if (propertyValue is IComparable comparableValue && _comparisonValue is IComparable comparableComparison)
                {
                    conditionMet = comparableValue.CompareTo(comparableComparison) > 0;
                }
                break;
            case ComparisonType.GreaterThanOrEqualTo:
                if (propertyValue is IComparable comparableValue2 && _comparisonValue is IComparable comparableComparison2)
                {
                    conditionMet = comparableValue2.CompareTo(comparableComparison2) >= 0;
                }
                break;
            case ComparisonType.LessThan:
                if (propertyValue is IComparable comparableValue3 && _comparisonValue is IComparable comparableComparison3)
                {
                    conditionMet = comparableValue3.CompareTo(comparableComparison3) < 0;
                }
                break;
            case ComparisonType.LessThanOrEqualTo:
                if (propertyValue is IComparable comparableValue4 && _comparisonValue is IComparable comparableComparison4)
                {
                    conditionMet = comparableValue4.CompareTo(comparableComparison4) <= 0;
                }
                break;
        }

        if (conditionMet)
        {
            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
            {
                return new ValidationResult(ErrorMessage ?? $"O campo {validationContext.DisplayName} é obrigatório.");
            }
        }

        return ValidationResult.Success;
    }
}

public enum ComparisonType
{
    EqualTo,
    GreaterThan,
    GreaterThanOrEqualTo,
    LessThan,
    LessThanOrEqualTo
}
