using CK_Maintenance.ViewModel;

namespace CK_Maintenance.DTO
{
    public class ItemDTO : ConnectionDB
    {
        public string ItemCode { get; set; } // HSales.Serial
        public string ItemCode2 { get; set; } // HSales.Serial
        public string ItemLookupCode { get; set; } // HSales.Serial
        public string Factor { get; set; } // HSales.Serial
        public string ItemName { get; set; } // HSales.Serial
        public string SerialNumber { get; set; } // HSales.Serial
        public string Active { get; set; } // HSales.Serial
        public string CategoryName { get; set; } // HSales.Serial
        public string Company { get; set; } // HSales.Serial
        public string Warehouse { get; set; } // HSales.Serial
        public string Unit { get; set; } // HSales.Serial
    }
}
