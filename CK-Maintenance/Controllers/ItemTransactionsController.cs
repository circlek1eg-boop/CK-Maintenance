
using CK_Maintenance.DTO;
using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.ItemTransactions;
using CK_Maintenance.Service;
using CK_Maintenance.ViewModel;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MimeKit;
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace CK_Maintenance.Controllers
{
    public class ItemTransactionsController : BaseController
    {
        private readonly UltraMsgService _ultraMsg;
        private readonly IItemTransactionsRepo _ItemTransactionsRepo;
        private readonly SalesData _SalesData;
        private readonly IHubContext<TicketHub> _hubContext;
        public ItemTransactionsController(IHubContext<TicketHub> hubContext,UltraMsgService ultraMsg,IItemTransactionsRepo ItemTransactionsRepo, SalesData salesData)
        {
            _ItemTransactionsRepo = ItemTransactionsRepo;
            _SalesData = salesData;
            _ultraMsg = ultraMsg;
            _hubContext = hubContext;
        }
        [HttpPost]
        public IActionResult LoadTickets(
            string User,
            string Employeee,
            string StartDate,
            string EndDate,
            string Branch,
            string Status)
        {
            int draw = Convert.ToInt32(Request.Form["draw"]);
            int start = Convert.ToInt32(Request.Form["start"]);
            int length = Convert.ToInt32(Request.Form["length"]);

            string user = null;

            if (Role != "FullAccess" &&
                Role != "IT_Leader" &&
                Role != "IT" &&
                Role != "AK")
            {
                user = username;
            }

            if (Role == "DriverHead")
                Status = "6,7";

            if (Role == "DriverFactory")
                Status = "8,9";

            var data = _ItemTransactionsRepo
                .GetAllItemTransactionsCodes(user, Employeee, StartDate, EndDate, Branch, Status)
                .Where(x => x.CategoryId != "6");
            var result = data
    .OrderByDescending(x =>
        DateTime.TryParse(x.CreatedDateTime, out var dt)
            ? dt
            : DateTime.MinValue);

            int recordsTotal = result.Count();

            var page = result
                   .OrderBy(x => x.ItemStatus)
 .Skip(start)
                .Take(length)
                .Select(x => new
                {
                    transactionsCode = x.TransactionsCode,
                    createdAt = x.CreatedDateTime,
                    ip = x.IP,
                    itemName = x.ItemName,
                    itemStatus = x.ItemStatus,
                    itStatus = x.ItStatus,
                    serialNumber = x.SerialNumber,
                    comment = x.Comment,
                    updatedBy = x.UpdatedBy,
                    branchName = x.BranchName,
                    employee = x.Employee,
                    phoneNumber = x.PhoneNumber,
                    filePath = x.FilePath,
                    categoryId = x.CategoryId,
                    itemCode = x.ItemCode,
                    deviceStatus = x.DeviceStatus,
                    problem = x.Problem,
                    arrived = x.Arrived
                })
                .ToList();

            return Json(new
            {
                draw,
                recordsTotal,
                recordsFiltered = recordsTotal,
                data = page
            });
        }
        [HttpPost]
        public async Task<JsonResult> UpdateArrivedStatus(int transactionCode)
        {
            try
            {
                await _ItemTransactionsRepo.UpdateArrivedStatus(transactionCode);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        
        [HttpPost]
        public async Task<JsonResult> UpdateMaintenance(int id, bool allow)
        {
            try
            {
                await _ItemTransactionsRepo.UpdateMaintenance(id,allow);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> IndexMaint(string User, string Employeee, string StartDate, string EndDate, string Branch, string Status)
        {
            ViewBag.VBUser = await _ItemTransactionsRepo.GetUserList();
            ViewBag.VBBranch = await _ItemTransactionsRepo.GetBranchList();
            ViewBag.HasPendingItems = false;
            ConnectionDB db = new ConnectionDB();
            List<SelectListItem> categories = new();

            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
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

            ViewBag.Categories = categories;
            string user = null;
            if(
                 Role != "FullAccess" &&
                 Role != "IT_Leader" &&
                 Role != "IT" &&
                 Role != "AK")
            {
                user = username;
            }
            if (Role == "DriverHead")
                Status = "6,7";
            if (Role == "DriverFactory")
                Status = "8,9";
            var data = _ItemTransactionsRepo.GetAllItemTransactionsCodes(user, Employeee, StartDate, EndDate, Branch, Status);
            var Customers = data
    .OrderByDescending(x => DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : DateTime.MinValue)
    .Select(x => new
    {
        x.CreatedDateTime,
        x.TransactionsCode,
        CreatedAtTime = DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : (DateTime?)null, // Safely parse to DateTime
        x.IP,
        x.ItemName,
        x.ItemStatus,
        x.ItStatus,
        x.SerialNumber,
        x.Createdby,
        x.UpdatedDateTime,
        x.UpdatedBy,
        x.BranchName,
        x.Comment,
        x.AllowMaint,
        x.Employee,
        x.PhoneNumber,
        x.FilePath,
        x.CategoryId,
        x.DeviceStatus,
        x.Problem,
        x.Arrived
    })
    .Where(x=>x.CategoryId=="6")
    .ToList();
            if (Customers.Count > 0)
                ViewBag.Customers = Customers;
            //   }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Index(string User, string Employeee, string StartDate,string EndDate,string Branch,string Status)
        {
            ViewBag.VBUser = await _ItemTransactionsRepo.GetUserList();
            ViewBag.VBBranch = await _ItemTransactionsRepo.GetBranchList();
            ViewBag.HasPendingItems = false;
            ConnectionDB db = new ConnectionDB();
            List<SelectListItem> categories = new();

            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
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

            ViewBag.Categories = categories;
            string user =null;
            if (
      Role != "FullAccess" &&
      Role != "IT_Leader" &&
      Role != "IT" &&
      Role != "AK")
            {
                user = username;
            }
            if (Role == "DriverHead")
                Status = "6,7";
            if (Role == "DriverFactory")
                Status = "8,9";
            var data =  _ItemTransactionsRepo.GetAllItemTransactionsCodes(user, Employeee, StartDate,  EndDate,  Branch, Status);
                var Customers = data
        .OrderByDescending(x => DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : DateTime.MinValue)
        .Select(x => new
        {
            x.CreatedDateTime,
            x.TransactionsCode,
            CreatedAtTime = DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : (DateTime?)null, // Safely parse to DateTime
            x.IP,
            x.ItemName,
            x.ItemStatus,
            x.ItStatus,
            x.SerialNumber,
            x.Comment,
            x.AllowMaint,
            x.Createdby,
            x.UpdatedDateTime,
            x.UpdatedBy,
            x.BranchName,
            x.Employee,
            x.PhoneNumber,
            x.FilePath,
            x.CategoryId,
            x.ItemCode,
            x.DeviceStatus,
            x.Problem,
            x.Arrived
        })
           .Where(x => x.CategoryId != "6")
           .OrderBy(x=>x.ItemStatus)
 .ToList();
                if (Customers.Count > 0)
                    ViewBag.Customers = Customers;
         //   }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> Maint_ExchangeItems()
        {
            ViewBag.VBUser = await _ItemTransactionsRepo.GetUserList();
            ViewBag.VBBranch = await _ItemTransactionsRepo.GetBranchList();
            ViewBag.HasPendingItems = false;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Maint_ExchangeItems(string User, string Employeee, string StartDate, string EndDate, string Branch, string StoreId)
        {
            ViewBag.VBUser = await _ItemTransactionsRepo.GetUserList();
            ViewBag.VBBranch = await _ItemTransactionsRepo.GetBranchList();
            ViewBag.HasPendingItems = false;
            string user = null;
            if (Isuser == "True")
                user = username;
            var data = _ItemTransactionsRepo.Maint_ExchangeItems(user, Employeee, StartDate, EndDate, Branch, StoreId);
            var Customers = data
    .OrderByDescending(x => DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : DateTime.MinValue)
    .Select(x => new
    {
        x.CreatedDateTime,
        x.TransactionsCode,
        CreatedAtTime = DateTime.TryParse(x.CreatedDateTime, out var dt) ? dt : (DateTime?)null, // Safely parse to DateTime
        x.ItemName,
        x.SerialNumber,
        x.Createdby,
        x.UpdatedDateTime,
        x.StoreName,
        x.BranchName,
        x.Employee,
        x.DeviceStatus,
        x.Arrived
    })
    .ToList();
            if (Customers.Count > 0)
                ViewBag.Customers = Customers;
            //   }
            return View();
        }
        [HttpGet]
        public JsonResult GetProblemTypes(int categoryId)
        {
            List<object> list = new();
            ConnectionDB db = new ConnectionDB();
            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
            {
                con.Open();

                string q = @"select RequestTypeId, Name from 
(SELECT RequestTypeId, Name,CategoryId
                     FROM CK_Maint_ProblemTypes
                     )s
                     WHERE CategoryId=@CategoryId
                     ORDER BY Name ";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new
                    {
                        id = dr["RequestTypeId"],
                        text = dr["Name"].ToString()
                    });
                }
            }

            return Json(list);
        }
        // Create
        public async Task<IActionResult> CreateItemTransactionsCode()
        {
          //SendSupportTeamEvaluationAsync();
            ViewBag.VBItem = await _ItemTransactionsRepo.GetItem();
            ConnectionDB db = new ConnectionDB();
            List<SelectListItem> problemTypes = new();

            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT distinct RequestTypeId,Name  FROM CK_Maint_ProblemTypes ",
                    con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    problemTypes.Add(new SelectListItem
                    {
                        Value = dr["RequestTypeId"].ToString(),
                        Text = dr["Name"].ToString()
                    });
                }
            }

            ViewBag.ProblemTypes = problemTypes;

            var userId = ViewBag.UserName;

      
            var data = TempData["SuccessMessage"];
            if (data != null)
            {
                TempData["SuccessMessage"] = "success";
            }
            return View();
        }
        public async Task SendSupportTeamEvaluationAsync()
        {
            ConnectionDB dB = new ConnectionDB();
            try
            {
                var employees = new List<(string Name, int Count)>();

                using (SqlConnection con = new SqlConnection(dB.TopSoftConnection))
                {
                    await con.OpenAsync();

                    string sql = @"
            SELECT Updatedby, COUNT(*) AS Total
            FROM
            (
                SELECT
                    ItemTrans.ItemSerial,
                    ItemTrans.CategoryId AS CategoryIdTrans,
                    Updatedby
                FROM CK_Maint_TicketsTrans ItemTrans
                LEFT JOIN
                (
                   

                    SELECT RequestTypeId serial,
                           Name,
                           '' SerialNumber,
                           '' Code,
                           CategoryId
                    FROM CK_Maint_ProblemTypes
                ) Item
                    ON Item.Serial = ItemTrans.ItemSerial
                   AND Item.CategoryId = ItemTrans.CategoryId
                LEFT JOIN Storeuser Store
                    ON Store.Username = ItemTrans.BranchName
            ) S
            WHERE Updatedby IS NOT NULL
              AND Updatedby <> ''
              AND CategoryIdTrans <> 6
            GROUP BY Updatedby
            ORDER BY COUNT(*) DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            employees.Add((
                                dr["Updatedby"].ToString()!,
                                Convert.ToInt32(dr["Total"])
                            ));
                        }
                    }
                }

                if (!employees.Any())
                    return;

                int totalTickets = employees.Sum(x => x.Count);

                var message = new StringBuilder();

                message.AppendLine("📊 *تقييم أداء فريق الدعم الفني*");
                message.AppendLine();
                message.AppendLine($"🎯 إجمالي الطلبات المنجزة: *{totalTickets}* طلب");
                message.AppendLine();
                message.AppendLine("🏆 *ترتيب أعضاء الفريق:*");
                message.AppendLine();

                int rank = 1;

                foreach (var emp in employees)
                {
                    double percentage =
                        totalTickets == 0
                            ? 0
                            : (emp.Count * 100.0 / totalTickets);

                    string icon = rank switch
                    {
                        1 => "🥇",
                        2 => "🥈",
                        3 => "🥉",
                        _ => "👨‍💻"
                    };

                    message.AppendLine(
                        $"{icon} *{emp.Name}*");
                    message.AppendLine(
                        $"📌 عدد الطلبات: {emp.Count} طلب ({percentage:0.#}%)");
                    message.AppendLine();

                    rank++;
                }

                message.AppendLine("👏 كل الشكر والتقدير لفريق الدعم الفني على جهودهم المميزة وسرعة الاستجابة.");

                //var result = await _ultraMsg.SendWhatsApp(
                //  // "120363071769356604@g.us",
                //  //"01005030611",
                //  "01110957301",
                //    message.ToString()
                //);
            }
            catch (Exception ex)
            {
                // Log Error
                throw new Exception("Error sending support team evaluation.", ex);
            }
        }
            [HttpPost]
        public async Task<IActionResult> CreateItemTransactionsCode(CkMaintTicketsTran ItemTransactions,string SerialNum)
        {
            //if (!ModelState.IsValid)
            //{
            //    await PopulateViewBags();
            //    return View(ItemTransactions);
            //}
            // دالة مساعدة لإعادة ملء البيانت في حال الفشل لمنع ظهور خطأ بالصفحة
            async Task PopulateViewBags()
            {
                ViewBag.VBItem = await _ItemTransactionsRepo.GetItem();
                ConnectionDB db = new ConnectionDB();
                List<SelectListItem> categories = new();

                using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT distinct RequestTypeId,Name  FROM CK_Maint_ProblemTypes ",
                        con);

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        categories.Add(new SelectListItem
                        {
                            Value = dr["RequestTypeId"].ToString(),
                            Text = dr["Name"].ToString()
                        });
                    }
                }

                ViewBag.Categories = categories;
            }
            if (string.IsNullOrWhiteSpace(username))
                {

                TempData["Error"] = "يرجي تسجيل الدخول مره أخري";
                await PopulateViewBags();
                return View(ItemTransactions); // نرجع الـ View مع الموديل وليس Redirect
            }
            if (string.IsNullOrWhiteSpace(ItemTransactions.PhoneNumber))
            {
                TempData["Error"] = "رقم الهاتف مطلوب";
                await PopulateViewBags();
                return View(ItemTransactions); // نرجع الـ View مع الموديل وليس Redirect
            }
            ItemTransactions.PhoneNumber = Regex.Replace(
                ItemTransactions.PhoneNumber ?? "",
                @"\D",
                ""
            );

            if (!Regex.IsMatch(ItemTransactions.PhoneNumber, @"^0\d{10}$"))
            {
                TempData["Error"] = "رقم الهاتف يجب أن يتكون من 11 رقم ويبدأ بـ 0";
                await PopulateViewBags();
                return View(ItemTransactions);
            }

            //if (string.IsNullOrWhiteSpace(ItemTransactions.Problem))
            //{
            //    TempData["Error"] = "يرجى كتابة وصف المشكلة";
            //    await PopulateViewBags();
            //    return View(ItemTransactions);
            //}
            //ItemTransactions.CategoryId = 0;
            //ItemTransactions.ItemSerial = 0;
            try
            {
                await _ItemTransactionsRepo.AddItemTransactionsCodeAsync(ItemTransactions, username, SerialNum);
                //var ticket = _ItemTransactionsRepo.GetTicketForEmail(ItemTransactions.Serial.ToString());
                //var tokens = GetFcmTokensForRoles("IT", "FullAccess");
                
                // =========================================================
                // 🚀 إرسال التيكيت الجديدة فوراً عبر SignalR لكل المتصلين
                // =========================================================
                //var newTicketData = new
                //{
                //    transactionsCode = ticket.TransactionsCode,
                //    createdDateTime = ticket.CreatedDateTime,
                //    branchName = ticket.BranchName,
                //    phoneNumber = ticket.PhoneNumber,
                //    problem = ticket.Problem,
                //    employee = ticket.Employee,
                //    itemName = ticket.ItemName,
                //    itemStatus = ticket.ItemStatus
                //};
               // await _hubContext.Clients.All.SendAsync("ReceiveNewTicket", newTicketData);

                // ... باقي أجزاء الكود (الواتساب والإيميل) ...

                TempData["SuccessMessage"] = "success";
//                var message = $@"
//📌 CK Ticket SYSTEM

//🎫 Ticket No: {ticket.TransactionsCode}

//📱 Phone: {ticket.PhoneNumber}

//🏢 From: {ticket.BranchName}

//🔧 About: {ticket.ItemName}

//📝 Problem:
//{ticket.Problem}

//👨‍💻 Assigned Employee:
//{ticket.Employee}

//📅 Date: {ticket.CreatedDateTime:dd/MM/yyyy HH:mm}

//Thank you.
//";
                //var result = await _ultraMsg.SendWhatsApp(
                //       "120363071769356604@g.us",   // بدون +
                //       message
                //   );
                // 2. تأخير زمني عشوائي قبل إرسال رسالة الفرع (بين 10 لـ 25 ثانية)
                var randomDelay = new Random().Next(3000, 7000);
                await Task.Delay(randomDelay);

                // 3. رسالة الفرع المعدلة (مختصرة وآمنة من الفلترة)
//                var messageTouser = $@"
//✅ تم استلام طلبكم برقم #{ticket.TransactionsCode}
//🏢 العميل: {ticket.BranchName}
//👨‍💻 الفني المختص: {ticket.Employee}

//🔄 جاري المتابعة والعمل على المشكلة.

//📲 لمتابعة التفاصيل أو التحديثات افتح الرابط:
//https://192.168.1.156:1011/Login/Login
//";


//                SendSupportTicketEmail(ticket);
                //if (!string.IsNullOrEmpty(ticket.PhoneNumber))
                //{
                //    var resultTouser = await _ultraMsg.SendWhatsApp(
                //    ticket.PhoneNumber,   // بدون +
                //    messageTouser
                //);

                //}
                TempData["SuccessMessage"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(CreateItemTransactionsCode));
            }
            return RedirectToAction(nameof(CreateItemTransactionsCode));
        }
        private static void SendSupportTicketEmail(ItemTransactionsDTO ticket)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress("CK Ticket System", "circlek.egy9@gmail.com"));

            // IT Team
            message.To.Add(new MailboxAddress("Ahmed Hosny", "circlek.egy9@gmail.com"));
           message.To.Add(new MailboxAddress("Saleh Sharaf", "s.sharaf@circlekegypt.com"));

            message.Subject = $"🎫 [OPEN] Ticket #{ticket.TransactionsCode} | {ticket.BranchName}";

            var bodyBuilder = new BodyBuilder();

            bodyBuilder.HtmlBody = $@"
