using System.ComponentModel;
using NewLife;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Network;

[DisplayName("彩虹桥网络")]
public class NetworkArea : AreaBase
{
    public NetworkArea() : base(nameof(NetworkArea).TrimEnd("Area")) { }
}