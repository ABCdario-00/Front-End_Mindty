using System;
using System.Collections.Generic;
using System.Text;

namespace Mindity_front.Models;

public class Contato
{
    public int Id { get; set; }
    public string? NomeExibicao { get; set; }
    public string? NomeOriginal { get; set; }
    public string? CodigoAmizade { get; set; }
    public string? Telefone { get; set; }
    public bool IsEmergencia { get; set; }
}
