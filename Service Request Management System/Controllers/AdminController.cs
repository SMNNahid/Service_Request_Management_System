using ComplaintMVC.Models;
using System.Linq;
using System.Web.Mvc;

namespace ComplaintMVC.Controllers
{
    public class AdminController : Controller
    {
        private AppDbContext db = new AppDbContext();

        private bool IsAdmin()
        {
            return Session["Role"] != null && Session["Role"].ToString() == "Admin";
        }

        public ActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var stats = new
            {
                Pending = db.Complaints.Count(c => c.Status == "Pending"),
                InProgress = db.Complaints.Count(c => c.Status == "In Progress"),
                Resolved = db.Complaints.Count(c => c.Status == "Resolved"),
                Total = db.Complaints.Count()
            };
            ViewBag.Stats = stats;
            var list = db.Complaints.OrderByDescending(c => c.CreatedDate).ToList();
            return View(list);
        }

        public ActionResult Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var model = db.Complaints.Find(id);
            if (model == null) return HttpNotFound();
            ViewBag.Categories = new SelectList(db.Categories, "CategoryId", "Name", model.CategoryId);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Complaint model)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var c = db.Complaints.Find(model.ComplaintId);
            if (c == null) return HttpNotFound();

            c.Title = model.Title;
            c.Description = model.Description;
            c.CategoryId = model.CategoryId;
            c.Status = model.Status;
            c.AssignedTo = model.AssignedTo;
            c.UpdatedDate = System.DateTime.Now;

            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
