import { useEffect, useState, useCallback, useMemo } from 'react'
import { Button, Toggle } from '@/components/atoms'
import { Icon } from '@/components/common/Icon'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import {
  getMembers,
  getDevices,
  blockDevice,
  unblockDevice,
  setFamilySchedule,
  getFamilySchedule,
  removeFamilySchedule,
  familyReward,
  getChildrenMode,
  toggleChildrenMode,
  type Member,
  type Device,
} from '@/lib/api'

// ── 类型 ──

interface ChildDevice {
  mac: string
  name: string
  hostName?: string
  ip?: string
  vendor?: string
  online: boolean
  blocked: boolean
  memberName: string
  memberId: number
  hasSchedule: boolean
  scheduleStart?: string
  scheduleEnd?: string
  scheduleWeekDays?: number
  lastOnline?: string
  dailyQuotaMinutes?: number
  onlineTime?: number
}

const WEEKDAY_LABELS = ['日', '一', '二', '三', '四', '五', '六']
const WEEKDAY_BITS = [1, 2, 4, 8, 16, 32, 64]

// ── 组件 ──

export function FamilyPage() {
  const [devices, setDevices] = useState<ChildDevice[]>([])
  const [loading, setLoading] = useState(true)
  const [showScheduleModal, setShowScheduleModal] = useState(false)
  const [scheduleDevice, setScheduleDevice] = useState<ChildDevice | null>(null)
  const [scheduleStart, setScheduleStart] = useState('22:00')
  const [scheduleEnd, setScheduleEnd] = useState('07:00')
  const [scheduleWeekDays, setScheduleWeekDays] = useState(127)
  const [rewardDevice, setRewardDevice] = useState<ChildDevice | null>(null)
  const [rewardMinutes, setRewardMinutes] = useState(30)
  // DNS 儿童模式状态
  const [childDnsEnabled, setChildDnsEnabled] = useState(false)
  const [childDnsCount, setChildDnsCount] = useState(0)

  // 加载孩子设备
  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      // 获取所有成员，筛选孩子
      const [membersResp, devicesResp, cm] = await Promise.all([
        getMembers(),
        getDevices(1, 500),
        getChildrenMode().catch(() => ({ enabled: false, whitelistRuleCount: 0 })),
      ])
      setChildDnsEnabled(cm.enabled)
      setChildDnsCount(cm.whitelistRuleCount)

      const childMembers = (membersResp.data as Member[]).filter(m => m.role === 'Child')
      const allDevices = devicesResp.data as Device[]

      // 找到孩子拥有的设备（通过 memberId 关联）
      const childIds = new Set(childMembers.map(m => m.id))
      const childDevices = allDevices.filter(d => d.memberId && childIds.has(d.memberId))

      // 获取每个设备的 schedule 状态
      const result: ChildDevice[] = await Promise.all(
        childDevices.map(async (d) => {
          let hasSchedule = false
          let scheduleStart: string | undefined
          let scheduleEnd: string | undefined
          let scheduleWeekDays = 127
          try {
            const s = await getFamilySchedule(d.mac)
            hasSchedule = s.hasSchedule
            scheduleStart = s.start
            scheduleEnd = s.end
            scheduleWeekDays = s.weekDays ?? 127
          } catch { /* 忽略 */ }

          return {
            mac: d.mac,
            name: d.name || d.hostName || d.mac,
            hostName: d.hostName,
            ip: d.ip,
            vendor: d.vendor,
            online: d.online ?? false,
            blocked: !d.enable,
            memberName: childMembers.find(m => m.id === d.memberId)?.displayName || childMembers.find(m => m.id === d.memberId)?.name || '孩子',
            memberId: d.memberId ?? 0,
            hasSchedule,
            scheduleStart,
            scheduleEnd,
            scheduleWeekDays,
            lastOnline: d.lastOnline,
            dailyQuotaMinutes: (d as any).dailyQuotaMinutes ?? 0,
            onlineTime: (d as any).onlineTime ?? 0,
          }
        })
      )
      setDevices(result)
    } catch { /* 静默 */ }
    setLoading(false)
  }, [])

  useEffect(() => { fetchData() }, [fetchData])

  // 拉黑/解封（通过设备 API，联动防火墙）
  const handleBlock = async (d: ChildDevice) => {
    try {
      if (d.blocked) {
        await unblockDevice(d.mac)
        showToast('success', `${d.name} 已解封，网络已恢复`)
      } else {
        await blockDevice(d.mac)
        showToast('success', `${d.name} 已拉黑，网络已阻断`)
      }
      await fetchData()
    } catch { showToast('error', '操作失败') }
  }

  // 设置定时断网时间段
  const handleSetSchedule = async () => {
    if (!scheduleDevice) return
    try {
      const schedule = `${scheduleStart}-${scheduleEnd}`
      await setFamilySchedule(scheduleDevice.mac, schedule, scheduleWeekDays)
      const weekDayStr = scheduleWeekDays === 127 ? '每天' : formatWeekDays(scheduleWeekDays)
      showToast('success', `已为 ${scheduleDevice.name} 设置定时断网 ${schedule}（${weekDayStr}）`)
      setShowScheduleModal(false)
      setScheduleDevice(null)
      await fetchData()
    } catch { showToast('error', '设置失败') }
  }

  // 格式化星期显示
  const formatWeekDays = (bits: number) => {
    if (bits === 127) return '每天'
    const days = WEEKDAY_BITS.map((b, i) => (bits & b) !== 0 ? WEEKDAY_LABELS[i] : null).filter(Boolean)
    if (days.length === 0) return '从不'
    if (days.length === 5 && bits === 31) return '工作日（周一~周五）'
    if (days.length === 2 && bits === 96) return '周末（周六~周日）'
    return `每周${days.join('')}`
  }

  // 移除定时断网
  const handleRemoveSchedule = async (d: ChildDevice) => {
    try {
      await removeFamilySchedule(d.mac)
      showToast('success', `已取消 ${d.name} 的定时断网`)
      await fetchData()
    } catch { showToast('error', '取消失败') }
  }

  // 预设时间段
  const PRESET_SCHEDULES = [
    { label: '夜间断网', start: '22:00', end: '07:00', desc: '晚上10点 ~ 次日早上7点' },
    { label: '早睡模式', start: '21:00', end: '06:00', desc: '晚上9点 ~ 次日早上6点' },
    { label: '午休管控', start: '12:30', end: '13:30', desc: '中午12点半 ~ 下午1点半' },
    { label: '晚餐学习', start: '18:00', end: '21:00', desc: '下午6点 ~ 晚上9点' },
  ]

  // 判断是否跨零点
  const isOvernight = useMemo(() => {
    return scheduleStart && scheduleEnd && scheduleStart >= scheduleEnd
  }, [scheduleStart, scheduleEnd])

  // 生成可视化时间轴刻度
  const timeTicks = useMemo(() => {
    const ticks: { hour: number; label: string; active: boolean }[] = []
    for (let h = 0; h < 24; h++) {
      const label = `${h.toString().padStart(2, '0')}:00`
      const startMin = parseInt(scheduleStart?.replace(':', '') || '0')
      const endMin = parseInt(scheduleEnd?.replace(':', '') || '0')
      const hMin = h * 100
      let active = false
      if (isOvernight) {
        // 跨零点：22:00~23:59 或 00:00~07:00
        active = hMin >= startMin || hMin < endMin
      } else {
        active = hMin >= startMin && hMin < endMin
      }
      ticks.push({ hour: h, label, active })
    }
    return ticks
  }, [scheduleStart, scheduleEnd, isOvernight])

  // 临时奖励
  const handleReward = async () => {
    if (!rewardDevice) return
    try {
      await familyReward(rewardDevice.mac, rewardMinutes)
      showToast('success', `${rewardDevice.name} 获得 ${rewardMinutes} 分钟额外上网时间！`)
      setRewardDevice(null)
      await fetchData()
    } catch { showToast('error', '奖励失败') }
  }

  // ── 设备卡片颜色主题 ──
  const cardTheme = (d: ChildDevice) => {
    if (d.blocked) return {
      border: 'border-[var(--color-danger)]/25',
      bg: 'bg-gradient-to-br from-[color:color-mix(in_srgb,var(--color-danger)_6%,transparent)] to-[color:color-mix(in_srgb,var(--color-danger)_2%,transparent)]',
      dot: 'bg-[var(--color-danger)]',
    }
    if (d.online) return {
      border: 'border-[var(--color-success)]/20',
      bg: 'bg-gradient-to-br from-[color:color-mix(in_srgb,var(--color-success)_4%,transparent)] to-transparent',
      dot: 'bg-[var(--color-success)] animate-pulse',
    }
    return {
      border: 'border-[var(--color-border-subtle)]',
      bg: 'bg-[var(--color-surface-1)]',
      dot: 'bg-[var(--color-text-muted)]',
    }
  }

  return (
    <div>
      {/* ── 标题 ── */}
      <div className="flex items-center gap-4 mb-5">
        <div className="flex items-center justify-center w-10 h-10 rounded-xl bg-gradient-to-br from-[var(--color-brand-500)]/15 to-[var(--color-accent-500)]/15 border border-[var(--color-brand-300)]/20">
          <Icon name="family_restroom" size="lg" className="text-[var(--color-brand-500)]" />
        </div>
        <div>
          <h1 className="text-xl font-bold text-[var(--color-text-primary)] leading-tight">家庭管控</h1>
          <p className="text-xs text-[var(--color-text-tertiary)] mt-0.5">为孩子的设备设置上网规则，守护健康成长</p>
        </div>
        {devices.length > 0 && (
          <div className="ml-auto flex items-center gap-2 px-3 py-1.5 rounded-full bg-[var(--color-surface-2)] text-xs text-[var(--color-text-secondary)]">
            <span className="w-2 h-2 rounded-full bg-[var(--color-success)]" />
            {devices.filter(d => d.online).length} 在线
            <span className="text-[var(--color-text-muted)]">/</span>
            {devices.length} 设备
          </div>
        )}
      </div>

      {/* ── 功能说明卡片 ── */}
      <div className="mb-5 grid grid-cols-1 sm:grid-cols-3 gap-3">
        {([
          { icon: 'wifi_off', color: 'text-[var(--color-danger)]', bg: 'bg-[var(--color-danger-soft)]', title: '立即断网', desc: '一键阻断设备上网，即时生效' },
          { icon: 'schedule', color: 'text-[var(--color-info)]', bg: 'bg-[var(--color-info-soft)]', title: '定时规则', desc: '按时间段自动断网/恢复' },
          { icon: 'star', color: 'text-[var(--color-warning)]', bg: 'bg-[var(--color-warning-soft)]', title: '临时奖励', desc: '按时长奖励上网时间' },
        ]).map((f) => (
          <div key={f.title} className="flex items-center gap-3 p-3 rounded-xl border border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]">
            <div className={`flex items-center justify-center w-9 h-9 rounded-lg ${f.bg}`}>
              <Icon name={f.icon} size="base" className={f.color} />
            </div>
            <div>
              <div className="text-sm font-medium text-[var(--color-text-primary)]">{f.title}</div>
              <div className="text-[11px] text-[var(--color-text-tertiary)]">{f.desc}</div>
            </div>
          </div>
        ))}
      </div>

      {/* ── DNS 儿童模式卡片 ── */}
      <div className="mb-5 flex items-center justify-between p-4 rounded-xl border border-[var(--color-border-subtle)] bg-gradient-to-br from-[var(--color-brand-50)]/40 to-[var(--color-accent-50)]/20 dark:from-[var(--color-brand-900)]/15 dark:to-[var(--color-accent-900)]/10">
        <div className="flex items-center gap-3 min-w-0">
          <div className="flex items-center justify-center w-9 h-9 rounded-lg bg-[var(--color-brand-soft)] shrink-0">
            <Icon name="child_friendly" size="base" className="text-[var(--color-brand-500)]" />
          </div>
          <div className="min-w-0">
            <span className="text-sm font-medium text-[var(--color-text-primary)]">
              {childDnsEnabled ? 'DNS 儿童模式已开启' : 'DNS 儿童模式已关闭'}
            </span>
            <p className="text-xs text-[var(--color-text-tertiary)] mt-0.5">
              {childDnsEnabled
                ? `已启用白名单模式，仅 ${childDnsCount} 条白名单规则生效`
                : '开启后孩子设备仅能访问教育/学习类域名'}
            </p>
          </div>
        </div>
        <div className="flex items-center gap-2 shrink-0">
          <Toggle
            checked={childDnsEnabled}
            onChange={async (val) => {
              try {
                const res = await toggleChildrenMode(val)
                setChildDnsEnabled(res.enabled)
                showToast('success', res.enabled ? 'DNS 儿童模式已开启' : 'DNS 儿童模式已关闭')
                await fetchData()
              } catch { showToast('error', '切换失败') }
            }}
          />
          <a
            href="/firewall/dns"
            className="text-[10px] text-[var(--color-brand-500)] hover:underline whitespace-nowrap"
          >
            管理白名单
          </a>
        </div>
      </div>

      {/* ── 设备列表 ── */}
      {loading ? (
        <div className="flex flex-col items-center justify-center py-16 text-[var(--color-text-tertiary)] gap-3">
          <div className="w-8 h-8 rounded-full border-2 border-[var(--color-brand-300)] border-t-transparent animate-spin" />
          <span className="text-sm">正在加载设备信息…</span>
        </div>
      ) : devices.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-20 text-[var(--color-text-tertiary)] gap-4">
          <div className="flex items-center justify-center w-16 h-16 rounded-2xl bg-[var(--color-surface-2)]">
            <Icon name="child_care" size="xl" className="text-[var(--color-text-muted)]" />
          </div>
          <div className="text-center">
            <p className="text-sm font-medium text-[var(--color-text-secondary)]">还没有孩子设备</p>
            <p className="text-xs mt-1 max-w-xs">
              请先在 <a href="/members" className="text-[var(--color-brand-500)] hover:underline">用户档案</a> 中为孩子创建成员，然后将设备关联到该成员
            </p>
          </div>
        </div>
      ) : (
        <div className="grid gap-4 sm:grid-cols-1 lg:grid-cols-2 xl:grid-cols-3">
          {devices.map((d) => {
            const theme = cardTheme(d)
            return (
            <div key={d.mac} className={`relative overflow-hidden rounded-2xl border ${theme.border} ${theme.bg} transition-all duration-300 hover:shadow-sm`}>
              {/* 顶部状态条 */}
              <div className={`h-1 ${d.blocked ? 'bg-[var(--color-danger)]' : d.online ? 'bg-[var(--color-success)]' : 'bg-[var(--color-text-muted)]/30'}`} />

              <div className="p-4">
                {/* 头部 */}
                <div className="flex items-start justify-between mb-3">
                  <div className="flex items-center gap-2.5 min-w-0 flex-1">
                    <span className={`inline-block w-2 h-2 rounded-full shrink-0 ${theme.dot}`} title={d.online ? '在线' : '离线'} />
                    <div className="min-w-0">
                      <span className="block text-sm font-semibold text-[var(--color-text-primary)] truncate" title={d.name}>{d.name}</span>
                      {d.vendor && <span className="block text-[10px] text-[var(--color-text-tertiary)] truncate mt-0.5">{d.vendor}</span>}
                    </div>
                  </div>
                  <div className="shrink-0">
                    {d.blocked ? (
                      <span className="inline-flex items-center gap-1 text-[10px] font-semibold text-[var(--color-danger)] bg-[var(--color-danger-soft)] px-2 py-0.5 rounded-full">
                        <Icon name="block" size="xs" /> 已断网
                      </span>
                    ) : d.online ? (
                      <span className="inline-flex items-center gap-1 text-[10px] font-semibold text-[var(--color-success)] bg-[var(--color-success-soft)] px-2 py-0.5 rounded-full">
                        <Icon name="wifi" size="xs" /> 在线
                      </span>
                    ) : (
                      <span className="inline-flex items-center gap-1 text-[10px] font-medium text-[var(--color-text-tertiary)] bg-[var(--color-surface-2)] px-2 py-0.5 rounded-full">
                        <Icon name="wifi_off" size="xs" /> 离线
                      </span>
                    )}
                  </div>
                </div>

                {/* 信息区 */}
                <div className="space-y-1.5 mb-3 px-2.5 py-2 rounded-xl bg-[var(--color-surface-0)]/60 border border-[var(--color-border-subtle)]">
                  <div className="flex items-center gap-2 text-xs">
                    <span className="text-[var(--color-text-tertiary)] w-8 shrink-0">👤</span>
                    <span className="text-[var(--color-text-secondary)] font-medium">{d.memberName}</span>
                  </div>
                  {d.ip && (
                    <div className="flex items-center gap-2 text-xs">
                      <span className="text-[var(--color-text-tertiary)] w-8 shrink-0 font-mono text-[10px]">IP</span>
                      <span className="font-mono text-[var(--color-text-secondary)]">{d.ip}</span>
                    </div>
                  )}
                  <div className="flex items-center gap-2 text-xs">
                    <span className="text-[var(--color-text-tertiary)] w-8 shrink-0 font-mono text-[10px]">MAC</span>
                    <span className="font-mono text-[var(--color-text-secondary)] text-[11px]">{d.mac}</span>
                  </div>
                  {(d.dailyQuotaMinutes ?? 0) > 0 && (
                    <div className="flex items-center gap-2 text-xs">
                      <span className="text-[var(--color-text-tertiary)] w-8 shrink-0">⏱</span>
                      <div className="flex-1 flex items-center gap-1.5">
                        <div className="flex-1 h-1.5 rounded-full bg-[var(--color-surface-3)] overflow-hidden">
                          <div
                            className="h-full rounded-full transition-all"
                            style={{
                              width: `${Math.min(100, ((d.onlineTime ?? 0) / 60 / (d.dailyQuotaMinutes ?? 1)) * 100)}%`,
                              backgroundColor: ((d.onlineTime ?? 0) / 60 >= (d.dailyQuotaMinutes ?? 1))
                                ? 'var(--color-danger)'
                                : 'var(--color-brand-400)',
                            }}
                          />
                        </div>
                        <span className={`text-[10px] font-medium ${
                          ((d.onlineTime ?? 0) / 60 >= (d.dailyQuotaMinutes ?? 1))
                            ? 'text-[var(--color-danger)]'
                            : 'text-[var(--color-text-tertiary)]'
                        }`}>
                          {Math.round((d.onlineTime ?? 0) / 60)}/{d.dailyQuotaMinutes} 分钟
                        </span>
                      </div>
                    </div>
                  )}
                </div>

                {/* 定时状态 */}
                {d.hasSchedule && d.scheduleStart && d.scheduleEnd && (
                  <div className="mb-3 flex items-center gap-2 px-2.5 py-2 rounded-xl bg-[var(--color-info-soft)]/50 border border-[var(--color-info)]/15">
                    <Icon name="schedule" size="sm" className="text-[var(--color-info)] shrink-0" />
                    <div className="min-w-0">
                      <span className="text-xs font-medium text-[var(--color-info)]">
                        {d.scheduleStart} — {d.scheduleEnd}
                      </span>
                      <span className="text-[10px] text-[var(--color-text-tertiary)] ml-1">
                        {formatWeekDays(d.scheduleWeekDays ?? 127)}
                      </span>
                    </div>
                  </div>
                )}

                {/* 操作按钮 */}
                <div className="flex items-center gap-2">
                  <Button
                    variant={d.blocked ? 'primary' : 'danger'}
                    size="sm"
                    onClick={() => handleBlock(d)}
                    className="flex-1"
                    title={d.blocked ? '恢复上网' : '立即断网'}
                  >
                    <Icon name={d.blocked ? 'wifi' : 'wifi_off'} size="sm" className="mr-1" />
                    {d.blocked ? '恢复' : '断网'}
                  </Button>

                  <Button
                    variant="soft"
                    size="sm"
                    onClick={() => {
                      setScheduleDevice(d)
                      setScheduleStart(d.scheduleStart || '22:00')
                      setScheduleEnd(d.scheduleEnd || '07:00')
                      setShowScheduleModal(true)
                    }}
                    title={d.hasSchedule ? '修改定时' : '定时断网'}
                  >
                    <Icon name="schedule" size="sm" />
                  </Button>

                  {d.hasSchedule && (
                    <Button
                      variant="ghost"
                      size="sm"
                      onClick={() => handleRemoveSchedule(d)}
                      title="取消定时断网"
                    >
                      <Icon name="close" size="sm" />
                    </Button>
                  )}

                  {d.blocked && (
                    <Button
                      variant="soft"
                      size="sm"
                      onClick={() => { setRewardDevice(d); setRewardMinutes(30) }}
                      className="text-[var(--color-warning)]"
                      title="奖励上网时间"
                    >
                      <Icon name="star" size="sm" />
                    </Button>
                  )}
                </div>
              </div>
            </div>
          )})}
        </div>
      )}

      {/* ── 定时断网弹窗 ── */}
      <Modal
        open={showScheduleModal}
        onClose={() => { setShowScheduleModal(false); setScheduleDevice(null) }}
        title={scheduleDevice ? `定时断网 — ${scheduleDevice.name}` : '定时断网'}
      >
        <div className="space-y-5">
          {/* 说明 */}
          <div className="flex items-start gap-2.5 p-3 rounded-lg bg-[var(--color-surface-2)] text-xs text-[var(--color-text-secondary)]">
            <Icon name="info" size="sm" className="text-[var(--color-info)] mt-0.5 shrink-0" />
            <div>
              <p className="font-medium mb-1">工作原理</p>
              <p>后台每分钟检查一次，在设定时段内自动阻断设备网络（iptables MAC 级 DROP），时段外自动恢复。支持跨零点，无需手动操作。</p>
            </div>
          </div>

          {/* 预设快捷选择 */}
          <div>
            <label className="block text-xs font-medium text-[var(--color-text-tertiary)] mb-2 uppercase tracking-wider">快速预设</label>
            <div className="grid grid-cols-2 gap-2">
              {PRESET_SCHEDULES.map((p) => (
                <button
                  key={p.label}
                  onClick={() => { setScheduleStart(p.start); setScheduleEnd(p.end) }}
                  className={`text-left p-2.5 rounded-lg border text-xs transition-all
                    ${scheduleStart === p.start && scheduleEnd === p.end
                      ? 'border-[var(--color-brand-400)] bg-[color:var(--color-brand-50)]/70 dark:bg-[color:var(--color-brand-900)]/30'
                      : 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] hover:border-[var(--color-border-default)] hover:bg-[var(--color-surface-2)]'
                    }`}
                >
                  <div className="font-medium text-[var(--color-text-primary)]">{p.label}</div>
                  <div className="text-[var(--color-text-tertiary)] mt-0.5">{p.desc}</div>
                </button>
              ))}
            </div>
          </div>

          {/* 时间输入 */}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="block text-sm font-medium mb-2" title="开始阻断网络的时间">🌙 开始断网</label>
              <input
                type="time"
                className="w-full px-4 py-2.5 rounded-xl border-2 border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-base font-mono focus:border-[var(--color-brand-400)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/20 transition-all"
                value={scheduleStart}
                onChange={(e) => setScheduleStart(e.target.value)}
              />
            </div>
            <div>
              <label className="block text-sm font-medium mb-2" title="恢复网络的时间">☀️ 恢复上网</label>
              <input
                type="time"
                className="w-full px-4 py-2.5 rounded-xl border-2 border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-base font-mono focus:border-[var(--color-brand-400)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/20 transition-all"
                value={scheduleEnd}
                onChange={(e) => setScheduleEnd(e.target.value)}
              />
            </div>
          </div>

          {/* 星期选择 */}
          <div>
            <label className="block text-xs font-medium text-[var(--color-text-tertiary)] mb-2 uppercase tracking-wider">重复</label>
            <div className="flex gap-1.5">
              {WEEKDAY_LABELS.map((label, i) => {
                const bit = WEEKDAY_BITS[i]
                const active = (scheduleWeekDays & bit) !== 0
                return (
                  <button
                    key={label}
                    onClick={() => setScheduleWeekDays(scheduleWeekDays ^ bit)}
                    className={`w-9 h-9 rounded-lg text-xs font-medium transition-all ${
                      active
                        ? 'bg-[var(--color-brand-500)] text-white shadow-sm'
                        : 'bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)] hover:bg-[var(--color-surface-3)]'
                    }`}
                    title={`${active ? '取消' : '选择'}周${label}`}
                  >
                    {label}
                  </button>
                )
              })}
            </div>
            <div className="flex gap-2 mt-2">
              {[
                { label: '每天', bits: 127 },
                { label: '工作日', bits: 31 },
                { label: '周末', bits: 96 },
              ].map((preset) => (
                <button
                  key={preset.label}
                  onClick={() => setScheduleWeekDays(preset.bits)}
                  className={`px-2.5 py-1 rounded-md text-[10px] font-medium transition-all ${
                    scheduleWeekDays === preset.bits
                      ? 'bg-[var(--color-brand-100)] dark:bg-[var(--color-brand-900)]/40 text-[var(--color-brand-600)] dark:text-[var(--color-brand-400)]'
                      : 'bg-[var(--color-surface-2)] text-[var(--color-text-tertiary)] hover:bg-[var(--color-surface-3)]'
                  }`}
                >
                  {preset.label}
                </button>
              ))}
            </div>
          </div>

          {/* 可视化时间轴 */}
          {scheduleStart && scheduleEnd && (
            <div>
              <div className="flex items-center justify-between mb-1.5">
                <span className="text-xs text-[var(--color-text-tertiary)]">时间轴</span>
                {isOvernight && (
                  <span className="text-[10px] text-[var(--color-warning)] bg-[var(--color-warning-soft)] px-1.5 py-0.5 rounded">跨零点</span>
                )}
              </div>
              <div className="flex gap-0.5">
                {timeTicks.map((t) => (
                  <div
                    key={t.hour}
                    title={t.label}
                    className={`flex-1 h-6 rounded-sm transition-colors ${
                      t.active
                        ? 'bg-[color:var(--color-brand-400)]/70'
                        : 'bg-[var(--color-surface-3)]'
                    }`}
                  />
                ))}
              </div>
              <div className="flex justify-between mt-1">
                <span className="text-[10px] text-[var(--color-text-muted)]">0时</span>
                <span className="text-[10px] text-[var(--color-text-muted)]">6时</span>
                <span className="text-[10px] text-[var(--color-text-muted)]">12时</span>
                <span className="text-[10px] text-[var(--color-text-muted)]">18时</span>
                <span className="text-[10px] text-[var(--color-text-muted)]">24时</span>
              </div>
              <div className="flex items-center gap-2 mt-2">
                <span className="w-3 h-3 rounded-sm bg-[color:var(--color-brand-400)]/70 inline-block" />
                <span className="text-[10px] text-[var(--color-text-tertiary)]">断网时段（{scheduleStart} — {scheduleEnd}）</span>
              </div>
            </div>
          )}

          <div className="flex justify-between items-center pt-2 border-t border-[var(--color-border-subtle)]">
            <span className="text-xs text-[var(--color-text-tertiary)]">
              设备在断网时段内<strong className="text-[var(--color-danger)]">无法访问互联网</strong>
            </span>
            <div className="flex gap-2">
              <Button variant="ghost" onClick={() => { setShowScheduleModal(false); setScheduleDevice(null) }}>取消</Button>
              <Button variant="primary" onClick={handleSetSchedule}>保存定时</Button>
            </div>
          </div>
        </div>
      </Modal>

      {/* ── 奖励弹窗 ── */}
      <Modal
        open={rewardDevice != null}
        onClose={() => setRewardDevice(null)}
        title={rewardDevice ? `🎁 临时奖励 — ${rewardDevice.name}` : '临时奖励'}
      >
        <div className="space-y-5">
          <div className="flex items-start gap-2.5 p-3 rounded-lg bg-[var(--color-surface-2)] text-xs text-[var(--color-text-secondary)]">
            <Icon name="star" size="sm" className="text-[var(--color-warning)] mt-0.5 shrink-0" />
            <div>
              <p className="font-medium mb-1">奖励机制</p>
              <p>先立即恢复网络，指定时间后自动重新断网。适合作业完成、考试满分等激励场景。奖励期间不改变已有的定时断网设置。</p>
            </div>
          </div>

          <div>
            <label className="block text-sm font-medium mb-3">选择奖励时长</label>
            <div className="grid grid-cols-3 gap-2">
              {[
                { min: 15, label: '15 分钟', desc: '短暂休息', icon: '🍬' },
                { min: 30, label: '30 分钟', desc: '日常奖励', icon: '⭐' },
                { min: 60, label: '60 分钟', desc: '一小时', icon: '🎮' },
                { min: 90, label: '90 分钟', desc: '电影时间', icon: '🎬' },
                { min: 120, label: '120 分钟', desc: '大奖励', icon: '🏆' },
                { min: 180, label: '180 分钟', desc: '半天', icon: '🌟' },
              ].map(({ min, label, desc, icon }) => (
                <button
                  key={min}
                  onClick={() => setRewardMinutes(min)}
                  className={`flex flex-col items-center gap-1 p-3 rounded-xl border-2 text-center transition-all
                    ${rewardMinutes === min
                      ? 'border-[var(--color-brand-400)] bg-[color:var(--color-brand-50)]/70 dark:bg-[color:var(--color-brand-900)]/30 shadow-sm'
                      : 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] hover:border-[var(--color-border-default)] hover:bg-[var(--color-surface-2)]'
                    }`}
                >
                  <span className="text-xl">{icon}</span>
                  <span className="text-sm font-medium text-[var(--color-text-primary)]">{label}</span>
                  <span className="text-[10px] text-[var(--color-text-tertiary)]">{desc}</span>
                </button>
              ))}
            </div>
          </div>

          <div className="flex justify-between items-center pt-2 border-t border-[var(--color-border-subtle)]">
            <span className="text-xs text-[var(--color-text-tertiary)]">
              奖励 <strong className="text-[var(--color-success)]">{rewardMinutes} 分钟</strong>，到期自动恢复断网
            </span>
            <div className="flex gap-2">
              <Button variant="ghost" onClick={() => setRewardDevice(null)}>取消</Button>
              <Button variant="primary" onClick={handleReward}>确认奖励</Button>
            </div>
          </div>
        </div>
      </Modal>
    </div>
  )
}
