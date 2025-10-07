using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetshopMiau.Core;


public class Pet
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Especie { get; set; } // Ex: "Cachorro", "Gato"
    public string Raca { get; set; }
    public string Porte { get; set; } // Novo campo
    public DateTime? DataNascimento { get; set; } // Novo campo
    public string Observacoes { get; set; }

    // Chave Estrangeira: Para ligar o Pet ao seu Dono (Cliente)
    public int ClienteId { get; set; }
    // Propriedade de Navegação: Acesso direto ao objeto Cliente
    public Cliente Cliente { get; set; }
}