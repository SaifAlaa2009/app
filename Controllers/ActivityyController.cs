using Club.Models;
using Club.Repo.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Club.Controllers
{
    public class ActivityyController : Controller
    {
        private readonly IActivity repo;
        public ActivityyController(IActivity repo)
        {
            this.repo = repo;
        }
        // GET: ActivityyController
        public IActionResult Index(string? searchString)
        {
            if (string.IsNullOrEmpty(searchString))
            {
                var res = repo.GetAllActivities();
                return View(res);

            }
            else
            {
                var res = repo.GetByName(searchString);
                return View(res);

            }
           
        }
        // GET: ActivityyController/Details/5
        public IActionResult Details(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // GET: ActivityyController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ActivityyController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Activityy collection)
        {
            repo.AddActivity(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: ActivityyController/Edit/5
        public IActionResult Edit(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // POST: ActivityyController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Activityy collection)
        {
            repo.UpdateActivity(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: ActivityyController/Delete/5
        public IActionResult Delete(int id)
        {
            var res = repo.GetById(id);
            return View(res);
        }

        // POST: ActivityyController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            repo.DeleteActivity(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
