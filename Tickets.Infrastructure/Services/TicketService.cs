using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tickets.Application.DTOs;
using Tickets.Application.Interfaces;

namespace Tickets.Infrastructure.Services
{
    public class TicketService : ITicketService
    {
        public Task<List<TicketDto>> ObtenerTicketsAsync()
        {
            var tickets = new List<TicketDto>
            {
                new TicketDto { Id = 1, Titulo = "Falla en frenos", Estado = "ABIERTO" },
                new TicketDto { Id = 2, Titulo = "Cambio de aceite", Estado = "TERMINADO" },
                new TicketDto { Id = 3, Titulo = "Revisión de luces", Estado = "ABIERTO" }
            };

            return Task.FromResult(tickets);
        }
    }
}
