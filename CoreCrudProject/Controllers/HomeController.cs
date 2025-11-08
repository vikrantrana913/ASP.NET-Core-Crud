using System.Diagnostics;
using CoreCrudProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CoreCrudProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly CandidateDbContext _context;

        private readonly IWebHostEnvironment _env;

        public HomeController(CandidateDbContext db,IWebHostEnvironment ev)
        {
            _context = db;
            _env = ev;
        }

        public IActionResult Index()
        { 
            List<CandidateDbModel> candidateDbModels = _context.GetAllCandidates();
            return View(candidateDbModels);
        }

        public IActionResult Create()
        {
            var rowCounrty = _context.GetCountryList();
            ViewBag.Country = new SelectList(rowCounrty, "CountryId", "CountryName");
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CandidateDbModel candidateDb)
        {
            if (ModelState.IsValid)
            {
                if (candidateDb.Photo != null && candidateDb.Photo.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "Images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(candidateDb.Photo.FileName);
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        candidateDb.Photo.CopyTo(fileStream);
                    }

                    // Save file name or relative path to DB
                    candidateDb.PhotoPath = fileName;
                }

                // Call your ADO.NET method to insert record
                _context.AddCandidate(candidateDb);

                return RedirectToAction("Index");
            }

            return View(candidateDb);
        }

        public IActionResult Delete(int id)
        {
            _context.DeleteData(id);
            return RedirectToAction("Index");
        }
        public IActionResult Details(int id)
        {
            var candidate = _context.GetCandidateById(id);
            return View(candidate);
        }
        public IActionResult Update(int id)
        {
            var rowCounrty = _context.GetCountryList();
            ViewBag.Country = new SelectList(rowCounrty, "CountryId", "CountryName");
            var candidate = _context.GetCandidateById(id);
            return View(candidate);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult update(CandidateDbModel candidateDb,int iD)
        {
            if (ModelState.IsValid)
            {
                if (candidateDb.Photo != null && candidateDb.Photo.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_env.WebRootPath, "Images");

                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(candidateDb.Photo.FileName);
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        candidateDb.Photo.CopyTo(fileStream);
                    }

                    // Save file name or relative path to DB
                    candidateDb.PhotoPath = fileName;
                }

                // Call your ADO.NET method to insert record
                _context.UpdateCandidateData(candidateDb,iD);

                return RedirectToAction("Index");
            }
            else
            {
                return View(candidateDb);
            }
        }

        [HttpPost]
        public JsonResult GetStateName(int countryId)
        {
            var state=_context.GetStateList(countryId);
            return Json(state);
        }

        [HttpPost]
        public JsonResult GetCityName(int stateId)
        {
            var city = _context.GetCityList(stateId);
            return Json(city);
        }

      

      
    }
}
