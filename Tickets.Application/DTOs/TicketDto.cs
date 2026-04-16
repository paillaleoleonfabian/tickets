using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tickets.Application.DTOs
{
    public class TicketDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        //public int Idticket_taller { get; set; }
        //public string Numero_ticket { get; set; }
        //public string Rut_conductor { get; set; }
        //public string Patente { get; set; }
        //public string Kilometraje { get; set; }
        //public string ExplicacionFalla { get; set; }
        //public DateTime FechaIncidente { get; set; }
        //public DateTime FechaCreacion { get; set; }
        //public string DetalleReparacion { get; set; }
        //public DateTime FechaCierre { get; set; }
        //public string TicketInventario { get; set; }
        //public string RutTaller { get; set; }
        //public string Estado { get; set; }
    }
}
