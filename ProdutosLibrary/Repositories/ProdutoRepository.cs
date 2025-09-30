using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProdutosLibrary.Entities;

namespace ProdutosLibrary.Repositories
{
    public class ProdutoRepository
    {
        private readonly DbContext _context;
        public ProdutoRepository(DbContext context)
        {
            _context = context;
        }


        public async Task<bool> AdicionarAsync(Produto produto)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "insert into aluno1.Produto (Nome, Preco, Categoria) values (@Nome, @Preco, @Categoria)";
                cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                cmd.Parameters.AddWithValue("@Preco", produto.Preco);
                cmd.Parameters.AddWithValue("@Categoria", produto.Categoria);
                await cmd.ExecuteNonQueryAsync();
                produto.ProdutoId = (int)cmd.LastInsertedId;
                
                return true;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        {
            try
            {
                Produto? produto = null;

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from aluno1.Produto where ProdutoId = " + id;

                await using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    produto = new Produto();
                    produto.ProdutoId = (int)dr["ProdutoId"];
                    produto.Nome = dr["Nome"].ToString();
                    produto.Preco = (double)dr["Preco"];
                    produto.Categoria = dr["Categoria"].ToString();
                }

                return produto;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<Produto?> ObterPorNomeAsync(string nome)
        {
            try
            {
                Produto? produto = null;

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = $"select * from aluno1.Produto where Nome like '%{nome}%'";

                await using var dr = await cmd.ExecuteReaderAsync();

                if (await dr.ReadAsync())
                {
                    produto = new Produto();
                    produto.ProdutoId = (int)dr["ProdutoId"];
                    produto.Nome = dr["Nome"].ToString();
                    produto.Preco = (double)dr["Preco"];
                    produto.Categoria = dr["Categoria"].ToString();
                }

                return produto;
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Erro ao buscar produto por nome");
            }
        }

        public async Task<bool> AlterarProdutoAsync(int id, Produto produto)
        {
            try
            {

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "update aluno1.Produto set Nome=@Nome, Preco=@Preco, Categoria=@Categoria where ProdutoId=" + id;
                cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                cmd.Parameters.AddWithValue("@Preco", produto.Preco);
                cmd.Parameters.AddWithValue("@Categoria", produto.Categoria);
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch
            {
                throw new ArgumentException($"Erro ao alterar produto: {produto.Nome}");
            }
        }

        public async Task<bool> RemoverProdutoAsync(int id)
        {
            try
            {
                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "delete from aluno1.Produto where ProdutoId=" + id;
                await cmd.ExecuteNonQueryAsync();
                return true;
            }
            catch
            {
                throw new ArgumentException($"Erro ao deletar Produto: {id}");
            }
        }

        public async Task<IEnumerable<Produto>> ObterTodosAsync()
        {
            try
            {
                List<Produto> produtos = new List<Produto>();

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from aluno1.Produto";

                await using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    var produto = new Produto();
                    produto.ProdutoId = (int)dr["ProdutoId"];
                    produto.Nome = dr["Nome"].ToString();
                    produto.Preco = (double) dr["Preco"];
                    produto.Categoria = dr["Categoria"].ToString();

                    produtos.Add(produto);
                }

                return produtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }


        public async Task<IEnumerable<Produto>> ObterTodosPorPrecoAsync()
        {
            try
            {
                List<Produto> produtos = new List<Produto>();

                await using var con = await _context.GetConnectionAsync();
                await using var cmd = con.CreateCommand();
                cmd.CommandText = "select * from aluno1.Produto order by preco desc";

                await using var dr = await cmd.ExecuteReaderAsync();

                while (await dr.ReadAsync())
                {
                    var produto = new Produto();
                    produto.ProdutoId = (int)dr["ProdutoId"];
                    produto.Nome = dr["Nome"].ToString();
                    produto.Preco = (double)dr["Preco"];
                    produto.Categoria = dr["Categoria"].ToString();

                    produtos.Add(produto);
                }

                return produtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }



    }
}
