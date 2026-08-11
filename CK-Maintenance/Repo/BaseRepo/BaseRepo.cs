using CK_Maintenance.DTO;
using CK_Maintenance.Models;
using CK_Maintenance.Models.TopSoft;
using CK_Maintenance.ViewModel;

namespace CK_Maintenance.Repo.Base
{
    public class BaseRepo :IBaseRepo
    {
        public readonly SalesData _SalesData;
        public readonly TopSoftContext _TopSoftContext;
        public readonly IHttpContextAccessor _httpContextAccessor;
        public BaseRepo(
TopSoftContext topSoftContext, IHttpContextAccessor httpContextAccessor
            )
        {
            this._TopSoftContext = topSoftContext;
            _httpContextAccessor = httpContextAccessor;
        }
        public BaseRepo(
TopSoftContext topSoftContext, IHttpContextAccessor httpContextAccessor, SalesData salesData
    )
        {
            
            this._TopSoftContext = topSoftContext;
            _httpContextAccessor = httpContextAccessor;
            _SalesData = salesData;
        }
        public async Task<List<CkMaintItem>> GetItem()
        {
            List<CkMaintItem> Data = (from
                                     Item in _TopSoftContext.CkMaintItems
                                      select new CkMaintItem
                                      {
                                       Serial = Item.Serial,
                                       Name = Item.Name
                                   })
                                     .Distinct().OrderByDescending(s => s.Name).ToList();
            return Data;
        }
       
    }
}