<!DOCTYPE html>
<html>

<head>
<meta charset='UTF-8'>
</head>

<body style='margin:0;padding:0;background:#f4f6f9;font-family:Segoe UI,Arial,sans-serif;'>

<table width='100%' cellpadding='0' cellspacing='0' style='background:#f4f6f9;padding:35px;'>

<tr>
<td align='center'>

<table width='720' cellpadding='0' cellspacing='0'
style='background:#ffffff;border-radius:12px;
overflow:hidden;
box-shadow:0 8px 25px rgba(0,0,0,.08);'>

<!-- HEADER -->

<tr>

<td style='background:#dc3545;
padding:28px;
color:white;'>

<div style='font-size:26px;font-weight:bold;'>
🎫 CK Ticket System
</div>

<div style='margin-top:8px;font-size:15px;opacity:.9'>
New Technical Support Request
</div>

</td>

</tr>

<!-- BODY -->

<tr>

<td style='padding:35px;'>

<p style='font-size:15px;color:#444;margin-top:0;'>

A new technical support ticket has been submitted by a branch.

</p>

<table width='100%'
cellpadding='10'
cellspacing='0'
style='border-collapse:collapse;
font-size:14px;
margin-top:25px;'>

<tr style='background:#f8f9fa;'>
<td width='230'><strong>Ticket Number</strong></td>
<td>#{ticket.TransactionsCode}</td>
</tr>

