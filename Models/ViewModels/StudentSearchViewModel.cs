using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Models.ViewModels
{
    public class StudentSearchViewModel
    {
        // 搜索条件属性
        [Display(Name = "Student Name")]
        public string SearchName { get; set; }

        [Display(Name = "Address Contains")]
        public string SearchAddress { get; set; }

        [Display(Name = "Campus")]
        public int? SelectedCampusId { get; set; }

        // 校区下拉列表
        public IEnumerable<SelectListItem> Campuses { get; set; }

        // 搜索结果
        public List<Student> SearchResults { get; set; }

        // 统计信息
        public int TotalResults { get; set; }

        [Display(Name = "Show All Students")]
        public bool ShowAll { get; set; }

        public StudentSearchViewModel()
        {
            SearchResults = new List<Student>();
            Campuses = new List<SelectListItem>();
        }
    }
}