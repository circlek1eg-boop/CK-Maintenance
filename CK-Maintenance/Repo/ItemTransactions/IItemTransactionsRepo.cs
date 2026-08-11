using CK_Maintenance.DTO;
using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.Base;

namespace CK_Maintenance.Repo.ItemTransactions
{
    public interface IItemTransactionsRepo : IBaseRepo
    {
        ItemTransactionsDTO GetTicketForEmail(string transactionCode);
        Task<List<string>> GetBranchList();
        Task<List<string>> GetUserList();
        Task<bool> CheckTransactions(int Item);
        Task<int> GetMaxCode();
        Task AddItemTransactionsCodeAsync(CkMaintTicketsTran Item, string Username, string SerialNum);
        List<ItemTransactionsDTO> GetAllItemTransactionsCodes(string user, string Employeee, string StartDate, string EndDate, string Branch, string Status);
        List<ItemTransactionsDTO> Maint_ExchangeItems(string user, string Employeee, string StartDate, string EndDate, string Branch, string StoreId);
        Task<CkMaintTicketsTran?> GetItemTransactionsCodeByIdAsync(int id);
        Task DeleteItemTransactionsCodeAsync(int id);
        Task UpdateItemTransactionsCodeAsync(CkMaintTicketsTran updatedItem, string Username, string SerialNum, string Role, int category);
        Task UpdateStatus(CkMaintTicketsTran updatedItem, string Username, string SerialNum, string Role, int category,string comment, IFormFile? File, int requestType);
        Task UpdateArrivedStatus(int Serial);
        Task UpdateMaintenance(int id, bool allow);
    }
}
