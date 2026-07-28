import { useEffect, useRef, useState } from 'react';
import * as echarts from 'echarts';
import {
  getSystemStats, getTraffic, getWanInterfaces, getOnlineDevices, getDnsBlockStats, getStatsSummary,
  type SystemStats, type TrafficItem, type WanInterface, type Device, type DnsBlockCategory, type StatsSummary,
} from '../lib/api';
import { Icon, EmptyState, Skeleton } from '@/components/common';

// 格式化流量速率
function fmtSpeed(bytesPerSec: number): string {
  if (bytesPerSec >= 1e9) return `${(bytesPerSec / 1e9).toFixed(1)} GB/s`;
  if (bytesPerSec >= 1e6) return `${(bytesPerSec / 1e6).toFixed(1)} MB/s`;
  if (bytesPerSec >= 1e3) return `${(bytesPerSec / 1e3).toFixed(1)} KB/s`;
  return `${bytesPerSec} B/s`;
}

// 格式化字节
function fmtBytes(bytes: number): string {
  if (bytes >= 1e12) return `${(bytes / 1e12).toFixed(2)} TB`;
  if (bytes >= 1e9) return `${(bytes / 1e9).toFixed(2)} GB`;
  if (bytes >= 1e6) return `${(bytes / 1e6).toFixed(2)} MB`;
  if (bytes >= 1e3) return `${(bytes / 1e3).toFixed(2)} KB`;
  return `${bytes} B`;
}

