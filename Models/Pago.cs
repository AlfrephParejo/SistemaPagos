using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaPagos.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public decimal Valor { get; set; }
        public DateTime FechaPago { get; set; }
        public string Concepto { get; set; }
    
    }
        
}
