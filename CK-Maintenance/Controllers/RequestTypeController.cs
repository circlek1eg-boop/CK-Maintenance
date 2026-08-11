using CK_Maintenance.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace CK_Maintenance.Controllers
{
    public class RequestTypeController : BaseController
    {
        private string connStr = string.Format("Server=192.168.1.208;User ID=sa;Password=P@ssw0rd123;Database=TopSoft;Connect Timeout=10200;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False;");
        #region RequestTypes
        public IActionResult RequestTypes()
        {
            List<RequestTypeVM> list = new();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string q = @"
        SELECT
            P.RequestTypeId,
            P.Name,
            P.CategoryId,
            C.CategoryName
        FROM CK_Maint_ProblemTypes P
        INNER JOIN CK_Maint_Categories C
            ON P.CategoryId = C.CategoryId
        ORDER BY C.CategoryName, P.Name";

                SqlCommand cmd = new SqlCommand(q, con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new RequestTypeVM
                    {
                        RequestTypeId = Convert.ToInt32(dr["RequestTypeId"]),
                        CategoryId = Convert.ToInt32(dr["CategoryId"]),
                        CategoryName = dr["CategoryName"].ToString(),
                        Name = dr["Name"].ToString()
                    });
                }
            }

            // ✅ هنا الصح: تجيب التصنيفات فقط
            List<SelectListItem> categories = new();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string q = "SELECT CategoryId, CategoryName FROM CK_Maint_Categories";

                SqlCommand cmd = new SqlCommand(q, con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    categories.Add(new SelectListItem
                    {
                        Value = dr["CategoryId"].ToString(),
                        Text = dr["CategoryName"].ToString()
                    });
                }
            }

            ViewBag.Categories = categories;

            return View(list);
        }
        public IActionResult AddRequestType()
        {
            RequestTypeVM model = new();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT CategoryId, CategoryName FROM CK_Maint_Categories ORDER BY CategoryName",
                    con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    model.Categories.Add(new SelectListItem
                    {
                        Value = dr["CategoryId"].ToString(),
                        Text = dr["CategoryName"].ToString()
                    });
                }
            }

            return View(model);
        }
        [HttpPost]
        public IActionResult AddRequestType(RequestTypeVM model)
        {
            if (string.IsNullOrWhiteSpace(model.Name))
                return BadRequest("اسم المشكلة مطلوب");

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string insert = @"
        INSERT INTO CK_Maint_ProblemTypes(CategoryId, Name)
        VALUES(@CategoryId,@Name)";

                SqlCommand cmd = new SqlCommand(insert, con);

                cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
                cmd.Parameters.AddWithValue("@Name", model.Name);

                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "تمت الإضافة بنجاح";

            return RedirectToAction(nameof(RequestTypes));
        }
        public IActionResult EditRequestType(int id)
        {
            RequestTypeVM model = new();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string q = @"
        SELECT RequestTypeId,
               CategoryId,
               Name
        FROM CK_Maint_ProblemTypes
        WHERE RequestTypeId=@Id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@Id", id);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    model.RequestTypeId = Convert.ToInt32(dr["RequestTypeId"]);
                    model.CategoryId = Convert.ToInt32(dr["CategoryId"]);
                    model.Name = dr["Name"].ToString();
                }

                dr.Close();

                cmd = new SqlCommand(
                    "SELECT CategoryId, CategoryName FROM CK_Maint_Categories ORDER BY CategoryName",
                    con);

                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    model.Categories.Add(new SelectListItem
                    {
                        Value = dr["CategoryId"].ToString(),
                        Text = dr["CategoryName"].ToString()
                    });
                }
            }

            return View(model);
        }
        private List<SelectListItem> GetCategories()
        {
            List<SelectListItem> categories = new();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT CategoryId, CategoryName FROM CK_Maint_Categories ORDER BY CategoryName",
                    con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    categories.Add(new SelectListItem
                    {
                        Value = dr["CategoryId"].ToString(),
                        Text = dr["CategoryName"].ToString()
                    });
                }
            }

            return categories;
        }
        [HttpPost]
       //[ValidateAntiForgeryToken]
        public IActionResult EditRequestType(RequestTypeVM model)
        {
            //if (!ModelState.IsValid)
            //{
            //    // إعادة تحميل قائمة التصنيفات لأن الـ View تحتاجها
            //    model.Categories = GetCategories();
            //    return View(model);
            //}

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                string sql = @"
UPDATE CK_Maint_ProblemTypes
SET
    CategoryId = @CategoryId,
    Name = @Name
WHERE RequestTypeId = @RequestTypeId";

                using SqlCommand cmd = new SqlCommand(sql, con);

                cmd.Parameters.AddWithValue("@RequestTypeId", model.RequestTypeId);
                cmd.Parameters.AddWithValue("@CategoryId", model.CategoryId);
                cmd.Parameters.AddWithValue("@Name", model.Name.Trim());

                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "تم التعديل بنجاح";

            return RedirectToAction(nameof(RequestTypes));
        }
        public IActionResult DeleteRequestType(int id)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM CK_Maint_ProblemTypes WHERE RequestTypeId=@Id",
                    con);

                cmd.Parameters.AddWithValue("@Id", id);

                cmd.ExecuteNonQuery();
            }

            TempData["SuccessMessage"] = "تم الحذف بنجاح";

            return RedirectToAction(nameof(RequestTypes));
        }
        #endregion

    }
}
