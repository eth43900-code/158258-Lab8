using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;


namespace WebApplication1.Controllers
{
    public class UniversityCampusesController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: UniversityCampuses
        public ActionResult Index()
        {
            return View(db.UniversityCampuses.ToList());
        }

        // GET: UniversityCampuses/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            // Include Students to display them in Details view
            UniversityCampus universityCampus = db.UniversityCampuses
                .Include(c => c.Students)
                .FirstOrDefault(c => c.ID == id);

            if (universityCampus == null)
            {
                return HttpNotFound();
            }
            return View(universityCampus);
        }

        // GET: UniversityCampuses/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UniversityCampuses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                db.UniversityCampuses.Add(universityCampus);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(universityCampus);
        }
        // GET: UniversityCampuses/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            UniversityCampus universityCampus = db.UniversityCampuses.Find(id);
            if (universityCampus == null)
            {
                return HttpNotFound();
            }

            return View(universityCampus);
        }

        // POST: UniversityCampuses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name")] UniversityCampus universityCampus)
        {
            if (ModelState.IsValid)
            {
                db.Entry(universityCampus).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(universityCampus);
        }

    }
}