using System.Linq;
using System.Collections.Generic;
using System;

namespace Almoxarifado
{
    public class Sala
    {
        private int _capacidade;

        public int Id { get; set; }
        public string Nome { get; set; }
        public string Localizacao { get; set; }

        public List<Item> Items { get; set; } = new List<Item>();

        public int Capacidade
        {
            get => _capacidade;
            set => _capacidade = value > 0 ? value
                : throw new ArgumentException("Capacidade deve ser maior que zero");
        }
        public Sala()
        {
            Nome = string.Empty;
            Localizacao = string.Empty;
            Capacidade = 1;
        }

        public Sala(int id, string nome, string localizacao, int capacidadePessoas) : this()
        {
            Id = id;
            Nome = nome;
            Localizacao = localizacao;
            Capacidade = capacidadePessoas;
        }


        public void AdicionarItem(Item item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Item não pode ser nulo");

            Items.Add(item);
        }

        public bool RemoverItem(int itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            return item != null && Items.Remove(item);
        }


    }
}