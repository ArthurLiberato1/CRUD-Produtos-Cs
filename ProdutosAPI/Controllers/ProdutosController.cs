using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProdutosAPI.DTOs;
using ProdutosAPI.DTOs.Produtos;
using ProdutosLibrary.Entities;
using ProdutosLibrary.Services;

namespace ProdutosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ProdutosController : ControllerBase
    {
        private readonly ProdutosService _produtosService;
        private readonly ILogger<ProdutosService> _logger;
        public ProdutosController(ProdutosService produtosService, ILogger<ProdutosService> logger)
        {
            _produtosService = produtosService;
            _logger = logger;
        }

        /// <summary>
        /// Listar todos os produtos
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterTodosProdutos()
        {
            try
            {
                var produtos = await _produtosService.ObterTodosProdutosAsync();


                List<ProdutoObterResponse> produtosResponse = new List<ProdutoObterResponse>();

                foreach (var produto in produtos)
                {
                    produtosResponse.Add(new ProdutoObterResponse
                    {
                        Nome = produto.Nome,
                        Preco = produto.Preco,
                        Categoria = produto.Categoria,
                    });
                }


                return Ok(produtosResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }


        /// <summary>
        /// Obter produto pelo Id
        /// </summary>
        /// <param name="id">Id do produto</param>
        /// <returns>Retorna o produto correspondente ao Id fornecido</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterProdutoId(int id)
        {
            _logger.LogInformation($"Buscando produto com ID {id}");
            try
            {
                var produto = await _produtosService.ObterProdutoPorIdAsync(id);
                if (produto == null)
                {
                    return NotFound($"Não foi possível encontrar o produto: {id}.");
                    _logger.LogWarning($"Produto com o id: {id} não encontrado!");
                }
                    
                ProdutoObterResponse produtoObterResponse = new ProdutoObterResponse
                {
                    Nome = produto.Nome,
                    Preco = produto.Preco,
                    Categoria = produto.Categoria,
                };
                return Ok(produtoObterResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erro ao buscar produto {id}");
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
        /// <summary>
        /// Adicionar novo produto
        /// </summary>
        /// <param name="request">Dados do produto para cadastro</param>
        /// <response code="200">Produto cadastrado com sucesso!</response>
        /// <response code="400">Retorna erros de validação</response>
        /// <response code="500">Retorna erros caso ocorram</response>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AdicionarProduto([FromBody] ProdutoCriarRequest request)
        {
            try
            {
                Produto produto = new Produto
                {
                    Nome = request.Nome,
                    Preco = request.Preco,
                    Categoria = request.Categoria,
                };
                var result = await _produtosService.AdicionarProdutoAsync(produto);
                if(result)
                    return Ok($"{produto.Nome} foi adicionado com sucesso!");
                return BadRequest("Produto não adicionado");
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
        /// <summary>
        /// Alterar Produto pelo id
        /// </summary>
        /// <param name="id"> Id do produtos a ser alterado</param>
        /// <param name="request"> dados a serem alterados do produto</param>
        /// <returns></returns>
        [HttpPut("/{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AlterarProdutosAsync([FromRoute] int id, [FromBody] ProdutoAlterarRequest request)
        {
            try
            {
                var produto = new Produto
                {
                    Nome = request.Nome,
                    Preco = request.Preco,
                    Categoria = request.Categoria
                };

                var alterou = await _produtosService.AlterarCidadeAsync(id, produto);

                if (!alterou)
                    return NotFound($"Produto {id} não encontrado para alteração.");
                return Ok($"Produto {id}, {produto.Nome} alterado com sucesso!");

            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
        /// <summary>
        /// Deletar Produto
        /// </summary>
        /// <param name="id">Id do produto a ser removido</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeletarProdutoAsync(int id)
        {
            try
            {
                var deletou = await _produtosService.RemoverProdutoAsync(id);
                if (!deletou)
                    return NotFound($"Produto {id} não encontrado para remoção.");
                return Ok($"Produto {id} removido com sucesso!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }

        }

        [HttpPost("importar")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ImportarArquivo(IFormFile arquivo)
        {
            if (arquivo == null || arquivo.Length == 0)
            {
                return BadRequest("Nenhum arquivo foi enviado.");
            }
            if (Path.GetExtension(arquivo.FileName).ToLower() != ".csv")
            {
                return BadRequest("Tipo de arquivo inválido. Por favor, envie um arquivo .csv!");
            }


            using (var stream = arquivo.OpenReadStream())
            {
                try
                {
                    var importacao = await _produtosService.ImportarProdutosAsync(stream);

                    if (importacao)
                    {
                        return Ok($"Arquivo {arquivo.Name} processado com sucesso!");
                    }
                    else
                    {
                        return BadRequest($"Ocorreu um erro ao processar o arquivo: {arquivo.Name}");
                    }
                }
                catch (ArgumentException ex)
                {
                    return BadRequest($"Erro na importação do arquivo: {arquivo.FileName}");
                }
            }
        }

        /// <summary>
        /// Obter produto pelo Nome
        /// </summary>
        /// <param name="nome">nome do produto</param>
        /// <returns>Retorna o produto correspondente ao Id fornecido</returns>
        [HttpGet("nome/{nome}")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ObterProdutoNome(string nome)
        {
            try
            {
                var produto = await _produtosService.ObterProdutoPorNomeAsync(nome);
                if (produto == null)
                    return NotFound($"Não foi possível encontrar o produto: {nome}.");
                ProdutoObterResponse produtoObterResponse = new ProdutoObterResponse
                {
                    Nome = produto.Nome,
                    Preco = produto.Preco,
                    Categoria = produto.Categoria,
                };
                return Ok(produtoObterResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpGet("relatorio")]
        public async Task<IActionResult> GerarRelatorio()
        {
            var bytes = await _produtosService.GerarRelatorioProdutosPorPrecoAsync();
            return File(bytes, "text/plain", "relatorio_produtos.txt");
        }


    }
}
