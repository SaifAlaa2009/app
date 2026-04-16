using Club.Models;
using Club.Repo.Interfaces;
using Club.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Club.Controllers
{
    public class RegistrationController : Controller
    {
        private readonly IRegistration register;
        private readonly IMember member;
        private readonly IActivity activity;
        public RegistrationController(IRegistration register, IMember member, IActivity activity)
        {
            this.register = register;
            this.member = member;
            this.activity = activity;
        }
        // GET: RegistrationController
        public IActionResult Index()
        {
            var res = register.GetAllRegistrations();
            return View(res);
        }

        // GET: RegistrationController/Details/5
        public IActionResult Details(int id)
        {
            var res = register.GetById(id);
            return View(res);
        }

        // GET: RegistrationController/Create
        public IActionResult Create()
        {
            var data = new RegistrationVM()
            {
                Members = member.GetAllMembers(),
                Activities = activity.GetAllActivities()
            };
            return View(data);
        }

        // POST: RegistrationController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(RegistrationVM collection)
        {
            var res = new Registration()
            {
                RegistrationId = collection.Id,
                MemberId = collection.MemberId,
                ActivityId = collection.ActivityId,
                RegistrationDate = collection.RegistrationDate
            };
            register.AddRegistration(res);
            return RedirectToAction(nameof(Index));
        }

        // GET: RegistrationController/Edit/5
        public IActionResult Edit(int id)
        {
            var exi = register.GetById(id);
            var res = new RegistrationVM()
            {
                Activities = activity.GetAllActivities(),
                ActivityId = exi.ActivityId,
                RegistrationDate = exi.RegistrationDate,
                Id = exi.RegistrationId,
                MemberId= exi.MemberId,
                Members = member.GetAllMembers(),
                
            };
            return View(res);
        }

        // POST: RegistrationController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, RegistrationVM collection)
        {
            register.UpdateRegistration(collection);
            return RedirectToAction(nameof(Index));
        }

        // GET: RegistrationController/Delete/5
        public IActionResult Delete(int id)
        {
            var res = register.GetById(id);
            return View(res);
        }

        // POST: RegistrationController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            register.DeleteRegistration(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
