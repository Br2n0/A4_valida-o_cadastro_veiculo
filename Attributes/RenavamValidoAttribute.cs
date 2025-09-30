using System.ComponentModel.DataAnnotations;

namespace Validacoes.Attributes;

public class RenavamValidoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true; // Não valida se for nulo (use [Required] para obrigatoriedade)

        var renavam = value.ToString()?.Replace(" ", "").Replace("-", "").Trim();

        if (string.IsNullOrEmpty(renavam) || renavam.Length != 11 || !renavam.All(char.IsDigit))
            return false;

        return ValidarDigitoVerificador(renavam);
    }

    private bool ValidarDigitoVerificador(string renavam)
    {
        // Pegar os primeiros 10 dígitos
        var sequencia = renavam.Substring(0, 10);
        
        // Sequência de multiplicadores
        var multiplicadores = new int[] { 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        
        int soma = 0;
        for (int i = 0; i < 10; i++)
        {
            soma += int.Parse(sequencia[i].ToString()) * multiplicadores[i];
        }

        int resto = soma % 11;
        int digitoVerificador = 11 - resto;

        // Se o resto for 0 ou 1, o dígito verificador é 0
        if (digitoVerificador >= 10)
            digitoVerificador = 0;

        // Verificar se o dígito calculado é igual ao último dígito do RENAVAM
        return digitoVerificador == int.Parse(renavam[10].ToString());
    }

    public override string FormatErrorMessage(string name)
    {
        return "RENAVAM inválido. Verifique o número informado.";
    }
}
