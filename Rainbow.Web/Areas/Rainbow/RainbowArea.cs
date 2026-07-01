using System.ComponentModel;
using NewLife;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Rainbow;

[DisplayName("彩虹桥")]
public class RainbowArea : AreaBase
{
    public RainbowArea() : base(nameof(RainbowArea).TrimEnd("Area")) { }
}