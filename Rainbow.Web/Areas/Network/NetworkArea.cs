using System.ComponentModel;
using NewLife;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network;

/// <summary>网络管理区域</summary>
[DisplayName("网络管理")]
public class NetworkArea : AreaBase
{
    public NetworkArea() : base(nameof(NetworkArea).TrimEnd("Area")) { }

    static NetworkArea() => RegisterArea<NetworkArea>();
}
