using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Simulation_29.Context;
using Simulation_29.Helper;
using Simulation_29.Models;
using Simulation_29.ViewModels.GolfViewModels;

namespace Simulation_29.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class GolfController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly string _folderPath;

        public GolfController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
            _folderPath = Path.Combine(_environment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var gloves = await _context.Golves.Select(x => new GolfGetVM()
            {
                Id=x.Id,
                Name=x.Name,
                Description=x.Description,
                ImagePath=x.ImagePath,
                Ticket=x.Ticket,
                Location=x.Location,
                Time=x.Time,
                CategoryName=x.Category.Name
            }).ToListAsync();
            return View(gloves);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await _sendCategoryViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(GolfCreateVM vm)
        {
            await _sendCategoryViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existCtaegory = await _context.Categories.AnyAsync(c=>c.Id==vm.CategoryId);
            if (!existCtaegory)
            {
                ModelState.AddModelError("CategoryId", "bele category yoxdur");
                return View(vm);
            }
            if (!vm.Image.CheckSize(5))
            {
                ModelState.AddModelError("Image", "Olcu 5mb kicik olmalidi");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "Image tipinde olmaldidi");
                return View(vm);
            }
            string uniqueFilePath = await vm.Image.FileUploadAsync(_folderPath);
            Golf golf = new()
            {
                Name = vm.Name,
                Description = vm.Description,
                Ticket = vm.Ticket,
                Location = vm.Location,
                Time = vm.Time,
                CategoryId = vm.CategoryId,
                ImagePath = uniqueFilePath
            };
            await _context.Golves.AddAsync(golf);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var golf = await _context.Golves.FindAsync(id);
            if(golf is null)
            {
                return NotFound();
            }
            GolfUpdateVM vm = new()
            {
                Name = golf.Name,
                Description=golf.Description,
                Ticket=golf.Ticket,
                Time=golf.Time,
                Location=golf.Location,
                CategoryId=golf.CategoryId
            };
            await _sendCategoryViewBag();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Update(GolfUpdateVM vm)
        {
            await _sendCategoryViewBag();
            if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var existCtaegory = await _context.Categories.AnyAsync(c => c.Id == vm.CategoryId);
            if (!existCtaegory)
            {
                ModelState.AddModelError("CategoryId", "bele category yoxdur");
                return View(vm);
            }
            if (!vm.Image.CheckSize(5))
            {
                ModelState.AddModelError("Image", "Olcu 5mb kicik olmalidi");
                return View(vm);
            }
            if (!vm.Image.CheckType("image"))
            {
                ModelState.AddModelError("Image", "Image tipinde olmaldidi");
                return View(vm);
            }
            var existGolf = await _context.Golves.FindAsync(vm.Id);
            existGolf.Name = vm.Name;
            existGolf.Description = vm.Description;
            existGolf.Time = vm.Time;
            existGolf.Ticket = vm.Ticket;
            existGolf.CategoryId = vm.CategoryId;
            existGolf.Location = vm.Location;
            if(vm.Image is { })
            {
                string uniqueFileName = await vm.Image.FileUploadAsync(_folderPath);
                string oldFileName = Path.Combine(_folderPath, existGolf.ImagePath);
                FileHelper.DeleteFile(oldFileName);
                existGolf.ImagePath = uniqueFileName;
            }
            _context.Golves.Update(existGolf);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int id)
        {
            var golf = await _context.Golves.FindAsync(id);
            if(golf is null)
            {
                return NotFound();
            }
            _context.Golves.Remove(golf);
            await _context.SaveChangesAsync();
            string deleteFileName = Path.Combine(_folderPath, golf.ImagePath);
            FileHelper.DeleteFile(deleteFileName);
            return RedirectToAction(nameof(Index));
        }
        private async Task _sendCategoryViewBag()
        {
            var categories = await _context.Categories.Select(c => new SelectListItem()
            {
                Value = c.Id.ToString(),
                Text = c.Name

            }).ToListAsync();
            ViewBag.Categories = categories;

        }
    }
}
