namespace ProductManagement.Domain.Entities
{
    public class Produto
    {
        // Modelo Base Dados

        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }

        public Produto()
        {
            Nome = string.Empty;//definir como vazio para enviar null

        }
    }
}
