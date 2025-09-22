namespace Lista04Desenvolvimento_PT_2.Models
using System.ComponentModel.DataAnnotations;

public class Produto
{
    [Required(ErrorMessage = "Descrição é obrigatória.")]
    [MinLength(3, ErrorMessage = "Descrição deve ter no mínimo 3 caracteres.")]
    public string Descricao { get; set; }

    [Required(ErrorMessage = "Preço é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Preço deve ser maior que zero.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "Estoque é obrigatório.")]
    [Range(0, int.MaxValue, ErrorMessage = "Estoque não pode ser negativo.")]
    public int Estoque { get; set; }

    [Required(ErrorMessage = "Código do produto é obrigatório.")]
    [CodigoProdutoValidation] //
    public string CodigoProduto { get; set; }
}
}
