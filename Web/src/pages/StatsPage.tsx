import { useEffect, useState, useRef, useCallback } from 'react'
import * as echarts from 'echarts'
import { Badge } from '@/components/atoms'
import { getSystemInfo, getDnsBlockStats, getMemberCompare, type SystemInfo, type DnsBlockCategory, type MemberCompareItem } from '@/lib/api'
import { showToast } from '@/stores/toastStore'
import { Skeleton } from '@/components/common'
import { formatBytes, formatDuration } from '@/lib/utils'

// 组件元信息：标签、描述、是否可一键安装
const componentMeta: Record<string, { label: string; desc: string; installable: boolean }> = {
  avahi:     { label: 'mDNS / Avahi', desc: '通过 mDNS 协议发现局域网设备主机名（Apple / Linux / IoT 设备）', installable: true },
  nmblookup: { label: 'NetBIOS',      desc: '通过 NetBIOS 协议发现 Windows 设备主机名',                    installable: true },
  pppoe:     { label: 'PPPoE 拨号',   desc: '宽带拨号上网支持',                                            installable: true },
  dhcp:      { label: 'DHCP 服务',    desc: 'DHCP 地址分配（由 dnsmasq 提供）',                            installable: false },
  dnsmasq:   { label: 'Dnsmasq',      desc: 'DNS 解析 + DHCP 服务',                                        installable: true },
  iptables:  { label: 'Iptables',     desc: '防火墙 / NAT / 流量过滤',                                     installable: true },
  iproute2:  { label: 'Iproute2',     desc: '路由 / QoS / 高级网络配置',                                   installable: true },
  wireguard: { label: 'WireGuard',    desc: 'VPN 服务',                                                    installable: true },
  vlan:      { label: 'VLAN',         desc: '虚拟局域网划分',                                              installable: true },
  dpi:       { label: 'DPI',          desc: '深度包检测（预留）',                                          installable: false },
  ids:       { label: 'IDS',          desc: '入侵检测（预留）',                                            installable: false },
}

const BASE = '/api'

