using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Senai_estacionamento.Models
{
    public class Historico
    {
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public DateTime Entrada { get; set; }
        public DateTime Saida { get; set; }
        public double Horas { get; set; }
        public decimal Valor { get; set; }
    }
}