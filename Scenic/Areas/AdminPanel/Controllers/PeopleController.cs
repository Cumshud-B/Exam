using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scenic.Areas.AdminPanel.ViewModels;
using Scenic.Data;
using Scenic.Models;
using Scenic.Utilities.Enums;
using Sinaq1.Utilities.Extensions;

namespace Scenic.Areas.AdminPanel.Controllers;

[Area("AdminPanel")]

//[Authorize(Roles = "Admin, Moderator")]
public class PeopleController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public PeopleController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        List<GetPeopleVM> peopleVMs = await _context.Peoples.
            Where(p => !p.IsDeleted).
            Select(p => new GetPeopleVM
            {
                Id = p.Id,
                Name = p.Name,
                Image = p.Image
            })
            .ToListAsync();
        return View(peopleVMs);
    }


    public async Task<IActionResult> Detail(int? id)
    {
        if (id is null) return BadRequest();

        People? people = await _context.Peoples.FirstOrDefaultAsync(p => p.Id == id);

        if (people is null) return NotFound();

        DetailPeopleVM detailPeopleVM = new()
        {
            Image = people.Image,
            Name = people.Name,

        };

        return View(detailPeopleVM);
    }


    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreatePeopleVM createPeopleVM)
    {
        if (!ModelState.IsValid) return View(createPeopleVM);

        if (!createPeopleVM.Photo.CheckFileType("image/"))
        {
            ModelState.AddModelError(nameof(createPeopleVM.Photo), "Filetype is incorrect!");
            return View(createPeopleVM);
        }

        if (!createPeopleVM.Photo.CheckFileSize(FileSize.MB, 1))
        {
            ModelState.AddModelError(nameof(createPeopleVM.Photo), "Filesize is incorrect!");
            return View(createPeopleVM);
        }

        People people = new()
        {
            Name = createPeopleVM.Name,
            Image = await createPeopleVM.Photo.CreateFileAsync(_env.WebRootPath, "assets/images")
        };

        await _context.Peoples.AddAsync(people);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int? id)
    {
        if (id is null) return BadRequest();

        People? people = await _context.Peoples.FirstOrDefaultAsync(p => p.Id == id);

        if (people is null) return NotFound();

        UpdatePeopleVM updatePeopleVM = new()
        {
            Name = people.Name,
            Image = people.Image,
        };

        return View(updatePeopleVM);
    }


    [HttpPost]

    public async Task<IActionResult> Update(int? id, UpdatePeopleVM updatePeopleVM)
    {
        if (id is null) return BadRequest();

        People? people = await _context.Peoples.FirstOrDefaultAsync(p => p.Id == id);

        if (people is null) return NotFound();

        if (!ModelState.IsValid) return View(updatePeopleVM);

        if (updatePeopleVM.Photo is not null)
        {
            if (!updatePeopleVM.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError(nameof(updatePeopleVM.Photo), "Filetype is incorrect!");
                return View(updatePeopleVM);
            }

            if (!updatePeopleVM.Photo.CheckFileSize(FileSize.MB, 1))
            {
                ModelState.AddModelError(nameof(updatePeopleVM.Photo), "Filesize is incorrect!");
                return View(updatePeopleVM);
            }

            string fileName = await updatePeopleVM.Photo.CreateFileAsync(_env.WebRootPath, "assets/images");

            updatePeopleVM.Image.DeleteFile(_env.WebRootPath, "assets/images");

            people.Image = fileName;
        }


        people.Name = updatePeopleVM.Name;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));

    }

    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null) return BadRequest();

        People? people = await _context.Peoples.FirstOrDefaultAsync(p => p.Id == id);

        if (people is null) return NotFound();

        people.Image.DeleteFile(_env.WebRootPath, "assets/images");

        _context.Peoples.Remove(people);

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}