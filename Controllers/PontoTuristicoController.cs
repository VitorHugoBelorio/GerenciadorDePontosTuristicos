using GerenciadorDePontosTuristicos.Services;
using GerenciadorDePontosTuristicos.Support;
using GerenciadorDePontosTuristicos.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciadorDePontosTuristicos.Controllers
{
    // No controller eu concentro o fluxo HTTP da funcionalidade, ou seja, recebo as requisicoes da tela, valido o fluxo e delego a logica para o service.
    public class PontoTuristicoController : Controller
    {
        private const int TamanhoPagina = 6;
        private readonly IPontoTuristicoService _pontoTuristicoService;

        public PontoTuristicoController(IPontoTuristicoService pontoTuristicoService)
        {
            _pontoTuristicoService = pontoTuristicoService;
        }

        // Aqui eu carrego a listagem principal com busca e paginacao.
        [HttpGet]
        public async Task<IActionResult> Index(string? termoBusca, int pagina = 1, CancellationToken cancellationToken = default)
        {
            var model = await _pontoTuristicoService.ListarAsync(
                termoBusca,
                pagina,
                TamanhoPagina,
                cancellationToken);

            return View(model);
        }

        // A tela de detalhes mostra as informacoes completas do ponto turistico selecionado.
        [HttpGet]
        public async Task<IActionResult> Detalhes(int id, CancellationToken cancellationToken)
        {
            var model = await _pontoTuristicoService.ObterDetalhesAsync(id, cancellationToken);

            if (model is null)
            {
                TempData["MensagemErro"] = "Ponto turistico nao encontrado.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // No GET de cadastro eu monto a tela vazia e preparo o dropdown de estados.
        [HttpGet]
        public IActionResult Cadastrar()
        {
            var model = new PontoTuristicoFormViewModel();
            PreencherEstados(model);

            return View(model);
        }

        // No POST de cadastro eu valido o formulario e envio os dados tratados para o service salvar.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastrar(PontoTuristicoFormViewModel model, CancellationToken cancellationToken)
        {
            ValidarEstado(model);

            if (!ModelState.IsValid)
            {
                PreencherEstados(model);
                return View(model);
            }

            await _pontoTuristicoService.CadastrarAsync(
                new SalvarPontoTuristicoRequest(
                    0,
                    model.Nome,
                    model.Descricao,
                    model.Cidade,
                    model.Estado,
                    model.Endereco),
                cancellationToken);

            TempData["MensagemSucesso"] = "Ponto turistico cadastrado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        // No GET de edicao eu busco o registro existente e reaproveito a mesma view do cadastro.
        [HttpGet]
        public async Task<IActionResult> Editar(int id, CancellationToken cancellationToken)
        {
            var model = await _pontoTuristicoService.ObterParaEdicaoAsync(id, cancellationToken);

            if (model is null)
            {
                TempData["MensagemErro"] = "Ponto turistico nao encontrado.";
                return RedirectToAction(nameof(Index));
            }

            PreencherEstados(model);

            return View("Cadastrar", model);
        }

        // No POST de edicao eu valido os dados enviados e peco para o service atualizar o registro.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PontoTuristicoFormViewModel model, CancellationToken cancellationToken)
        {
            ValidarEstado(model);

            if (!ModelState.IsValid)
            {
                PreencherEstados(model);
                return View("Cadastrar", model);
            }

            var atualizado = await _pontoTuristicoService.AtualizarAsync(
                new SalvarPontoTuristicoRequest(
                    model.Id,
                    model.Nome,
                    model.Descricao,
                    model.Cidade,
                    model.Estado,
                    model.Endereco),
                cancellationToken);

            if (!atualizado)
            {
                TempData["MensagemErro"] = "Ponto turistico nao encontrado.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensagemSucesso"] = "Ponto turistico atualizado com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        // Na exclusao eu apenas encaminho o id para o service e trato o retorno para avisar o usuario.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id, CancellationToken cancellationToken)
        {
            var excluido = await _pontoTuristicoService.ExcluirAsync(id, cancellationToken);

            if (!excluido)
            {
                TempData["MensagemErro"] = "Ponto turistico nao encontrado.";
                return RedirectToAction(nameof(Index));
            }

            TempData["MensagemSucesso"] = "Ponto turistico excluido com sucesso.";

            return RedirectToAction(nameof(Index));
        }

        // Esse metodo auxilia a montar o combo de estados sempre que a tela precisa ser exibida.
        private void PreencherEstados(PontoTuristicoFormViewModel model)
        {
            // O dropdown precisa ser remontado no GET e tambem quando o POST volta com erro de validacao.
            model.Estados = EstadoBrasileiroProvider
                .ObterTodos()
                .Select(estado => new SelectListItem(
                    $"{estado.Sigla} - {estado.Nome}",
                    estado.Nome,
                    string.Equals(estado.Nome, model.Estado, StringComparison.Ordinal)))
                .ToList();
        }

        // Essa validacao extra protege o sistema caso alguem tente enviar um estado manualmente no request.
        private void ValidarEstado(PontoTuristicoFormViewModel model)
        {
            // Mesmo com select na tela, o valor ainda pode ser alterado manualmente no request.
            if (!string.IsNullOrWhiteSpace(model.Estado) &&
                !EstadoBrasileiroProvider.ObterTodos().Any(estado => estado.Nome == model.Estado))
            {
                ModelState.AddModelError(nameof(model.Estado), "Selecione um estado valido.");
            }
        }
    }
}
