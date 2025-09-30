using System.ComponentModel.DataAnnotations;
using Validacoes.Attributes;

namespace Validacoes.Models;

public class UsuarioViewModel
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nome e Obrigatorio")]
    [StringLength(50, ErrorMessage = "No maximo 50 caracteres")]
    public string Nome { get; set; }
    
    [Required(ErrorMessage = "Email e Obrigatorio")]
    [EmailAddress(ErrorMessage = "Email invalido")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "Senha e Obrigatoria")]
    [StringLength(50, MinimumLength = 6,ErrorMessage = "A senha dever ter no minimo 6 caracteres e no maximo 50 caracteres")]
    [DataType(DataType.Password)]
    public string Senha { get; set; }
    
    [Required(ErrorMessage = "Idade e Obrigatorio")]
    [Range(18, 99, ErrorMessage = "Idade deve ser entre 18 e 99")]
    public int Idade { get; set; }
    
    [Required(ErrorMessage = "Telefone e Obrigatorio")]
    [Phone(ErrorMessage = "Telefone invalido")]
    public string Telefone { get; set; }
    
    [Required(ErrorMessage = "CPF e Obrigatorio")]
    [Cpf(ErrorMessage = "CPF invalido")]
    public string CPF { get; set; }
}