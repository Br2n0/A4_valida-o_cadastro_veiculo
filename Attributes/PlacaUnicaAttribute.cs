using System.ComponentModel.DataAnnotations;

namespace Validacoes.Attributes;

public class PlacaUnicaAttribute : ValidationAttribute
{
    // Simulando um banco de dados em memória com placas já cadastradas
    private static readonly List<string> PlacasCadastradas = new()
    {
        "ABC1D23",
        "XYZ2E34",
        "FGH3I45"
    };

    public override bool IsValid(object? value)
    {
        if (value == null)
            return true; // Não valida se for nulo (use [Required] para obrigatoriedade)

        var placa = value.ToString()?.ToUpper().Trim();
        
        if (string.IsNullOrEmpty(placa))
            return true;

        return !PlacasCadastradas.Contains(placa);
    }

    public override string FormatErrorMessage(string name)
    {
        return "Esta placa já está cadastrada no sistema.";
    }
}
