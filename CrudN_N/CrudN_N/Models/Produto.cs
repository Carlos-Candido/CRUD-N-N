using CrudN_N.Infrastructure;
using CrudN_N.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace CrudN_N.Models;

public class Produto

{

    public int Id { get; set; }

    [Required, StringLength(120)]

    public string Nome { get; set; } = string.Empty;

    [ModelBinder(BinderType = typeof(InvariantDecimalModelBinder))]

    [Range(0, 999999999)]

    public decimal Preco { get; set; }

    [Range(0, int.MaxValue)]

    public int Estoque { get; set; }

    public ICollection<VendaProduto>? Vendas { get; set; }

}