export function StatsPage() {
  const [info, setInfo] = useState<SystemInfo | null>(null)
  const [blockStats, setBlockStats] = useState<DnsBlockCategory[]>([])
  const [memberCompare, setMemberCompare] = useState<MemberCompareItem[]>([])
  const [loading, setLoading] = useState(true)
  const [installing, setInstalling] = useState<string | null>(null)
  const chartRef = useRef<HTMLDivElement>(null)
  const chartInstance = useRef<echarts.ECharts | null>(null)

  /** 一键安装可选组件 */
  const installComponent = useCallback(async (name: string) => {
    if (installing) return
    setInstalling(name)
    try {
      const res = await fetch(`${BASE}/system/install-component?name=${encodeURIComponent(name)}`, { method: 'POST', credentials: 'include' })
      const data = await res.json()
      if (data.success) {
        showToast('success', data.message || `安装 ${name} 已触发`)
        // 5 秒后刷新页面状态
        setTimeout(async () => {
          try {
            const i = await (await fetch(`${BASE}/system/info`, { credentials: 'include' })).json()
            setInfo(i)
          } catch { /* 静默 */ }
        }, 5000)
      } else {
        showToast('error', data.error || '安装失败')
      }
    } catch {
      showToast('error', '请求失败，请检查网络连接')
    } finally {
      setInstalling(null)
    }
  }, [installing])

  useEffect(() => {
    Promise.all([getSystemInfo(), getDnsBlockStats(), getMemberCompare(30)])
      .then(([i, b, m]) => { setInfo(i); setBlockStats(b.data); setMemberCompare(m) })
      .catch(() => {})
      .finally(() => setLoading(false))
  }, [])

  /**
   * 成员对比图表 — 多系列柱状图
   * 横轴：成员名称；纵轴（左）：在线时长(h) + 总流量(GB)；纵轴（右）：拦截次数
   * 数据来源：getMemberCompare(30)（近 30 天汇总）
   */
  useEffect(() => {
    if (!chartRef.current || memberCompare.length === 0) return

    if (chartInstance.current) chartInstance.current.dispose()
    const chart = echarts.init(chartRef.current)
    chartInstance.current = chart

    const names = memberCompare.map(m => m.displayName || m.name)
    const onlineHours = memberCompare.map(m => Math.round(m.totalOnlineSeconds / 3600 * 10) / 10)
    const traffics = memberCompare.map(m => Math.round((m.totalRxBytes + m.totalTxBytes) / (1024 * 1024 * 1024) * 10) / 10)
    const blocked = memberCompare.map(m => m.totalBlockedCount)

    chart.setOption({
      tooltip: {
        trigger: 'axis',
        axisPointer: { type: 'shadow' },
        backgroundColor: 'var(--color-surface-0)',
        borderColor: 'var(--color-border-subtle)',
        textStyle: { color: 'var(--color-text-primary)', fontSize: 12 },
      },
      legend: {
        data: ['在线时长(h)', '总流量(GB)', '拦截次数'],
        bottom: 0,
        textStyle: { color: 'var(--color-text-secondary)', fontSize: 11 },
      },
      grid: { left: 60, right: 20, top: 20, bottom: 40 },
      xAxis: {
        type: 'category',
        data: names,
        axisLabel: { color: 'var(--color-text-secondary)', fontSize: 11 },
        axisLine: { lineStyle: { color: 'var(--color-border-subtle)' } },
      },
      yAxis: [
        {
          type: 'value',
          name: '时长/流量',
          axisLabel: { color: 'var(--color-text-tertiary)', fontSize: 10 },
          splitLine: { lineStyle: { color: 'var(--color-border-subtle)', type: 'dashed' } },
        },
        {
          type: 'value',
          name: '次数',
          axisLabel: { color: 'var(--color-text-tertiary)', fontSize: 10 },
          splitLine: { show: false },
        },
      ],
      series: [
        {
          name: '在线时长(h)',
          type: 'bar',
          data: onlineHours,
          itemStyle: { color: '#34D399' },
          barMaxWidth: 24,
        },
        {
          name: '总流量(GB)',
          type: 'bar',
          data: traffics,
          itemStyle: { color: '#60A5FA' },
          barMaxWidth: 24,
        },
        {
          name: '拦截次数',
          type: 'bar',
          yAxisIndex: 1,
          data: blocked,
          itemStyle: { color: '#F87171' },
          barMaxWidth: 24,
        },
      ],
    })

    const handleResize = () => chart.resize()
    window.addEventListener('resize', handleResize)
    return () => {
      window.removeEventListener('resize', handleResize)
      chart.dispose()
    }
  }, [memberCompare])

  // 主题变化时重置图表
  useEffect(() => {
    const observer = new MutationObserver(() => {
      if (chartInstance.current) {
        chartInstance.current.dispose()
        chartInstance.current = null
        // 触发重建
        if (chartRef.current && memberCompare.length > 0) {
          const chart = echarts.init(chartRef.current)
          chartInstance.current = chart
          // 简化的 resize 触发重绘
          chart.resize()
        }
      }
    })
    observer.observe(document.documentElement, { attributes: true, attributeFilter: ['class'] })
    return () => observer.disconnect()
  }, [memberCompare.length])

  if (loading) return <Skeleton variant="chart" />

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">数据统计</h1>

      {/* 系统概览 */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-3 mb-6">
        <StatCard label="平台" value={info?.isLinux ? 'Linux' : 'Windows/macOS'} />
        <StatCard label="主机名" value={info?.hostName || '-'} />
        <StatCard label=".NET 版本" value={info?.dotNetVersion || '-'} />
        <StatCard label="系统" value={info?.osVersion?.split(' ')[0] || '-'} />
      </div>

      {/* 成员对比 */}
      {memberCompare.length > 0 && (
        <div className="glass-panel p-5 mb-6">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">
            成员对比（近 30 天）
          </h2>
          <div ref={chartRef} className="w-full" style={{ height: 300 }} />
          {/* 数据明细 */}
          <div className="mt-4 overflow-x-auto">
            <table className="w-full text-xs">
              <thead>
                <tr className="border-b border-[var(--color-border-subtle)] text-[var(--color-text-tertiary)]">
                  <th className="text-left py-2 px-2">成员</th>
                  <th className="text-right py-2 px-2">角色</th>
                  <th className="text-right py-2 px-2">设备数</th>
                  <th className="text-right py-2 px-2">在线时长</th>
                  <th className="text-right py-2 px-2">总流量</th>
                  <th className="text-right py-2 px-2">拦截次数</th>
                  <th className="text-right py-2 px-2">月度配额</th>
                </tr>
              </thead>
              <tbody>
                {memberCompare.map((m) => (
                  <tr key={m.memberId} className="border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)]">
                    <td className="py-2 px-2 text-[var(--color-text-primary)]">{m.displayName}</td>
                    <td className="py-2 px-2 text-right text-[var(--color-text-secondary)]">{m.role || '-'}</td>
                    <td className="py-2 px-2 text-right text-[var(--color-text-secondary)]">{m.deviceCount}</td>
                    <td className="py-2 px-2 text-right text-[var(--color-text-secondary)]">{formatDuration(m.totalOnlineSeconds)}</td>
                    <td className="py-2 px-2 text-right text-[var(--color-text-secondary)]">{formatBytes(m.totalRxBytes + m.totalTxBytes)}</td>
                    <td className="py-2 px-2 text-right">
                      <Badge variant={m.totalBlockedCount > 100 ? 'danger' : m.totalBlockedCount > 10 ? 'warning' : 'default'}>
                        {m.totalBlockedCount}
                      </Badge>
                    </td>
                    <td className="py-2 px-2 text-right text-[var(--color-text-secondary)]">
                      {m.monthlyQuota > 0 ? formatBytes(m.monthlyQuota) : '不限'}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}

      {/* 功能支持 */}
      {info?.capabilities && (
        <div className="glass-panel p-5 mb-6">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">功能支持度</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
            {Object.entries(info.capabilities).map(([key, val]) => {
              const meta = componentMeta[key]
              return (
                <div key={key} className="flex items-start gap-3 text-sm p-2.5 rounded-lg bg-[var(--color-surface-1)]">
                  <Badge variant={val ? 'success' : 'default'} className="shrink-0 mt-0.5">
                    {val ? '已安装' : '未安装'}
                  </Badge>
                  <div className="flex-1 min-w-0">
                    <div className="font-medium text-[var(--color-text-primary)]">{meta?.label ?? key}</div>
                    {meta?.desc && (
                      <div className="text-xs text-[var(--color-text-tertiary)] mt-0.5">{meta.desc}</div>
                    )}
                  </div>
                  {/* 可安装组件显示一键安装按钮 */}
                  {meta?.installable && !val && (
                    <button
                      onClick={() => installComponent(key)}
                      disabled={installing != null}
                      className="shrink-0 px-2.5 py-1 text-xs font-medium rounded-lg border border-[var(--color-border-default)] text-[var(--color-brand-600)] hover:bg-[var(--color-brand-50)] dark:hover:bg-[var(--color-brand-900)]/20 transition-colors disabled:opacity-50 disabled:cursor-not-allowed"
                    >
                      {installing === key ? '安装中…' : '安装'}
                    </button>
                  )}
                </div>
              )
            })}
          </div>
        </div>
      )}

      {/* DNS 拦截统计 */}
      <div className="glass-panel p-5 mb-6">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">DNS 拦截统计</h2>
        {blockStats.length === 0 ? (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-8">暂无拦截数据</p>
        ) : (
          <div className="space-y-2">
            {blockStats.map((s) => {
              const total = blockStats.reduce((sum, x) => sum + x.count, 0)
              const pct = total > 0 ? Math.round((s.count / total) * 100) : 0
              return (
                <div key={s.category}>
                  <div className="flex justify-between text-xs mb-1">
                    <span className="text-[var(--color-text-secondary)]">{s.category}</span>
                    <span className="text-[var(--color-text-tertiary)]">{s.count} 次 ({pct}%)</span>
                  </div>
                  <div className="h-2 rounded-full bg-[var(--color-surface-3)] overflow-hidden">
                    <div className="h-full rounded-full bg-[image:var(--gradient-brand)] transition-all duration-500" style={{ width: `${Math.max(pct, 2)}%` }} />
                  </div>
                </div>
              )
            })}
          </div>
        )}
      </div>

      {/* 数据说明 */}
      <div className="glass-panel p-5">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">数据说明</h2>
        <ul className="text-xs text-[var(--color-text-tertiary)] space-y-1 list-disc list-inside">
          <li>网口流量每分钟采集一次，数据按天分表存储</li>
          <li>分钟级数据保留 7 天，小时级保留 90 天，日级保留 365 天</li>
          <li>设备级别流量统计需要 Linux 环境，Windows/macOS 仅支持基础系统信息</li>
          <li>详细统计图表请访问 <a href="/admin/Stats" className="text-[var(--color-brand-500)] hover:underline">Cube 后台统计</a></li>
        </ul>
      </div>
    </div>
  )
}

function StatCard({ label, value }: { label: string; value: string }) {
  return (
    <div className="glass-panel p-4 text-center">
      <p className="text-2xl font-bold text-[var(--color-brand-500)]">{value}</p>
      <p className="text-xs text-[var(--color-text-tertiary)] mt-1">{label}</p>
    </div>
  )
}
