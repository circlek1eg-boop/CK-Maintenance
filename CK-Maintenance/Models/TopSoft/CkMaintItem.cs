using System;
using System.Collections.Generic;

namespace CK_Maintenance.Models.TopSoft;

public partial class CkMaintItem
{
    public int Serial { get; set; }

    public int? Code { get; set; }

    public string? SerialNumber { get; set; }

    public string? Name { get; set; }

    public string? Createdby { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public short? ItemCategoryId { get; set; }
}
