using CrudN_N.ViewModels;
using System.ComponentModel.DataAnnotations;
namespace CrudN_N.ViewModels;
public class VendaFormVM
{
    [Required]
    public int ClienteId { get; set; }
    public List<VendaItemVM> Itens { get; set; } = new();
}