<tr>
<td><strong>Branch</strong></td>
<td>{ticket.BranchName}</td>
</tr>

<tr style='background:#f8f9fa;'>
<td><strong>Submitted By</strong></td>
<td>{ticket.Createdby}</td>
</tr>

<tr>
<td><strong>Date</strong></td>
<td>{ticket.CreatedDateTime:dd/MM/yyyy HH:mm}</td>
</tr>

<tr style='background:#f8f9fa;'>
<td><strong>Item Code</strong></td>
<td>{ticket.ItemName}</td>
</tr>

<tr>
<td><strong>Phone Number</strong></td>
<td>{ticket.PhoneNumber}</td>
</tr>

</table>

<div style='margin-top:35px;'>

<div style='font-size:18px;
font-weight:bold;
color:#dc3545;
margin-bottom:12px;'>

📝 Problem Description

</div>

<div style='background:#fff8f8;
border-left:5px solid #dc3545;
padding:20px;
line-height:1.8;
font-size:14px;
color:#444;'>

{ticket.Problem}

</div>

</div>

<div style='margin-top:35px;
background:#eef7ff;
border:1px solid #cfe2ff;
padding:18px;
border-radius:8px;
font-size:14px;'>

<b>Next Action</b>

<ul style='margin-top:10px;'>

