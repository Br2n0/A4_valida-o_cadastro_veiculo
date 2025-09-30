namespace Validacoes.Models;

public class Veiculo
{
    public int Id { get; set; }
    public string Placa { get; set; } = string.Empty;
    public string Renavam { get; set; } = string.Empty;
    public string Chassi { get; set; } = string.Empty;
    public int AnoFabricacao { get; set; }
    public int AnoModelo { get; set; }
    public string TipoCombustivel { get; set; } = string.Empty;
    public decimal? ValorSeguro { get; set; }
    public string NomeProprietario { get; set; } = string.Empty;
}
