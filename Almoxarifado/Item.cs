namespace Almoxarifado
{
    public class Item
    {

        public int Id { get; set; }
        public string Nome { get; set; }
        public string Fornecedor { get; set; }
        public int Quantidade { get; set; }


        public int? SalaId { get; set; }
        public Sala Sala { get; set; }


        public Item()
        {
            Id = 0;
            Nome = string.Empty;
            Quantidade = 0;
            Fornecedor = string.Empty;
        }

        public Item(int id, string nome, int quantidade, string fornecedor) : this()
        {
            Id = id;
            Nome = nome;
            Quantidade = quantidade;
            Fornecedor = fornecedor;
        }
    }
}
