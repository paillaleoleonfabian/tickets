using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tickets.Application.DTOs;

namespace Tickets.Application.Interfaces
{
    public interface ITicketService
    {
        Task<List<TicketDto>> ObtenerTicketsAsync();
    }
}
