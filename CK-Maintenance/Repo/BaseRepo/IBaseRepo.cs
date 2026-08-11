using CK_Maintenance.DTO;
using CK_Maintenance.Models.TopSoft;

namespace CK_Maintenance.Repo.Base
{
    public interface IBaseRepo
    {
               Task<List<CkMaintItem>> GetItem();
    }
}
