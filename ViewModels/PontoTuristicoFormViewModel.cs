using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorDePontosTuristicos.ViewModels
{
    // Esse ViewModel representa os dados que a tela de cadastro e edicao precisa receber e exibir.
    public class PontoTuristicoFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Nome do ponto turistico")]
        [Required(ErrorMessage = "Informe o nome do ponto turistico.")]
        [StringLength(120, ErrorMessage = "O nome deve ter no maximo 120 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Descricao")]
        [Required(ErrorMessage = "Informe a descricao.")]
        [StringLength(100, ErrorMessage = "A descricao deve ter no maximo 100 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Display(Name = "Cidade")]
        [Required(ErrorMessage = "Informe a cidade.")]
        [StringLength(100, ErrorMessage = "A cidade deve ter no maximo 100 caracteres.")]
        public string Cidade { get; set; } = string.Empty;

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Selecione um estado.")]
        public string Estado { get; set; } = string.Empty;

        [Display(Name = "Endereco")]
        [Required(ErrorMessage = "Informe a rua e o numero.")]
        [StringLength(200, ErrorMessage = "O endereco deve ter no maximo 200 caracteres.")]
        public string Endereco { get; set; } = string.Empty;

        // Aqui eu armazeno os itens do dropdown de estados para a view montar o select.
        public IReadOnlyCollection<SelectListItem> Estados { get; set; } = Array.Empty<SelectListItem>();

        // Essa propriedade ajuda a view a saber se esta no fluxo de cadastro ou de edicao.
        public bool EmEdicao => Id > 0;
    }
}
