using System.ComponentModel;
using NewLife;
using NewLife.Cube;

namespace Rainbow.Web.Areas.Stats;

[DisplayName("彩虹桥统计")]
public class StatsArea : AreaBase
{
    public StatsArea() : base(nameof(StatsArea).TrimEnd("Area")) { }
}