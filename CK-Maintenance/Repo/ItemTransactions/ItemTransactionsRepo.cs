using CK_Maintenance.DTO;
using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.Base;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text.RegularExpressions;

namespace CK_Maintenance.Repo.ItemTransactions
{
    public class ItemTransactionsRepo : BaseRepo, IItemTransactionsRepo
    {
        public ItemTransactionsRepo(
 TopSoftContext topSoftContext,
 IHttpContextAccessor httpContextAccessor
) : base( topSoftContext, httpContextAccessor)
        {
        }
        public async Task<List<string>> GetUserList()
        {
            var data = await _TopSoftContext.Users
                .Where(a => a.Role == "IT" && a.User1 != "UnKnown")
                .Select(x => x.User1)
                .Distinct()
                .ToListAsync();
            return data;
        }
        public async Task<List<string>> GetBranchList()
        {
            var data = await _TopSoftContext.CkMaintTicketsTrans
               .Where(x => !string.IsNullOrWhiteSpace(x.BranchName) && x.BranchName.ToUpper() != "NULL")
                .Select(g => g.BranchName)
                .Distinct()
                .ToListAsync();
            return data;
        }
        public async Task<int> GetMaxCode()
        {
            int maxSalesCode = await _TopSoftContext.CkMaintTicketsTrans
            .Where(h => h.Code.HasValue) // Select only valid SalesCode values
            .OrderByDescending(h => h.Code.Value) // Order descending to find max value
            .Select(h => h.Code.Value) // Select the actual value
            .FirstOrDefaultAsync(); // Fetch the first value
            return maxSalesCode + 1;
        }
        public async Task<bool> CheckTransactions(int Item)
        {
            var data = await _TopSoftContext.CkMaintTicketsTrans.Where(x => x.ItemSerial == Item).ToListAsync();
            if (data.Count > 0)
            {
                return true;
            }
            return false;
        }
        public async Task AddItemTransactionsCodeAsync(CkMaintTicketsTran item, string username, string serialNum)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            //if (item.ItemSerial <= 0)
            //    throw new Exception("Invalid Item Serial.");

            await using var transaction = await _TopSoftContext.Database.BeginTransactionAsync();

            try
            {
                item.Code = 1;
                item.BranchName = username;
                item.Createdby = username;
                item.Arrived = false;
                item.CreatedDateTime = DateTime.Now;

                //// Default Values
                item.CategoryId=0;
                item.ItemStatus ??= 0;
                item.PhoneNumber = Regex.Replace(item.PhoneNumber ?? "", @"[^\d]", "");
                #region Upload File

                if (item.File != null && item.File.Length > 0)
                {
                    string uploadsFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "uploads");

                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string safeUserName = string.IsNullOrWhiteSpace(username)
                        ? "User"
                        : username.Replace(" ", "_");

                    string extension = Path.GetExtension(item.File.FileName);

                    string fileName =
                        $"{safeUserName}_{DateTime.Now:yyyyMMdd_HHmmssfff}_{Guid.NewGuid():N}{extension}";

                    string fullPath = Path.Combine(uploadsFolder, fileName);

                    await using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await item.File.CopyToAsync(stream);
                    }

                    item.FilePath = "/uploads/" + fileName;
                }

                #endregion

                if (item.CategoryId.HasValue && item.CategoryId.Value == 6)
                {
                    var existingItem = await _TopSoftContext.CkMaintItems
                        .FirstOrDefaultAsync(x => x.Serial == item.ItemSerial);

                    if (existingItem == null)
                        throw new Exception("لم يتم ادخال نوع المشكله");

                    existingItem.SerialNumber = serialNum;
                }

                // Add Ticket
                _TopSoftContext.CkMaintTicketsTrans.Add(item);

