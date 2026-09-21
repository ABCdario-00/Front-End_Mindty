using System;
using System.Collections.Generic;
using System.Text;

namespace Mindity_front.Models
{
    public class Vinculo
    {
        public int Id { get; set; }
        public Usuario PessoaVinculada { get; set; } = new Usuario();
        public string TipoVinculo { get; set; } = string.Empty;
        public DateTime DataInicio { get; set; }
    }
}
