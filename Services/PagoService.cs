using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using SistemaPagos.Models;
using System.Linq;

namespace SistemaPagos.Services
{
    public class PagoService
    {
        private List<Pago> pagos = new();

        private int siguienteId = 1;

        public void Agregar(Pago pago)
        {
            pago.Id = siguienteId++;
            pagos.Add(pago);

        }

        public List<Pago> ObtenerTodos()
        {
            return pagos;

        }

        public decimal ObtenerTotalIngresos()
        {
            return pagos.Sum(p => p.Valor);
        }



    }




}
