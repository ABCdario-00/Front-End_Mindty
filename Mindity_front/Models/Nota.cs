using System;
using System.Collections.Generic;
using System.Text;

namespace Mindity_front.Models
{
    public class Nota
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Conteudo { get; set; } = string.Empty;

        public DateTime DataCriacao { get; set; }

        public bool IsCompartilhada { get; set; }

        public int UsuarioId { get; set; }
    }
}