                // Save All Changes
                await _TopSoftContext.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<CkMaintTicketsTran?> GetItemTransactionsCodeByIdAsync(int id)
        {
            return await _TopSoftContext.CkMaintTicketsTrans.FindAsync(id);
        }
        public ItemTransactionsDTO GetTicketForEmail(string transactionCode)
        {
            ItemTransactionsDTO conn = new ItemTransactionsDTO();

            using (SqlConnection connection = new SqlConnection(conn.TopSoftConnection))
            {
                string query = $@"
        SELECT *
        FROM ({conn.RptDeviceTransaction}) Rpt
        WHERE TransactionsCode = @TransactionsCode";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@TransactionsCode", transactionCode);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new ItemTransactionsDTO
                            {
                                TransactionsCode = reader["TransactionsCode"]?.ToString(),
                                TransactionsCode2 = reader["TransactionsCode2"]?.ToString(),
                                ItemCode = reader["ItemCode"]?.ToString(),
                                ItemCode2 = reader["ItemCode2"]?.ToString(),
                                ItemName = reader["ItemName"]?.ToString(),
                                SerialNumber = reader["SerialNumber"]?.ToString(),

                                BranchName = reader["BranchName"]?.ToString(),
                                Employee = reader["Employee"]?.ToString(),

                                Createdby = reader["Createdby"]?.ToString(),
                                CreatedDateTime = reader["CreatedDateTime"]?.ToString(),

                                UpdatedBy = reader["UpdatedBy"]?.ToString(),
                                UpdatedDateTime = reader["UpdatedDateTime"]?.ToString(),

                                ItStatus = reader["ItStatus"]?.ToString(),
                                ItemStatus = reader["ItemStatus"]?.ToString(),

                                CategoryId = reader["CategoryIdTrans"]?.ToString(),   // this is Category Name in your report
                                DeviceStatus = reader["DeviceStatus"]?.ToString(),
                                PhoneNumber = reader["PhoneNumber"]?.ToString(),

                                Problem = reader["Problem"]?.ToString(),
                                FilePath = reader["FilePath"]?.ToString(),

                                Arrived = reader["Arrived"] != DBNull.Value &&
                                           Convert.ToBoolean(reader["Arrived"])
                            };
                        }
                    }
                }
            }

            return null;
        }
        public List<ItemTransactionsDTO> GetAllItemTransactionsCodes(string user, string Employeee, string StartDate, string EndDate, string Branch, string Status)
        {
            ItemTransactionsDTO Conn = new ItemTransactionsDTO();
            using (SqlConnection connection = new SqlConnection(Conn.TopSoftConnection))
            {
                string Query = $"SELECT * from ({Conn.RptDeviceTransaction})Rpt where BranchName is not null ";
                if (user != null)
                {
                    Query += $" and BranchName='{user}'";
                }
                if (!string.IsNullOrEmpty(StartDate))
                {
                    Query += $" and Cast(CreatedDateTime as date) >=@fromDate";
                }
                else
                    Query += $" and Cast(CreatedDateTime as date) >=cast(Getdate() -5 as date)";
                
                if (!string.IsNullOrEmpty(EndDate))
                {
                    Query += $" and Cast(CreatedDateTime as date) <=@toDate";
                }
                if (!string.IsNullOrEmpty(Branch) && Branch != "0")
                {
                    Query += $" and BranchName=@Branch";
                }
                if (!string.IsNullOrEmpty(Employeee) && Employeee != "0")
                {
                    Query += $" and Employee=@Employee";
                }
                if (!string.IsNullOrEmpty(Status) && Status != "1000")
                {
                    var statuses = Status.Split(',');

                    Query += $" AND ItStatus IN ({string.Join(",", statuses.Select((s, i) => $"@Status{i}"))})";
                }

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    connection.Open(); // Open the connection
                    DateTime startDateTime = Convert.ToDateTime(StartDate, new CultureInfo("en-GB"));
                    DateTime endDateTime = Convert.ToDateTime(EndDate, new CultureInfo("en-GB"));

                    if (!string.IsNullOrEmpty(StartDate))
                    {
                        command.Parameters.AddWithValue("@fromDate", startDateTime.Date.ToString("yyyy-MM-dd"));
                    }
                    if (!string.IsNullOrEmpty(EndDate))
                    {
                        command.Parameters.AddWithValue("@toDate", endDateTime.Date.ToString("yyyy-MM-dd"));
                    }
                    if (!string.IsNullOrEmpty(Branch) && Branch != "0")
                    {
                        command.Parameters.AddWithValue("@Branch", Branch);
                    }
                    if (!string.IsNullOrEmpty(Employeee) && Employeee != "0")
                    {
                        command.Parameters.AddWithValue("@Employee", Employeee);
                    }
                    if (!string.IsNullOrEmpty(Status) && Status != "10")
                    {
                        var statuses = Status.Split(',');

                        Query += $" AND ItStatus IN ({string.Join(",", statuses.Select((s, i) => $"@Status{i}"))})";

                        for (int i = 0; i < statuses.Length; i++)
                        {
                            command.Parameters.AddWithValue($"@Status{i}", statuses[i]);
                        }
                    }

                    var vi = new List<ItemTransactionsDTO>();
                    var test = command.ExecuteReader();
                    while (test.Read())
                    {
                        ItemTransactionsDTO si = new ItemTransactionsDTO();
                        si.IP = test["IP"] == DBNull.Value ? "" : test["IP"].ToString();
                        si.TransactionsCode = test["TransactionsCode"] == DBNull.Value ? "" : test["TransactionsCode"].ToString();
                        si.TransactionsCode2 = test["TransactionsCode2"] == DBNull.Value ? "" : test["TransactionsCode2"].ToString();
                        si.TransDate = test["TransDate"] == DBNull.Value ? "" : Convert.ToDateTime(test["TransDate"]).ToString("yyyy-MM-dd");
                        si.ItemCode = test["ItemCode"] == DBNull.Value ? "" : test["ItemCode"].ToString();
                        si.ItemCode2 = test["ItemCode2"] == DBNull.Value ? "" : test["ItemCode2"].ToString();
                        si.ItemName = test["ItemName"] == DBNull.Value ? string.Empty : test["ItemName"].ToString();
                        si.SerialNumber = test["SerialNumber"] == DBNull.Value ? "" : test["SerialNumber"].ToString();
                        si.Createdby = test["Createdby"] == DBNull.Value ? "" : test["Createdby"].ToString();
                        si.Comment = test["Comment"] == DBNull.Value ? "" : test["Comment"].ToString();
                        si.Arrived = test["Arrived"] != DBNull.Value
                                     && Convert.ToBoolean(test["Arrived"]);
                        si.AllowMaint = test["AllowMaint"] != DBNull.Value
                                     && Convert.ToBoolean(test["AllowMaint"]);
                        si.UpdatedBy = test["UpdatedBy"] == DBNull.Value ? "" : test["UpdatedBy"].ToString();
                        si.UpdatedDateTime = test["UpdatedDateTime"] == DBNull.Value ? "" : test["UpdatedDateTime"].ToString();
                        si.CreatedDateTime = test["CreatedDateTime"] == DBNull.Value ? "" : test["CreatedDateTime"].ToString();
                        si.ItStatus = test["ItStatus"] == DBNull.Value ? "" : test["ItStatus"].ToString();
                        si.ItemStatus = test["ItemStatus"] == DBNull.Value ? "" : test["ItemStatus"].ToString();
                        si.ItemStatus = test["ItemStatus"] == DBNull.Value ? "" : test["ItemStatus"].ToString();
                        si.BranchName = test["BranchName"] == DBNull.Value ? "" : test["BranchName"].ToString();
                        si.Employee = test["Employee"] == DBNull.Value ? "" : test["Employee"].ToString();
                        si.CategoryId = test["CategoryIdTrans"] == DBNull.Value ? "" : test["CategoryIdTrans"].ToString();
                        si.DeviceStatus = test["DeviceStatus"] == DBNull.Value ? "" : test["DeviceStatus"].ToString();
                        si.PhoneNumber = test["PhoneNumber"] == DBNull.Value ? "" : test["PhoneNumber"].ToString();
                        si.Problem = test["Problem"] == DBNull.Value ? "" : test["Problem"].ToString();
                        si.FilePath = test["FilePath"] == DBNull.Value ? "" : test["FilePath"].ToString();
                        vi.Add(si);
                    }
                    return vi;
                }
            }
        }
        public List<ItemTransactionsDTO> Maint_ExchangeItems(string user, string Employeee, string StartDate, string EndDate, string Branch, string StoreId)
        {
            ItemTransactionsDTO Conn = new ItemTransactionsDTO();
            using (SqlConnection connection = new SqlConnection(Conn.TopSoftConnection))
            {
                string Query = $"SELECT * from ({Conn.RptMaint_ExchangeItems})Rpt where BranchName is not null ";
                if (user != null)
                {
                    Query += $" and BranchName='{user}'";
                }
                if (!string.IsNullOrEmpty(StartDate))
                {
                    Query += $" and Cast(CreatedDateTime as date) >=@fromDate";
                }
                if (!string.IsNullOrEmpty(EndDate))
                {
                    Query += $" and Cast(CreatedDateTime as date) <=@toDate";
                }
                if (!string.IsNullOrEmpty(Branch) && Branch != "0")
                {
                    Query += $" and BranchName=@Branch";
                }
                if (!string.IsNullOrEmpty(Employeee) && Employeee != "0")
                {
                    Query += $" and Employee=@Employee";
                }
                if (!string.IsNullOrEmpty(StoreId) && StoreId != "10")
                {
                    var statuses = StoreId.Split(',');

                    Query += $" AND StoreId IN ({string.Join(",", statuses.Select((s, i) => $"@StoreId{i}"))})";
                }

                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    connection.Open(); // Open the connection
                    DateTime startDateTime = Convert.ToDateTime(StartDate, new CultureInfo("en-GB"));
                    DateTime endDateTime = Convert.ToDateTime(EndDate, new CultureInfo("en-GB"));

                    if (!string.IsNullOrEmpty(StartDate))
                    {
                        command.Parameters.AddWithValue("@fromDate", startDateTime.Date.ToString("yyyy-MM-dd"));
                    }
                    if (!string.IsNullOrEmpty(EndDate))
                    {
                        command.Parameters.AddWithValue("@toDate", endDateTime.Date.ToString("yyyy-MM-dd"));
                    }
                    if (!string.IsNullOrEmpty(Branch) && Branch != "0")
                    {
                        command.Parameters.AddWithValue("@Branch", Branch);
                    }
                    if (!string.IsNullOrEmpty(Employeee) && Employeee != "0")
                    {
                        command.Parameters.AddWithValue("@Employee", Employeee);
                    }
                    if (!string.IsNullOrEmpty(StoreId) && StoreId != "10")
                    {
                        var statuses = StoreId.Split(',');

                        Query += $" AND StoreId IN ({string.Join(",", statuses.Select((s, i) => $"@StoreId{i}"))})";

                        for (int i = 0; i < statuses.Length; i++)
                        {
                            command.Parameters.AddWithValue($"@StoreId{i}", statuses[i]);
                        }
                    }

                    var vi = new List<ItemTransactionsDTO>();
                    var test = command.ExecuteReader();
                    while (test.Read())
                    {
                        ItemTransactionsDTO si = new ItemTransactionsDTO();
                        si.TransactionsCode = test["TransactionsCode"] == DBNull.Value ? "" : test["TransactionsCode"].ToString();
                        si.TransactionsCode2 = test["TransactionsCode2"] == DBNull.Value ? "" : test["TransactionsCode2"].ToString();
                        si.TransDate = test["TransDate"] == DBNull.Value ? "" : Convert.ToDateTime(test["TransDate"]).ToString("yyyy-MM-dd");
                        si.ItemCode = test["ItemCode"] == DBNull.Value ? "" : test["ItemCode"].ToString();
                        si.ItemCode2 = test["ItemCode2"] == DBNull.Value ? "" : test["ItemCode2"].ToString();
                        si.ItemName = test["ItemName"] == DBNull.Value ? string.Empty : test["ItemName"].ToString();
                        si.SerialNumber = test["SerialNumber"] == DBNull.Value ? "" : test["SerialNumber"].ToString();
                        si.Createdby = test["Createdby"] == DBNull.Value ? "" : test["Createdby"].ToString();
                        si.StoreName = test["StoreName"] == DBNull.Value ? "" : test["StoreName"].ToString();
                        si.UpdatedDateTime = test["UpdatedDateTime"] == DBNull.Value ? "" : test["UpdatedDateTime"].ToString();
                        si.CreatedDateTime = test["CreatedDateTime"] == DBNull.Value ? "" : test["CreatedDateTime"].ToString();
                        si.BranchName = test["BranchName"] == DBNull.Value ? "" : test["BranchName"].ToString();
                        si.Employee = test["Employee"] == DBNull.Value ? "" : test["Employee"].ToString();
                        vi.Add(si);
                    }
                    return vi;
                }
            }
        }
        public async Task UpdateArrivedStatus(int serial)
        {
            try
            {
                var item = await _TopSoftContext.CkMaintTicketsTrans
          .FirstOrDefaultAsync(x => x.Serial == serial);

                if (item == null)
                    throw new Exception("Item not found");

                item.Arrived = true;
                item.UpdatedDateTime = DateTime.Now;
                await _TopSoftContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {

            }
           
        }
        public async Task UpdateMaintenance(int id, bool allow)
        {
            try
            {
                var item = await _TopSoftContext.CkMaintTicketsTrans
          .FirstOrDefaultAsync(x => x.Serial == id);

                if (item == null)
                    throw new Exception("Item not found");

                item.AllowMaint = allow;
                //item.UpdatedDateTime = DateTime.Now;
                await _TopSoftContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }

        }
        public async Task UpdateStatus(CkMaintTicketsTran updatedItem, string Username, string SerialNum, string Role, int category, string comment, IFormFile? File, int requestType)
        {
            var existingItem = await _TopSoftContext.CkMaintTicketsTrans
                .FirstOrDefaultAsync(x =>
                    x.Serial == updatedItem.Serial);
            if (existingItem == null) throw new Exception("Item not found");
            // =========================================================
            // 🛑 الشرط الجديد: منع التعديل إذا كانت الحالة 11 أو 12
            // =========================================================

            // لو التيكيت مقفولة (12) -> ممنوع أي تعديل عليها
            if (existingItem.ItemStatus == 12)
            {
                throw new InvalidOperationException("لا يمكن تعديل الطلب لأنه تم الانتهاء منه وحله بالفعل.");
            }

            // لو التيكيت جاري العمل عليها (11) وشخص ثاني هو اللي بيحاول يعدل
            if (existingItem.ItemStatus == 11 && !string.IsNullOrEmpty(existingItem.Updatedby))
            {
                // إذا كان المستخدم الحالي ليس هو نفس الشخص الذي يعمل على التيكيت
                if (!existingItem.Updatedby.Equals(Username, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"عذراً، هذا الطلب قيد المعالجة حالياً بواسطة الموظف ({existingItem.Updatedby}).");
                }
            }
            // =========================
            // File Upload
            // =========================

            if (File != null && File.Length > 0)
            {
                string filePath = null;
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string userName = (Username ?? "User").ToString().Replace(" ", "_");
                string datePart = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss");
                string extension = Path.GetExtension(File.FileName);

                string fileName = $"{userName}_{datePart}{extension}";
                string fullPath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    File.CopyTo(stream);
                }

                filePath = "/uploads/" + fileName;
                existingItem.FilePath = filePath;
            }
            if (Role == "False")
            {
                existingItem.UpdatedDateTime = DateTime.Now;
                //if (updatedItem.ItemStatus == 0 || updatedItem.ItemStatus == 1 || updatedItem.ItemStatus == 2 || updatedItem.ItemStatus == 3 || updatedItem.ItemStatus == 3)
                //    existingItem.Updatedby = "";
                //else
                    existingItem.Updatedby = Username;
            }
            existingItem.ItemStatus = updatedItem.ItemStatus;
            if (category > 0)
                existingItem.CategoryId = category;
            if (requestType > 0)
                    existingItem.ItemSerial = requestType;

            existingItem.Comment = comment;
            if (category == 6)
            {
                var ItemData = await _TopSoftContext.CkMaintItems.FindAsync(existingItem.ItemSerial);
                if (ItemData != null && SerialNum != null )
                    ItemData.SerialNumber = SerialNum;
            }

            await _TopSoftContext.SaveChangesAsync();
        }

        public async Task UpdateItemTransactionsCodeAsync(CkMaintTicketsTran updatedItem, string Username, string SerialNum, string Role,int category)
        {
            var existingItem = await _TopSoftContext.CkMaintTicketsTrans
                .FirstOrDefaultAsync(x =>
                    x.Serial == updatedItem.Serial &&
                    x.CategoryId == category);
            if (existingItem == null) throw new Exception("Item not found");
            if (Role == "False")
            {
                existingItem.UpdatedDateTime = DateTime.Now;
                if (updatedItem.ItemStatus == 0 || updatedItem.ItemStatus == 1 || updatedItem.ItemStatus == 2 || updatedItem.ItemStatus == 3)
                    existingItem.Updatedby = "";
                else
                    existingItem.Updatedby = Username;
            }
            existingItem.TransDate = updatedItem.TransDate;
            existingItem.ItemSerial = updatedItem.ItemSerial;
            existingItem.ItemStatus = updatedItem.ItemStatus;
            existingItem.Problem = updatedItem.Problem;
            existingItem.SendBeforeReceive = updatedItem.SendBeforeReceive;
            existingItem.DeviceStatus = updatedItem.DeviceStatus;
            var ItemData = await _TopSoftContext.CkMaintItems.FindAsync(updatedItem.ItemSerial);
            if (ItemData != null && SerialNum != null)
                ItemData.SerialNumber = SerialNum;
			var ExchangeItem = await _TopSoftContext.CkMaintItems.Where(x=>x.Code==updatedItem.Code).ToListAsync();
			//if (updatedItem.DeviceStatus >=1 && ExchangeItem.Count<=0)
   //         {
   //             MaintExchangeItem maintExchangeItem = new MaintExchangeItem();
			//	maintExchangeItem.BranchName = existingItem.BranchName;
   //             maintExchangeItem.Code= updatedItem.Code;
   //             maintExchangeItem.ItemSerial= updatedItem.ItemSerial;
   //             maintExchangeItem.Createdby = Username;
   //             maintExchangeItem.CreatedDateTime = existingItem.CreatedDateTime;
   //             maintExchangeItem.Qty = 1;
   //             maintExchangeItem.UpdatedDateTime = DateTime.Now;
			//	maintExchangeItem.TransDate = updatedItem.TransDate;
			//	maintExchangeItem.StoreId = (short)updatedItem.DeviceStatus;
			//	_TopSoftContext.MaintExchangeItems.Add(maintExchangeItem);
			//}
            await _TopSoftContext.SaveChangesAsync();
        }
        // Delete
        public async Task DeleteItemTransactionsCodeAsync(int id)
        {
            var item = await _TopSoftContext.CkMaintTicketsTrans.FindAsync(id);
            if (item == null)
                throw new Exception("Item not found");

            var exchangeItem = await _TopSoftContext.CkMaintTicketsTrans
                .FirstOrDefaultAsync(x => x.Code == item.Code);

            if (exchangeItem != null)
            {
                _TopSoftContext.CkMaintTicketsTrans.Remove(exchangeItem);
            }

            _TopSoftContext.CkMaintTicketsTrans.Remove(item);
            await _TopSoftContext.SaveChangesAsync();
        }
    }
}
