using Microsoft.AspNetCore.Mvc.Rendering;

namespace CK_Maintenance.ViewModel
{
    public class RequestTypeVM
    {
        public int RequestTypeId { get; set; }

        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string Name { get; set; }

        public List<SelectListItem> Categories { get; set; } = new();
    }
}