export function Dashboard() {
  const [stats, setStats] = useState<SystemStats | null>(null);
  const [wanList, setWanList] = useState<WanInterface[]>([]);
  const [onlineDevices, setOnlineDevices] = useState<Device[]>([]);
  const [blockStats, setBlockStats] = useState<DnsBlockCategory[]>([]);
  const [summary, setSummary] = useState<StatsSummary | null>(null);
  const [showAllTraffic, setShowAllTraffic] = useState(false);
  const chartRef = useRef<HTMLDivElement>(null);
  const chartInstance = useRef<echarts.ECharts | null>(null);
  const resizeHandler = useRef<(() => void) | null>(null);
  const trafficHistory = useRef<Map<string, Array<[number, number]>>>(new Map()); // name -> [ts, txSpeed]
  const trafficScopeRef = useRef('auto'); // 跨闭包共享当前 scope

  // 数据轮询（仅挂载时启动一次）
  useEffect(() => {
    const fetchData = async () => {
      try {
        const [s, wan, devices, blocks, sm] = await Promise.all([
          getSystemStats(),
          getWanInterfaces(),
          getOnlineDevices(),
          getDnsBlockStats(),
          getStatsSummary(),
        ]);
        setStats(s);
        setWanList(wan.data);
        setOnlineDevices(devices.data);
        setBlockStats(blocks.data);
        setSummary(sm);
      } catch { /* 后端未就绪时静默 */ }
    };

    // 首次加载
    fetchData();

    // 流量图表: 获取各接口流量
    const fetchTraffic = async () => {
      try {
        const data = await getTraffic(trafficScopeRef.current);
        if (data.length > 0) updateChart(data);
      } catch { /* 静默 */ }
    };
    fetchTraffic();

    const t1 = setInterval(fetchData, 5000);
    const t2 = setInterval(fetchTraffic, 5000);
    return () => {
      clearInterval(t1);
      clearInterval(t2);
      if (resizeHandler.current) {
        window.removeEventListener('resize', resizeHandler.current);
      }
      chartInstance.current?.dispose();
    };
  }, []);

  // 切换显示全部/自动过滤
  useEffect(() => {
    trafficScopeRef.current = showAllTraffic ? 'all' : 'auto';
  }, [showAllTraffic]);

  function updateChart(data: TrafficItem[]) {
    let chart = chartInstance.current;

    // 懒初始化：首次有流量数据且 DOM 就绪时创建 ECharts（避免依赖 useEffect 时序）
    if (!chart && chartRef.current) {
      chart = echarts.init(chartRef.current);
      chartInstance.current = chart;

      const root = document.documentElement;
      const textSecondary = getComputedStyle(root).getPropertyValue('--color-text-secondary').trim();
      const textTertiary = getComputedStyle(root).getPropertyValue('--color-text-tertiary').trim();
      const borderSubtle = getComputedStyle(root).getPropertyValue('--color-border-subtle').trim();
      const surface0 = getComputedStyle(root).getPropertyValue('--color-surface-0').trim();

      chart.setOption({
        tooltip: {
          trigger: 'axis',
          backgroundColor: surface0,
          borderColor: borderSubtle,
          textStyle: { color: textSecondary, fontSize: 12 },
        },
        legend: { data: [] as string[], bottom: 0, textStyle: { color: textSecondary, fontSize: 11 } },
        grid: { left: 50, right: 30, top: 20, bottom: 40 },
        xAxis: {
          type: 'time',
          axisLabel: { fontSize: 10, color: textTertiary },
          axisLine: { lineStyle: { color: borderSubtle } },
          splitLine: { show: false },
        },
        yAxis: {
          type: 'value',
          axisLabel: { formatter: (v: number) => fmtSpeed(v), color: textTertiary, fontSize: 10 },
          splitLine: { lineStyle: { color: borderSubtle, type: 'dashed' } },
        },
        series: [],
      });

      const handleResize = () => chart!.resize();
      resizeHandler.current = handleResize;
      window.addEventListener('resize', handleResize);
    }

    if (!chart) return;

    const now = Date.now();
    const history = trafficHistory.current;
    const keepTime = now - 60000; // 保留最近 60 秒

    // 同时追踪 rx（下载）和 tx（上传）两个方向
    for (const item of data) {
      const rawKey = item.rawName || item.name;
      for (const dir of ['rx', 'tx'] as const) {
        const key = `${dir}_${rawKey}`;
        if (!history.has(key)) history.set(key, []);
        const arr = history.get(key)!;
        const speed = dir === 'rx' ? item.rxSpeed : item.txSpeed;
        arr.push([now, speed]);
        // 清理旧数据
        while (arr.length > 0 && arr[0][0] < keepTime) arr.shift();
      }
    }

    // ── 接口专属色板（每个接口一种色相，rx实线+tx虚线区分方向） ──
    const root = document.documentElement;
    const style = getComputedStyle(root);
    const palette = [
      style.getPropertyValue('--color-chart-1').trim() || '#5b5bff',
      style.getPropertyValue('--color-chart-2').trim() || '#22c55e',
      style.getPropertyValue('--color-chart-3').trim() || '#f59e0b',
      style.getPropertyValue('--color-chart-4').trim() || '#ef4444',
      style.getPropertyValue('--color-chart-5').trim() || '#06b6d4',
      style.getPropertyValue('--color-info').trim() || '#06b6d4',
      '#8b5cf6', // accent-500
      '#ec4899', // pink
    ];

    const series: echarts.SeriesOption[] = [];
    for (let idx = 0; idx < data.length; idx++) {
      const item = data[idx];
      const rawKey = item.rawName || item.name;
      const baseColor = palette[idx % palette.length];

      // 下载曲线 (rx) — 实线 + 面积填充
      const rxKey = `rx_${rawKey}`;
      series.push({
        name: `${item.name} ↓`,
        type: 'line',
        smooth: true,
        symbol: 'none',
        lineStyle: { color: baseColor, width: 2 },
        itemStyle: { color: baseColor },
        areaStyle: { color: baseColor, opacity: 0.10 },
        data: history.get(rxKey) ?? [],
      });
      // 上传曲线 (tx) — 虚线 + 无面积填充（降低透明度以示区分）
      const txKey = `tx_${rawKey}`;
      series.push({
        name: `${item.name} ↑`,
        type: 'line',
        smooth: true,
        symbol: 'none',
        lineStyle: { color: baseColor, width: 2, type: 'dashed' as const },
        itemStyle: { color: baseColor },
        areaStyle: { color: baseColor, opacity: 0.03 },
        data: history.get(txKey) ?? [],
      });
    }

    const allNames = series.map(s => s.name as string);
    chart.setOption({
      legend: { data: allNames },
      series,
    });
  }

  const totalBlockHits = blockStats?.reduce((s, c) => s + c.count, 0) ?? 0;
  const onlineCount = onlineDevices?.length ?? 0;

  if (!stats) return <Skeleton variant="card" />;

  return (
    <div className="animate-fade-in">
      <h1 className="text-2xl font-bold mb-6 flex items-center gap-2 text-[var(--color-text-primary)]">
        <Icon name="dashboard" size="xl" className="text-[var(--color-brand-500)]" />
        系统仪表盘
      </h1>

      {/* 资源面板 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        <StatCard label="CPU" value={`${stats.cpuUsage.toFixed(1)}%`} color="var(--color-chart-1)" />
        <StatCard label="内存" value={`${stats.memoryUsage.toFixed(1)}%`} color="var(--color-chart-2)" />
        <StatCard label="磁盘" value={`${stats.diskUsage.toFixed(1)}%`} color="var(--color-chart-3)" />
        <a href="/network/connections" className="block">
          <StatCard label="连接数" value={`${stats.connectionCount}`} color="var(--color-chart-4)" />
        </a>
      </div>

      {/* 累计流量统计 */}
      {summary && (
        <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
          <StatCard label="今日总流量" value={fmtBytes(summary.today.total)} color="var(--color-chart-1)" />
          <StatCard label="今日下行" value={fmtBytes(summary.today.rxBytes)} color="var(--color-chart-2)" />
          <StatCard label="今日上行" value={fmtBytes(summary.today.txBytes)} color="var(--color-chart-3)" />
          <StatCard label="今日错误/丢包" value={`${summary.today.errors}/${summary.today.dropped}`} color="var(--color-danger)" />
          <StatCard label="昨天总流量" value={fmtBytes(summary.yesterday.total)} color="var(--color-chart-4)" />
          <StatCard label="本月总流量" value={fmtBytes(summary.month.total)} color="var(--color-chart-5)" />
          <StatCard label="在线设备" value={`${summary.onlineDevices}`} color="var(--color-success)" />
        </div>
      )}

      {/* 快捷操作 */}
      <div className="glass-panel p-4 mb-6">
        <h2 className="text-lg font-semibold mb-3 flex items-center gap-2 text-[var(--color-text-primary)]">
          <Icon name="bolt" size="base" className="text-[var(--color-warning)]" />
          快捷操作
        </h2>
        <div className="flex flex-wrap gap-3">
          <QuickAction icon="sync" label="刷新数据" variant="ghost"
            onClick={() => window.location.reload()}
          />
          <QuickAction icon="admin_panel_settings" label="后台管理" variant="ghost"
            onClick={() => window.open('/admin', '_blank')}
          />
          <QuickAction icon="settings" label="系统设置" variant="ghost"
            onClick={() => window.location.href = '/settings'}
          />
        </div>
      </div>

      {/* 实时流量图 */}
      <div className="glass-panel p-4 mb-6">
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-lg font-semibold flex items-center gap-2 text-[var(--color-text-primary)]">
            <Icon name="timeline" size="base" className="text-[var(--color-brand-500)]" />
            实时流量
          </h2>
          <button
            onClick={() => setShowAllTraffic(v => !v)}
            className={`px-3 py-1.5 text-xs font-medium rounded-lg transition-colors ${showAllTraffic
              ? 'bg-[var(--color-brand-500)] text-white shadow-sm'
              : 'bg-[var(--color-surface-1)] text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'
            }`}
          >
            {showAllTraffic ? '智能过滤' : '显示全部'}
          </button>
        </div>
        <div ref={chartRef} style={{ height: 280 }} />
        <div className="flex gap-4 mt-2 text-sm text-[var(--color-text-secondary)]">
          <span className="flex items-center gap-1"><span className="w-2 h-2 rounded-full bg-[var(--color-info)]" /> 下载 {fmtSpeed(stats.rxSpeed)}</span>
          <span className="flex items-center gap-1"><span className="w-2 h-2 rounded-full bg-[var(--color-chart-1)]" /> 上传 {fmtSpeed(stats.txSpeed)}</span>
        </div>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-6">
        {/* WAN 口状态 */}
        <div className="glass-panel p-4">
          <h2 className="text-lg font-semibold mb-3 flex items-center gap-2 text-[var(--color-text-primary)]">
            <Icon name="language" size="base" className="text-[var(--color-chart-1)]" />
            WAN 口状态
          </h2>
          {(wanList?.length ?? 0) === 0 ? (
            <EmptyState preset="empty" title="暂无 WAN 口" description="尚未配置 WAN 接口" />
          ) : (
            <div className="space-y-3">
              {(wanList ?? []).map(w => (
                <div
                  key={w.id}
                  className="flex items-center justify-between p-3 rounded-xl bg-[var(--color-surface-1)] border-l-[3px] transition-colors"
                  style={{ borderLeftColor: w.enable ? 'var(--color-success)' : 'var(--color-surface-3)' }}
                >
                  <div className="flex items-center gap-3">
                    <div
                      className="w-8 h-8 rounded-lg flex items-center justify-center"
                      style={{ backgroundColor: w.enable ? 'var(--color-success-soft)' : 'var(--color-surface-2)' }}
                    >
                      <Icon name="language" size="sm" className={w.enable ? 'text-[var(--color-success)]' : 'text-[var(--color-text-tertiary)]'} />
                    </div>
                    <div>
                      <div className="flex items-center gap-2">
                        <span className="font-medium text-[var(--color-text-primary)]">{w.displayName || w.name}</span>
                        {w.displayName && <span className="text-[10px] text-[var(--color-text-tertiary)] ml-1">{w.name}</span>}
                        <span className="text-[10px] px-1.5 py-0.5 rounded bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)]">{wanKindLabel(w.kind)}</span>
                      </div>
                      {w.ip && <div className="text-xs text-[var(--color-text-tertiary)] mt-0.5">{w.ip}</div>}
                    </div>
                  </div>
                  <div className="text-right">
                    <div className="text-xs mb-1">
                      <span className={w.enable ? 'text-[var(--color-success)]' : 'text-[var(--color-text-tertiary)]'}>{w.enable ? '已启用' : '已停用'}</span>
                    </div>
                    <div className="text-xs space-x-2">
                      <span className="text-[var(--color-info)]">↓{fmtSpeed(w.rxSpeed)}</span>
                      <span className="text-[var(--color-warning)]">↑{fmtSpeed(w.txSpeed)}</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </div>

        {/* 在线设备概览 */}
        <div className="glass-panel p-4">
          <h2 className="text-lg font-semibold mb-3 flex items-center gap-2 text-[var(--color-text-primary)]">
            <Icon name="devices" size="base" className="text-[var(--color-chart-2)]" />
            在线设备 ({onlineCount})
          </h2>
          {onlineCount === 0 ? (
            <EmptyState preset="empty" title="暂无在线设备" description="没有设备连接到网络" />
          ) : (
            <div className="space-y-2 max-h-64 overflow-y-auto">
              {onlineDevices.slice(0, 8).map(d => (
                <div key={d.id} className="flex items-center justify-between text-sm p-2 rounded-lg hover:bg-[var(--color-surface-2)] transition-colors">
                  <div className="flex items-center gap-2.5 min-w-0">
                    <div className="relative flex-shrink-0">
                      <span className="w-2 h-2 rounded-full bg-[var(--color-success)] block" />
                    </div>
                    <Icon name="devices" size="xs" className="text-[var(--color-text-tertiary)] flex-shrink-0" />
                    <span className="font-mono text-xs text-[var(--color-text-primary)] truncate">{d.mac}</span>
                  </div>
                  <div className="text-[var(--color-text-secondary)] text-xs truncate ml-2">
                    {d.name || d.hostName || d.ip || '-'}
                  </div>
                </div>
              ))}
              {onlineCount > 8 && (
                <div className="text-center text-xs text-[var(--color-text-tertiary)]">
                  还有 {onlineCount - 8} 台在线设备...
                </div>
              )}
            </div>
          )}
        </div>
      </div>

      {/**
        * DNS 拦截统计卡片
        * 数据来源：getDnsBlockStats() → 累加各分类 count 得到 totalBlockHits
        * 展示今日拦截总数 + Top 5 拦截域名（通过 blockStats 前 5 项渲染）
        */}
      {/* 拦截统计 */}
      <div className="glass-panel p-4 mb-6">
        <h2 className="text-lg font-semibold mb-3 flex items-center gap-2 text-[var(--color-text-primary)]">
          <Icon name="shield" size="base" className="text-[var(--color-danger)]" />
          DNS 拦截统计（累计 {totalBlockHits} 次）
        </h2>
        {(blockStats?.length ?? 0) === 0 ? (
          <EmptyState preset="empty" title="暂无拦截数据" description="没有 DNS 拦截记录" />
        ) : (
          <div className="space-y-3">
            {(blockStats ?? []).map((b, i) => {
              const maxCount = Math.max(...blockStats.map(x => x.count), 1);
              const ratio = b.count / maxCount;
              const chartColors = ['var(--color-chart-1)', 'var(--color-chart-2)', 'var(--color-chart-3)', 'var(--color-chart-4)'];
              const barColor = chartColors[i % chartColors.length];
              return (
                <div key={b.category} className="flex items-center gap-3">
                  <span className="w-16 text-xs text-[var(--color-text-secondary)] text-right shrink-0">{categoryLabel(b.category)}</span>
                  <div className="flex-1 h-7 rounded-lg bg-[var(--color-surface-2)] overflow-hidden relative">
                    <div
                      className="h-full rounded-lg transition-all duration-500 ease-out flex items-center justify-end px-2"
                      style={{ width: `${Math.max(ratio * 100, 4)}%`, backgroundColor: barColor, opacity: 0.85 }}
                    >
                      <span className="text-[10px] font-medium text-white">{b.count}</span>
                    </div>
                  </div>
                  <span className="text-[10px] text-[var(--color-text-tertiary)] w-12 shrink-0">{b.count} 条规则</span>
                </div>
              );
            })}
          </div>
        )}
      </div>

      {/* 运行时间 */}
      <div className="glass-panel p-4 text-sm text-[var(--color-text-secondary)]">
        <Icon name="schedule" size="sm" className="inline align-middle mr-1" />
        运行时间：{Math.floor(stats.uptimeSeconds / 3600)} 时 {Math.floor((stats.uptimeSeconds % 3600) / 60)} 分{' '}
        {stats.rxSpeed > 0 && `| 总下载 ${fmtBytes(stats.rxSpeed * stats.uptimeSeconds)}`}
      </div>
    </div>
  );
}

function categoryLabel(cat: string): string {
  const map: Record<string, string> = {
    Ad: '广告', Tracker: '追踪器', Malware: '恶意软件', Adult: '成人内容', Custom: '自定义',
  };
  return map[cat] || cat;
}

function wanKindLabel(kind: number): string {
  const map: Record<number, string> = { 0: 'DHCP', 1: 'PPPoE', 2: '静态IP' };
  return map[kind] || `类型${kind}`;
}

function StatCard({ label, value, color }: { label: string; value: string; color: string }) {
  const numValue = parseFloat(value);
  const isPercent = value.includes('%');
  const progress = isPercent ? Math.min(Math.max(numValue, 0), 100) : 0;

  return (
    <div className="glass-panel p-4 text-center relative overflow-hidden">
      {/* 进度条指示器 */}
      {isPercent && (
        <div className="absolute bottom-0 left-0 right-0 h-1 bg-[var(--color-surface-2)]">
          <div
            className="h-full transition-all duration-500 ease-out"
            style={{ width: `${progress}%`, backgroundColor: color }}
          />
        </div>
      )}
      <div className="text-2xl font-bold tracking-tight" style={{ color }}>{value}</div>
      <div className="text-sm text-[var(--color-text-secondary)] mt-1">{label}</div>
    </div>
  );
}
function QuickAction({ icon, label, variant, onClick }: {
  icon: string; label: string; variant: 'primary' | 'secondary' | 'ghost' | 'danger'; onClick: () => void;
}) {
  const base = 'inline-flex items-center gap-2 px-4 py-2.5 rounded-xl text-sm font-medium transition-all duration-200 hover:-translate-y-0.5 hover:shadow-md active:scale-95';
  const variantClass = {
    primary: 'bg-[image:var(--gradient-brand)] text-white',
    secondary: 'bg-[var(--color-surface-2)] text-[var(--color-text-primary)] border border-[var(--color-border-subtle)]',
    ghost: 'bg-transparent text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
    danger: 'bg-[var(--color-danger-soft)] text-[var(--color-danger)] border border-[var(--color-danger)]/20 hover:bg-[var(--color-danger)]/20',
  };
  return (
    <button className={`${base} ${variantClass[variant]}`} onClick={onClick}>
      <Icon name={icon} size="lg" />
      {label}
    </button>
  );
}