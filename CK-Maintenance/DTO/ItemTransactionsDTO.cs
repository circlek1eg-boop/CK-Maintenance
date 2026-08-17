using CK_Maintenance.ViewModel;

namespace CK_Maintenance.DTO
{
    public class ItemTransactionsDTO : ConnectionDB
    {
        public bool Arrived { get; set; }
        public bool AllowMaint { get; set; }
        public string IP { get; set; } // HSales.Serial
        public string StoreName { get; set; } // HSales.Serial
        public string Employee { get; set; } // HSales.Serial
        public string TransactionsCode { get; set; } // HSales.Serial
        public string TransactionsCode2 { get; set; } // HSales.Serial
        public string TransDate { get; set; } // HSales.Serial
        public string ItemCode { get; set; } // HSales.Serial
        public string FilePath { get; set; } // HSales.Serial
        public string PhoneNumber { get; set; } // HSales.Serial
        public string Comment { get; set; } // HSales.Serial
        public string Problem { get; set; } // HSales.Serial
        public string DeviceStatus { get; set; } // HSales.Serial
        public string CategoryId { get; set; } // HSales.Serial
        public string ItemCode2 { get; set; } // HSales.Serial
        public string ItemName { get; set; } // HSales.Serial
        public string SerialNumber { get; set; } // HSales.Serial
        public string BranchName { get; set; } // HSales.Serial
        public string Createdby { get; set; } // HSales.Serial
        public string CreatedDateTime { get; set; } // HSales.Serial
        public string UpdatedDateTime { get; set; } // HSales.Serial
        public string UpdatedBy { get; set; } // HSales.Serial
        public string ItStatus { get; set; } // HSales.Serial
        public string ItemStatus { get; set; } // HSales.Serial
        public string RptMaint_ExchangeItems = @"
select 
Item.Serial ItemCode,Item.Code ItemCode2,Item.Name ItemName,Item.SerialNumber SerialNumber,
ItemTrans.Serial TransactionsCode,ItemTrans.Code TransactionsCode2,ItemTrans.Createdby,TransDate,ItemTrans.CreatedDateTime,ItemTrans.UpdatedDateTime,BranchName,
StoreId,Case when storeId=1 then 'مخزن جديد'
when storeId=2 then 'مخزن مستعمل'
else 'غير معروف' end as StoreName, store.AssignedEmployee Employee

from  Maint_ExchangeItems ItemTrans 
left join ItemCode Item on Item.Serial=ItemTrans.ItemSerial
left join Storeuser Store on Store.Username=ItemTrans.BranchName ";

    
    public string RptDeviceTransaction = @"
  select ItemTrans.ItemSerial, store.Server IP, AllowMaint,Comment,  Problem,DeviceStatus,
 Category.CategoryId CategoryIdTrans,FilePath,PhoneNumber,Probtype.RequestTypeId ItemCode,Probtype.Name ItemName,'' SerialNumber,
ItemTrans.Serial TransactionsCode,ItemTrans.Code TransactionsCode2,ItemTrans.Createdby,TransDate,ItemTrans.CreatedDateTime,ItemTrans.UpdatedDateTime,BranchName,
ItemStatus ItStatus, ItemStatus, Updatedby, store.AssignedEmployee Employee,Arrived

from  CK_Maint_TicketsTrans ItemTrans 

                     left join  CK_Maint_ProblemTypes Probtype on Probtype.RequestTypeId=ItemTrans.ItemSerial 
                     and  Probtype.RequestTypeId=ItemTrans.ItemSerial
inner join  CK_Maint_Categories Category
on Category.CategoryId=Probtype.CategoryId
left join Storeuser Store on Store.Username=ItemTrans.BranchName ";

    }
}
