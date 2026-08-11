using System;
using System.Collections.Generic;

namespace CK_Maintenance.Models.TopSoft;

public partial class CkMaintProblemType
{
    public int RequestTypeId { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual CkMaintCategory Category { get; set; } = null!;
}
