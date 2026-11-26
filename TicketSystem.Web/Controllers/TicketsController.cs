using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TicketSystem.Web.Models;
using TicketSystem.Web.Services;

namespace TicketSystem.Web.Controllers
{
    public class TicketsController : Controller
    {
        private readonly TicketApiService _ticketApiService;

        public TicketsController(TicketApiService ticketApiService)
        {
            _ticketApiService = ticketApiService;
        }

        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketApiService.GetAllTicketsAsync();
            return View(tickets);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketApiService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketViewModel ticket)
        {
            if (ModelState.IsValid)
            {
                await _ticketApiService.CreateTicketAsync(ticket);
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _ticketApiService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TicketViewModel ticket)
        {
            if (id != ticket.Id) return NotFound();

            if (ModelState.IsValid)
            {
                await _ticketApiService.UpdateTicketAsync(id, ticket);
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketApiService.GetTicketByIdAsync(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ticketApiService.DeleteTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
