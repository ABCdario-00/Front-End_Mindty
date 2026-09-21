using System;
using System.Collections.Generic;
using System.Text;

namespace Mindity_front.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CodigoConta { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
    }
}