<li>Review the reported issue.</li>

<li>Assign the ticket to an IT engineer.</li>

<li>Contact the branch if additional information is required.</li>

<li>Update the ticket status in CK Ticket System.</li>

</ul>

</div>

</td>

</tr>

<!-- FOOTER -->

<tr>

<td style='background:#f3f3f3;
padding:20px;
text-align:center;
font-size:12px;
color:#777;'>

This email was automatically generated by

<b>CK Ticket System</b>

<br><br>

Please do not reply to this email.

</td>

</tr>

</table>

</td>

</tr>

</table>

</body>

</html>";

            var fullPath = Path.Combine(
      Directory.GetCurrentDirectory(),
      "wwwroot",
      ticket.FilePath.TrimStart('\\', '/'));

            if (System.IO.File.Exists(fullPath))
            {
                bodyBuilder.Attachments.Add(fullPath);
            }

            message.Body = bodyBuilder.ToMessageBody();

            try
            {
                using var client = new SmtpClient();

                client.ServerCertificateValidationCallback = (s, c, h, e) => true;
                client.Timeout = 15000;

                client.Connect(
                    "smtp.gmail.com",
                    465,
                    SecureSocketOptions.SslOnConnect);

                client.Authenticate(
                    "circlek.egy9@gmail.com",
                    "wezamlbqsoexkeiy");

                client.Send(message);

                client.Disconnect(true);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email Error: {ex.Message}");
            }
        }
        // Read (Get by ID)
        [HttpGet]
        public async Task<IActionResult> EditItemTransactions(int id)
        {
            ViewBag.VBItem = await _ItemTransactionsRepo.GetItem();
            var ItemTransactions = await _ItemTransactionsRepo.GetItemTransactionsCodeByIdAsync(id);
            ViewBag.HasPendingItems = false;
            TempData["SuccessMessage"] = "success";
            return View(ItemTransactions);
        }
        // Read (Get all)
        [HttpGet]
        public IActionResult GetAllItemTransactionsCodes( string Employeee,string StartDate, string EndDate, string Branch, string Status)
        {
            string user = null;
            if (Isuser == "True")
                user = username;
            var ItemTransactionss = _ItemTransactionsRepo.GetAllItemTransactionsCodes(user, Employeee, StartDate, EndDate, Branch, Status);
            var data = TempData["SuccessMessage"];
            var check = TempData["Check"];
            if (check != null)
            {
                TempData["Check"] = "T";
            }
            if (data != null)
            {
                TempData["SuccessMessage"] = "success";
            }
            return View(ItemTransactionss);
        }
        // Update
        [HttpPost]
        public async Task<IActionResult> UpdateItemTransactionsCode(int id, CkMaintTicketsTran ItemTransactions, string SerialNum)
        {
            ViewBag.HasPendingItems = false;
            try
            {
                await _ItemTransactionsRepo.UpdateItemTransactionsCodeAsync(ItemTransactions, username, SerialNum,Isuser,0);
                return RedirectToAction("Index", "ItemTransactions");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        // Update
        [HttpPost]
        public async Task<IActionResult> UpdateItemTransactionsCodeMaint(int id, CkMaintTicketsTran ItemTransactions, string SerialNum)
        {
            ViewBag.HasPendingItems = false;
            try
            {
                await _ItemTransactionsRepo.UpdateItemTransactionsCodeAsync(ItemTransactions, username, SerialNum, Isuser, 0);
                return RedirectToAction("IndexMaint", "ItemTransactions");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatusMaint(
int id,
int status,
int deviceStatus
    , int category,string comment, IFormFile? File)
        {
            string username = ViewBag.UserName;

            if (string.IsNullOrWhiteSpace(username))
            {
                return RedirectToAction("Login", "Login");
            }
            try
            {
                CkMaintTicketsTran model = new CkMaintTicketsTran();

                model.Serial = id;          // أو TransactionsCode حسب اسم المفتاح عندك
                model.ItemStatus = status;
                model.DeviceStatus = deviceStatus;
                model.Comment = comment;

                await _ItemTransactionsRepo.UpdateStatus(
                    model,
                    username,
                    "",
                    Isuser
                   , category,comment, File,0);
                var ticket = _ItemTransactionsRepo.GetTicketForEmail(id.ToString());
                string fcmToken = GetFcmTokenForUser(ticket.Createdby); // دالة محتاج تضيفها

               

                // 1. رسالة الجروب التفصيلية (للجروب فقط)
                string groupMessage = status switch
                {
                    11 => $@"🛠️ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

🔄👨‍💻 تم إسناد طلب الدعم الفني وبدء العمل عليه بواسطة: {ticket.UpdatedBy}
💬 Comment: {ticket.Comment}
📅 {DateTime.Now:dd/MM/yyyy HH:mm}
Thank you.",

                    12 => $@"✅ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

✅👨‍💻 تم الانتهاء من معالجة طلب الدعم الفني وحله بنجاح بواسطة: {ticket.UpdatedBy}
💬 Comment: {ticket.Comment}
Thank you.",

                    13 => $@"📞 CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

⚠️👨‍💻 قام {ticket.UpdatedBy} بالتواصل مع الفرع، ولكن لم يتم الرد.
💬 Comment: {ticket.Comment}
Thank you.",

                    3 => $@"❌ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}
👨‍💻 Assigned Employee: {ticket.UpdatedBy}

تم إلغاء طلب الدعم الفني.
إذا كان ما زالت المشكلة قائمة، يرجى إنشاء طلب جديد.
💬 Comment: {ticket.Comment}
Thank you.",

                    _ => ""
                };

                // 2. إرسال للجروب أولاً
                //if (!string.IsNullOrEmpty(groupMessage))
                //{
                //    var result = await _ultraMsg.SendWhatsApp(
                //        "120363071769356604@g.us",
                //        groupMessage
                //    );
                //}

                // 3. رسالة الفرع المختصرة والآمنة (بدون تفاصيل المشكلة وبشكل مباشر)
                if (!string.IsNullOrEmpty(ticket.PhoneNumber))
                {
                    string userMessage = status switch
                    {
                        11 => $@"🛠️ تحديث الدعم الفني
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

🔄 تم إسناد الطلب وبدء العمل عليه بواسطة: {ticket.UpdatedBy}
💬 ملاحظات: {ticket.Comment}",

                        12 => $@"✅ تم إغلاق التيكيت
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

✅ تم معالجة الطلب بنجاح بواسطة: {ticket.UpdatedBy}
💬 ملاحظات: {ticket.Comment}",

                        13 => $@"📞 محاولة تواصل
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

⚠️ حاول الفني ({ticket.UpdatedBy}) التواصل معكم ولم يتم الرد.
💬 ملاحظات: {ticket.Comment}",

                        3 => $@"❌ إلغاء الطلب
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

تم إلغاء طلب الدعم الفني.
💬 ملاحظات: {ticket.Comment}",

                        _ => ""
                    };

                    //if (!string.IsNullOrEmpty(userMessage))
                    //{
                    //    // إضافة تأخير زمني عشوائي (من 10 إلى 20 ثانية) لحماية الرقم من التقييد
                    //    var delayMs = new Random().Next(3000, 7000);
                    //    await Task.Delay(delayMs);

                    //    var resultTouser = await _ultraMsg.SendWhatsApp(
                    //        ticket.PhoneNumber,
                    //        userMessage
                    //    );
                    //}
                }
                return Json(new
                {
                    success = true,
                    message = "تم تحديث الحالة بنجاح"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(
    int id,
    int status,
    int deviceStatus
            , int category,string comment, IFormFile? File,int requestType)
        {
            string username = ViewBag.UserName;

            if (string.IsNullOrWhiteSpace(username))
            {
                return RedirectToAction("Login", "Login");
            }
            try
            {
                CkMaintTicketsTran model = new CkMaintTicketsTran();

                model.Serial = id;          // أو TransactionsCode حسب اسم المفتاح عندك
                model.ItemStatus = status;
                model.DeviceStatus = deviceStatus;
                model.Comment = comment;

                await _ItemTransactionsRepo.UpdateStatus(
                    model,
                    username,
                    "",
                    Isuser
                   , category,comment, File,requestType);
                var ticket = _ItemTransactionsRepo.GetTicketForEmail(id.ToString());
                var updatedTicket = new
                {
                    transactionsCode = ticket.TransactionsCode,
                    itemStatus = ticket.ItStatus,
                    comment = ticket.Comment,
                    updatedBy = ticket.UpdatedBy,
                    deviceStatus = ticket.DeviceStatus,
                    categoryId = ticket.CategoryId,
                    requestTypeId = ticket.ItemCode,
                    updatedDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                };

                // 1. رسالة الجروب التفصيلية (للجروب فقط)
                string groupMessage = status switch
                {
                    11 => $@"🛠️ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

🔄👨‍💻 تم إسناد طلب الدعم الفني وبدء العمل عليه بواسطة: {ticket.UpdatedBy}
💬 Comment: {ticket.Comment}
📅 {DateTime.Now:dd/MM/yyyy HH:mm}
Thank you.",

                    12 => $@"✅ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

✅👨‍💻 تم الانتهاء من معالجة طلب الدعم الفني وحله بنجاح بواسطة: {ticket.UpdatedBy}
💬 Comment: {ticket.Comment}
Thank you.",

                    13 => $@"📞 CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}

⚠️👨‍💻 قام {ticket.UpdatedBy} بالتواصل مع الفرع، ولكن لم يتم الرد.
💬 Comment: {ticket.Comment}
Thank you.",

                    3 => $@"❌ CK Ticket SYSTEM
🎫 Ticket No: {ticket.TransactionsCode}
🏢 From: {ticket.BranchName}
📝 Problem: {ticket.Problem}
👨‍💻 Assigned Employee: {ticket.UpdatedBy}

تم إلغاء طلب الدعم الفني.
إذا كان ما زالت المشكلة قائمة، يرجى إنشاء طلب جديد.
💬 Comment: {ticket.Comment}
Thank you.",

                    _ => ""
                };

                // 2. إرسال للجروب أولاً
                //if (!string.IsNullOrEmpty(groupMessage))
                //{
                //    var result = await _ultraMsg.SendWhatsApp(
                //        "120363071769356604@g.us",
                //        groupMessage
                //    );
                //}

                // 3. رسالة الفرع المختصرة والآمنة (بدون تفاصيل المشكلة وبشكل مباشر)
                if (!string.IsNullOrEmpty(ticket.PhoneNumber))
                {
                    string userMessage = status switch
                    {
                        11 => $@"🛠️ تحديث الدعم الفني
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

🔄 تم إسناد الطلب وبدء العمل عليه بواسطة: {ticket.UpdatedBy}
💬 ملاحظات: {ticket.Comment}",

                        12 => $@"✅ تم إغلاق التيكيت
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

✅ تم معالجة الطلب بنجاح بواسطة: {ticket.UpdatedBy}
💬 ملاحظات: {ticket.Comment}",

                        13 => $@"📞 محاولة تواصل
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

⚠️ حاول الفني ({ticket.UpdatedBy}) التواصل معكم ولم يتم الرد.
💬 ملاحظات: {ticket.Comment}",

                        3 => $@"❌ إلغاء الطلب
🎫 تيكيت رقم: #{ticket.TransactionsCode}
🏢 فرع: {ticket.BranchName}

تم إلغاء طلب الدعم الفني.
💬 ملاحظات: {ticket.Comment}",

                        _ => ""
                    };

                    //if (!string.IsNullOrEmpty(userMessage))
                    //{
                    //    // إضافة تأخير زمني عشوائي (من 10 إلى 20 ثانية) لحماية الرقم من التقييد
                    //    var delayMs = new Random().Next(3000, 7000);
                    //    await Task.Delay(delayMs);

                    //    var resultTouser = await _ultraMsg.SendWhatsApp(
                    //        ticket.PhoneNumber,
                    //        userMessage
                    //    );
                    //}
            }

                await _hubContext.Clients.All.SendAsync(
                    "ReceiveTicketStatusUpdated",
                    updatedTicket);
                return Json(new
                {
                    success = true,
                    saved = true,
                    whatsapp = true,
                    email = true
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        public async Task<IActionResult> DeleteItemTransactionsCode(int id)
        {
            try
            {
                await _ItemTransactionsRepo.DeleteItemTransactionsCodeAsync(id);
                return RedirectToAction("Index", "ItemTransactions");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        public async Task<IActionResult> DeleteItemTransactionsCodeMaint(int id)
        {
            try
            {
                await _ItemTransactionsRepo.DeleteItemTransactionsCodeAsync(id);
                return RedirectToAction("IndexMaint", "ItemTransactions");
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }
        private string GetFcmTokenForUser(string username)
        {
            string token = null;
            ConnectionDB db = new ConnectionDB();
            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT FcmToken FROM RptUsers WHERE Username = @Username OR Username2 = @Username",
                    con);
                cmd.Parameters.AddWithValue("@Username", username);
                var result = cmd.ExecuteScalar();
                token = result?.ToString();
            }
            return token;
        }
        private List<string> GetFcmTokensForRoles(params string[] roles)
        {
            var tokens = new List<string>();
            ConnectionDB db = new ConnectionDB();
            using (SqlConnection con = new SqlConnection(db.TopSoftConnection))
            {
                con.Open();

                // بنبني IN (@Role0, @Role1, ...) ديناميكيًا حسب عدد الـ Roles
                var paramNames = roles.Select((r, i) => $"@Role{i}").ToArray();
                var query = $"SELECT FcmToken FROM RptUsers WHERE Role IN ({string.Join(",", paramNames)}) AND FcmToken IS NOT NULL AND FcmToken <> ''";

                var cmd = new SqlCommand(query, con);
                for (int i = 0; i < roles.Length; i++)
                    cmd.Parameters.AddWithValue(paramNames[i], roles[i]);

                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    tokens.Add(reader["FcmToken"].ToString());
                }
            }
            return tokens;
        }
    }
}
