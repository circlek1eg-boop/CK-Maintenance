using CK_Maintenance.DTO;
using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.Repo.Base;

namespace CK_Maintenance.Repo.Item
{
    public interface IItemRepo :IBaseRepo
    {
        Task<bool> CheckTransactions(int Item);
        Task<int> GetMaxCode();
        Task AddItemCodeAsync(CkMaintItem Item);
        List<ItemDTO> GetAllItemCodes();
        Task<CkMaintItem?> GetItemCodeByIdAsync(int id);
        Task DeleteItemCodeAsync(int id);
        Task UpdateItemCodeAsync(CkMaintItem updatedItem);
    }
}
