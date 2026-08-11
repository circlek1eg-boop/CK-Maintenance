using System;
using System.Collections.Generic;

namespace CK_Maintenance.Models.TopSoft;

public partial class CkMaintCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<CkMaintProblemType> CkMaintProblemTypes { get; set; } = new List<CkMaintProblemType>();
}
