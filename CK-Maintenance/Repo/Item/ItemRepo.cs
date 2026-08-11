using CK_Maintenance.DTO;
using CK_Maintenance.Models;

using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.Base;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CK_Maintenance.Repo.Item
{
    public class ItemRepo : BaseRepo, IItemRepo
    {
        public ItemRepo(
 
 TopSoftContext topSoftContext,
 IHttpContextAccessor httpContextAccessor
) : base( topSoftContext, httpContextAccessor)
        {
        }
        public async Task<int> GetMaxCode()
        {
            int maxSalesCode = await _TopSoftContext.CkMaintItems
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
        public async Task AddItemCodeAsync(CkMaintItem Item)
        {
            _TopSoftContext.CkMaintItems.Add(Item);
            await _TopSoftContext.SaveChangesAsync();
        }
        public async Task<CkMaintItem?> GetItemCodeByIdAsync(int id)
        {
            return await _TopSoftContext.CkMaintItems.FindAsync(id);
        }
        public List<ItemDTO> GetAllItemCodes()
        {
            ItemDTO Conn = new ItemDTO();
            using (SqlConnection connection = new SqlConnection(Conn.TopSoftConnection))
            {
                string Query = "SELECT * from RptItem    ";
                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    connection.Open(); // Open the connection
                    var vi = new List<ItemDTO>();
                    var test = command.ExecuteReader();
                    while (test.Read())
                    {
                        ItemDTO si = new ItemDTO();
                            si.ItemCode = test["ItemCode"] == DBNull.Value ? "" : test["ItemCode"].ToString();
                            si.ItemCode2 = test["ItemCode2"] == DBNull.Value ? "" : test["ItemCode2"].ToString();
                            si.ItemName = test["ItemName"] == DBNull.Value ? string.Empty : test["ItemName"].ToString();
                            si.SerialNumber = test["SerialNumber"] == DBNull.Value ? "" : test["SerialNumber"].ToString();
                        vi.Add(si);
                    }
                    return vi;
                }
            }
        }
        public async Task UpdateItemCodeAsync(CkMaintItem updatedItem)
        {
            var existingItem = await _TopSoftContext.CkMaintItems.FindAsync(updatedItem.Serial);
            if (existingItem == null) throw new Exception("Item not found");

            existingItem.Name = updatedItem.Name;
            existingItem.SerialNumber = updatedItem.SerialNumber;
            await _TopSoftContext.SaveChangesAsync();
        }
        // Delete
        public async Task DeleteItemCodeAsync(int id)
        {
            var Item = await _TopSoftContext.CkMaintItems.FindAsync(id);
            if (Item == null) throw new Exception("Item not found");

            _TopSoftContext.CkMaintItems.Remove(Item);
            await _TopSoftContext.SaveChangesAsync();
        }
    }
}
