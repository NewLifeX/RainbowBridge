using System.ComponentModel;
using NewLife;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Admin;

/// <summary>系统管理区域</summary>
[DisplayName("系统管理")]
public class AdminArea : AreaBase
{
    public AdminArea() : base(nameof(AdminArea).TrimEnd("Area")) { }

    static AdminArea() => RegisterArea<AdminArea>();
}
