using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetshopMiau.Core;

public class Cliente
{
    public int Id { get; set; } // Chave primária (EF Core entende isso automaticamente)
    public string Nome { get; set; }
    public string Telefone { get; set; }
    public string Endereco { get; set; }

    // Propriedade de Navegação: Um cliente pode ter uma coleção (lista) de pets.
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}