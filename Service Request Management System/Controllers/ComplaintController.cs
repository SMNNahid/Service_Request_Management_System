using ComplaintMVC.Models;
using System.Linq;
using System.Web.Mvc;

namespace ComplaintMVC.Controllers
{
    public class ComplaintController : Controller
    {
        private AppDbContext db = new AppDbContext();

        // GET: Create complaint
        public ActionResult Create()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Complaint model)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                model.UserId = (int)Session["UserId"];
                model.Status = "Pending";
                model.CreatedDate = System.DateTime.Now;
                db.Complaints.Add(model);
                db.SaveChanges();
                return RedirectToAction("MyComplaints");
            }

            ViewBag.Categories = new SelectList(db.Categories.ToList(), "CategoryId", "Name", model.CategoryId);
            return View(model);
        }

        public ActionResult MyComplaints()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            int uid = (int)Session["UserId"];
            var complaints = db.Complaints.Where(c => c.UserId == uid).OrderByDescending(c => c.CreatedDate).ToList();
            return View(complaints);
        }

        public ActionResult Details(int id)
        {
            var complaint = db.Complaints.Find(id);
            if (complaint == null) return HttpNotFound();

            // only owner or admin can view
            var role = Session["Role"]?.ToString();
            var uid = Session["UserId"] != null ? (int)Session["UserId"] : 0;

            if (role != "Admin" && complaint.UserId != uid) return new HttpStatusCodeResult(403);
            return View(complaint);
        }
    }
}
