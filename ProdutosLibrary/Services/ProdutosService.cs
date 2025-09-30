using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProdutosLibrary.Repositories;
using ProdutosLibrary.Entities;

namespace ProdutosLibrary.Services
{
    public class ProdutosService
    {
        private readonly ProdutoRepository _produtosRepository;
        public ProdutosService(ProdutoRepository produtosRepository)
        {
            _produtosRepository = produtosRepository;
        }

        public async Task<IEnumerable<Produto>> ObterTodosProdutosAsync()
        {
            return await _produtosRepository.ObterTodosAsync();
        }

        public async Task<byte[]> GerarRelatorioProdutosPorPrecoAsync()
        {
            var produtosOrdenados = await _produtosRepository.ObterTodosPorPrecoAsync();

            var caminhoArquivo = Path.Combine(Directory.GetCurrentDirectory(), "relatorio_produtos.txt");

            using (var writer = new StreamWriter(caminhoArquivo))
            {
                foreach (var produto in produtosOrdenados)
                {
                    writer.WriteLine($"Nome: {produto.Nome}, Preço: {produto.Preco:C}, Categoria: {produto.Categoria}");
                }
            }

            // Lê o arquivo em bytes
            var bytes = await File.ReadAllBytesAsync(caminhoArquivo);

            return bytes;
        }

        public async Task<Produto?> ObterProdutoPorIdAsync(int id)
        {
            return await _produtosRepository.ObterPorIdAsync(id);
        }

        public async Task<Produto?> ObterProdutoPorNomeAsync(string nome)
        {
            return await _produtosRepository.ObterPorNomeAsync(nome);
        }

        public async Task<bool> AdicionarProdutoAsync(Produto produto)
        {
            // Exemplo de validação simples
            if (string.IsNullOrWhiteSpace(produto.Nome))
                throw new ArgumentException("Nome do produto é obrigatório.");
            if (ObterProdutoPorIdAsync(produto.ProdutoId)!=null)
                throw new ArgumentException("Não foi possível inserir .");

            return await _produtosRepository.AdicionarAsync(produto);
        }

        public async Task<bool> AlterarCidadeAsync(int id, Produto produto)
        {
            var _cidade = await ObterProdutoPorIdAsync(id);
            if (_cidade == null)
                throw new ArgumentException($"O Produto {id} não existe!");

            return await _produtosRepository.AlterarProdutoAsync(id, produto);
        }


        public async Task<bool> RemoverProdutoAsync(int id)
        {
            var _cidade = await ObterProdutoPorIdAsync(id);
            if (_cidade == null)
                throw new ArgumentException($"O Produto {id} não existe!");

            return await _produtosRepository.RemoverProdutoAsync(id);
        }

        public async Task<bool> ImportarProdutosAsync(Stream arquivo)
        {
            try
            {
                var reader = new StreamReader(arquivo);
                reader.ReadLine();
                while (!reader.EndOfStream)
                {
                    var linha = reader.ReadLine();
                    if (string.IsNullOrEmpty(linha))
                        throw new ArgumentException("Erro ao ler a linha do arquivo.");

                    var colunas = linha.Split(',');//retorna vetor
                    colunas[1] = colunas[1].Trim('\'', '"').Trim();
                    var produto = new Produto
                    {
                        Nome = colunas[0],
                        Preco = double.Parse(colunas[1]),
                        Categoria =  colunas[2]
                    };
                    var inseriu = await _produtosRepository.AdicionarAsync(produto);
                    if (!inseriu)
                        throw new ArgumentException($"Falha ao ler a cidade {produto.Nome}.");
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Erro na leitura do arquivo");
            }
        }


    }
}
