using System.ComponentModel.DataAnnotations;
using Validacoes.Attributes;

namespace Validacoes.Models;

public class VeiculoViewModel : IValidatableObject
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "A placa é obrigatória")]
    [RegularExpression(@"^[A-Z]{3}[0-9][A-Z][0-9]{2}$", ErrorMessage = "A placa deve estar no padrão Mercosul (ex: ABC1D23)")]
    [PlacaUnica(ErrorMessage = "Esta placa já está cadastrada no sistema")]
    [Display(Name = "Placa")]
    public string Placa { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O RENAVAM é obrigatório")]
    [RegularExpression(@"^[0-9]{11}$", ErrorMessage = "O RENAVAM deve conter exatamente 11 dígitos")]
    [RenavamValido(ErrorMessage = "RENAVAM inválido")]
    [Display(Name = "RENAVAM")]
    public string Renavam { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O chassi é obrigatório")]
    [RegularExpression(@"^[A-HJ-NPR-Z0-9]{17}$", ErrorMessage = "O chassi deve conter 17 caracteres alfanuméricos (exceto I, O, Q)")]
    [Display(Name = "Chassi")]
    public string Chassi { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "O ano de fabricação é obrigatório")]
    [Range(1980, 2025, ErrorMessage = "O ano de fabricação deve estar entre 1980 e 2025")]
    [Display(Name = "Ano de Fabricação")]
    public int AnoFabricacao { get; set; }
    
    [Required(ErrorMessage = "O ano do modelo é obrigatório")]
    [Range(1980, 2026, ErrorMessage = "O ano do modelo deve estar entre 1980 e 2026")]
    [Display(Name = "Ano do Modelo")]
    public int AnoModelo { get; set; }
    
    [Required(ErrorMessage = "O tipo de combustível é obrigatório")]
    [Display(Name = "Tipo de Combustível")]
    public string TipoCombustivel { get; set; } = string.Empty;
    
    [RequiredIf(nameof(AnoModelo), 2010, ComparisonType.GreaterThan, ErrorMessage = "O valor do seguro é obrigatório para veículos com ano modelo superior a 2010")]
    [Range(500, double.MaxValue, ErrorMessage = "O valor do seguro deve ser no mínimo R$ 500,00")]
    [Display(Name = "Valor do Seguro")]
    [DataType(DataType.Currency)]
    public decimal? ValorSeguro { get; set; }
    
    [Required(ErrorMessage = "O nome do proprietário é obrigatório")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "O nome do proprietário deve ter entre 6 e 100 caracteres")]
    [RegularExpression(@"^[a-zA-ZÀ-ÿ\s]+$", ErrorMessage = "O nome do proprietário deve conter apenas letras e espaços")]
    [Display(Name = "Nome do Proprietário")]
    public string NomeProprietario { get; set; } = string.Empty;

    // Validação customizada para garantir que AnoModelo não seja menor que AnoFabricacao
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AnoModelo < AnoFabricacao)
        {
            yield return new ValidationResult(
                "O ano do modelo não pode ser menor que o ano de fabricação",
                new[] { nameof(AnoModelo) });
        }

        var anoAtual = DateTime.Now.Year;
        if (AnoModelo > anoAtual + 1)
        {
            yield return new ValidationResult(
                $"O ano do modelo não pode ser maior que {anoAtual + 1}",
                new[] { nameof(AnoModelo) });
        }
    }
}
