using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulation_29.Context;
using Simulation_29.Models;
using Simulation_29.ViewModels.GolfViewModels;
using System.Diagnostics;

namespace Simulation_29.Controllers
{
    public class HomeController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> IndexAsync()
        {
            var gloves = await _context.Golves.Select(x => new GolfGetVM()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ImagePath = x.ImagePath,
                Ticket = x.Ticket,
                Location = x.Location,
                Time = x.Time,
                CategoryName = x.Category.Name
            }).ToListAsync();
            return View(gloves);
        }
    }
}
