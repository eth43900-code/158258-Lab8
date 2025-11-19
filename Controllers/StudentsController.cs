using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using WebApplication1.Models;
using WebApplication1.Models.ViewModels;

namespace WebApplication1.Controllers
{
    public class StudentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Students - 支持搜索和过滤
        public ActionResult Index(string searchName, int? campusId, string searchAddress)
        {
            // 获取所有学生，包括校区信息
            var students = db.Students.Include(s => s.Campus).AsQueryable();

            // 应用搜索过滤器
            if (!string.IsNullOrEmpty(searchName))
            {
                students = students.Where(s => s.Name.Contains(searchName));
            }

            if (!string.IsNullOrEmpty(searchAddress))
            {
                students = students.Where(s => s.Address.Contains(searchAddress));
            }

            if (campusId.HasValue && campusId > 0)
            {
                students = students.Where(s => s.CampusID == campusId.Value);
            }

            // 使用ViewBag传递校区列表（简单搜索）
            ViewBag.CampusId = new SelectList(db.UniversityCampuses, "ID", "Name", campusId);
            ViewBag.SearchName = searchName;
            ViewBag.SearchAddress = searchAddress;
            ViewBag.SelectedCampusId = campusId;

            return View(students.ToList());
        }

        // GET: Students/AdvancedSearch - 高级搜索页面
        public ActionResult AdvancedSearch()
        {
            var viewModel = new StudentSearchViewModel
            {
                Campuses = db.UniversityCampuses
                    .Select(c => new SelectListItem
                    {
                        Value = c.ID.ToString(),
                        Text = c.Name
                    })
                    .ToList()
            };

            // 添加"All Campuses"选项
            viewModel.Campuses = new[] { new SelectListItem { Value = "", Text = "All Campuses" } }
                .Concat(viewModel.Campuses);

            return View(viewModel);
        }

        // POST: Students/AdvancedSearch - 处理高级搜索
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AdvancedSearch(StudentSearchViewModel searchModel)
        {
            if (ModelState.IsValid)
            {
                // 获取所有学生，包括校区信息
                var students = db.Students.Include(s => s.Campus).AsQueryable();

                // 应用搜索过滤器
                if (!string.IsNullOrEmpty(searchModel.SearchName))
                {
                    students = students.Where(s => s.Name.Contains(searchModel.SearchName));
                }

                if (!string.IsNullOrEmpty(searchModel.SearchAddress))
                {
                    students = students.Where(s => s.Address.Contains(searchModel.SearchAddress));
                }

                if (searchModel.SelectedCampusId.HasValue && searchModel.SelectedCampusId > 0)
                {
                    students = students.Where(s => s.CampusID == searchModel.SelectedCampusId.Value);
                }

                // 准备校区下拉列表数据
                searchModel.Campuses = db.UniversityCampuses
                    .Select(c => new SelectListItem
                    {
                        Value = c.ID.ToString(),
                        Text = c.Name
                    })
                    .ToList();

                // 添加"All Campuses"选项
                searchModel.Campuses = new[] { new SelectListItem { Value = "", Text = "All Campuses" } }
                    .Concat(searchModel.Campuses);

                // 设置结果
                searchModel.SearchResults = students.ToList();
                searchModel.TotalResults = searchModel.SearchResults.Count;
            }
            else
            {
                // 如果模型验证失败，重新准备校区列表
                searchModel.Campuses = db.UniversityCampuses
                    .Select(c => new SelectListItem
                    {
                        Value = c.ID.ToString(),
                        Text = c.Name
                    })
                    .ToList();

                searchModel.Campuses = new[] { new SelectListItem { Value = "", Text = "All Campuses" } }
                    .Concat(searchModel.Campuses);
            }

            return View(searchModel);
        }

        // GET: Students/CampusStudents/5 - 显示特定校区的学生
        public ActionResult CampusStudents(int? campusId)
        {
            if (campusId == null)
            {
                return HttpNotFound();
            }

            var campus = db.UniversityCampuses.Find(campusId);
            if (campus == null)
            {
                return HttpNotFound();
            }

            ViewBag.CampusName = campus.Name;
            ViewBag.CampusId = campusId;

            var students = db.Students
                .Include(s => s.Campus)
                .Where(s => s.CampusID == campusId)
                .ToList();

            return View(students);
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Student student = db.Students
                .Include(s => s.Campus)
                .FirstOrDefault(s => s.ID == id);

            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create(int? campusId)
        {
            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", campusId);
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();

                if (Request.UrlReferrer != null && Request.UrlReferrer.ToString().Contains("CampusStudents"))
                {
                    return RedirectToAction("CampusStudents", new { campusId = student.CampusID });
                }
                return RedirectToAction("Index");
            }

            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }

            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CampusID = new SelectList(db.UniversityCampuses, "ID", "Name", student.CampusID);
            return View(student);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}