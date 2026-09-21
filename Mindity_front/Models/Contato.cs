using System;
using System.Collections.Generic;
using System.Text;

namespace Mindity_front.Models
{
    public class Contato
    {
        public int Id { get; set; }
        public string NomeExibicao { get; set; } = string.Empty;
        public string Relacao { get; set; } = string.Empty;
        public bool IsEmergencia { get; set; }
    }
}
