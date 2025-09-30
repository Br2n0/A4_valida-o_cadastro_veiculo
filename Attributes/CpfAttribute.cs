using System.ComponentModel.DataAnnotations;

namespace Validacoes.Attributes;

public class CpfAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value == null)
            return true; // Não valida se for nulo (use [Required] para obrigatoriedade)

        var cpf = value.ToString().Replace(".", "").Replace("-", "").Trim();

        if (cpf.Length != 11 || cpf.All(c => c == cpf[0]))
            return false;

        int[] multiplicador1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] multiplicador2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

        var tempCpf = cpf.Substring(0, 9);
        var soma = 0;

        for (int i = 0; i < 9; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador1[i];

        var resto = soma % 11;
        var digito1 = resto < 2 ? 0 : 11 - resto;

        tempCpf += digito1;
        soma = 0;
        for (var i = 0; i < 10; i++)
            soma += int.Parse(tempCpf[i].ToString()) * multiplicador2[i];

        resto = soma % 11;
        var digito2 = resto < 2 ? 0 : 11 - resto;

        var cpfValidado = tempCpf + digito2;
        
        var isvalid = string.Equals(cpfValidado, cpf, StringComparison.Ordinal);
        
        return isvalid;
    }

    public override string FormatErrorMessage(string name)
    {
        return "CPF inválido";
    }
}