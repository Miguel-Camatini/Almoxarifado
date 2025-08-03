using System.Linq;
using System.Collections.Generic;
using System;
using Org.BouncyCastle.Asn1.X509;

namespace Almoxarifado
{
    public class Sala
    {
        private int _capacidade;

        public int Id { get; set; }
        public string Nome { get; set; }
        public string Localizacao { get; set; }
        public int IdCriador { get; set; }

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
            IdCriador = -1; // Valor padrão para indicar que não há criador definido
        }

        public Sala(int id, string nome, string localizacao, int capacidadePessoas, int idCriador) : this()
        {
            Id = id;
            Nome = nome;
            Localizacao = localizacao;
            Capacidade = capacidadePessoas;
            IdCriador = idCriador;
        }


       


    }
}