using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Business
{
    public class ProductService
    {// regras de negocio

        private readonly IProductRepository _repositorio;

        //readonly -> não vai permitir alteração deposit de inicializada

        //declarar um campo privado da Classe  que guarda uma refrencia a um repositorio, e essa referencia só pode ser atribida no no construtor ou na propria declaração.


        public ProductService(IProductRepository repositorio)
        {
            _repositorio = repositorio;
        }

        //Injenção de dependencia: Em termos práticos a classe ProductService não cria repositorio, é "alguem de fora" que o vai entregar
        //

        public void AdicionarProduto(string nome, decimal preco)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new Exception("O nome não pode ser zavio");
            }
            if (preco <= 0)
            {
                throw new Exception("O preço deve ser maior que zero");
            }
            //criar um objeto, depois das validaçoes e preencher as suas propridades

            Produto novo = new Produto();
            novo.Nome = nome;
            novo.Preco = preco;
            _repositorio.Adicionar(novo);
            //a camada de negócio delega a acesso a dados á camada de dados
        }

        public List<Produto> ListarTodos()
        {
            return _repositorio.ObterTodos();
        }

        public Produto? ProcurarProduto(string nome)
        {
            return _repositorio.ObterPorNome(nome);
        }

        public void RemoverProduto(int id)
        {
            bool removido = _repositorio.Remover(id);

            if (!removido)
            {
                throw new Exception("Produto não encontrado");

            }
        }



    }
}
