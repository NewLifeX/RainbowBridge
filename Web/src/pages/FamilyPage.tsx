import { useEffect, useState, useCallback, useMemo } from 'react'
import { Button, Badge } from '@/components/atoms'
import { Icon } from '@/components/common/Icon'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import { formatRelativeTime } from '@/lib/utils'
import {
  getMembers,
  getDevices,
  blockDevice,
  unblockDevice,
  setFamilySchedule,
  getFamilySchedule,
  removeFamilySchedule,
  familyReward,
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
  lastOnline?: string
}

// ── 组件 ──

export function FamilyPage() {
  const [devices, setDevices] = useState<ChildDevice[]>([])
  const [loading, setLoading] = useState(true)
  const [showScheduleModal, setShowScheduleModal] = useState(false)
  const [scheduleDevice, setScheduleDevice] = useState<ChildDevice | null>(null)
  const [scheduleStart, setScheduleStart] = useState('22:00')
  const [scheduleEnd, setScheduleEnd] = useState('07:00')
  const [rewardDevice, setRewardDevice] = useState<ChildDevice | null>(null)
  const [rewardMinutes, setRewardMinutes] = useState(30)

  // 加载孩子设备
  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      // 获取所有成员，筛选孩子
      const [membersResp, devicesResp] = await Promise.all([
        getMembers(),
        getDevices(1, 500),
      ])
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
          try {
            const s = await getFamilySchedule(d.mac)
            hasSchedule = s.hasSchedule
            scheduleStart = s.start
            scheduleEnd = s.end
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
            lastOnline: d.lastOnline,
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
      await setFamilySchedule(scheduleDevice.mac, schedule)
      showToast('success', `已为 ${scheduleDevice.name} 设置定时断网 ${schedule}`)
      setShowScheduleModal(false)
      setScheduleDevice(null)
      await fetchData()
    } catch { showToast('error', '设置失败') }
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

  return (
    <div>
      {/* ── 标题 ── */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <h1 className="text-lg font-bold text-[var(--color-text-primary)]">家庭管控</h1>
          <span className="text-xs text-[var(--color-text-tertiary)]">管理孩子设备的上网时间与权限</span>
        </div>
      </div>

      {/* ── 说明卡片 ── */}
      <div className="mb-4 p-4 rounded-xl border border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]">
        <div className="flex items-start gap-3">
          <Icon name="lightbulb" size="lg" className="text-[var(--color-warning)] mt-0.5 shrink-0" />
          <div className="text-sm text-[var(--color-text-secondary)] space-y-1">
            <p><strong>家庭管控</strong>通过防火墙+DHCP双重机制管控孩子设备的上网行为：</p>
            <ul className="list-disc list-inside text-xs space-y-0.5 ml-1 text-[var(--color-text-tertiary)]">
              <li><strong>立即断网</strong>：通过 iptables MAC 级阻断，设备即时无法上网</li>
              <li><strong>定时断网</strong>：设置每日断网时间段（如 22:00-07:00），自动启停</li>
              <li><strong>临时奖励</strong>：先恢复网络，指定时间后自动重新断网</li>
              <li>孩子的设备需先在<strong>用户档案</strong>中标记角色为「孩子」并关联设备</li>
            </ul>
          </div>
        </div>
      </div>

      {/* ── 设备列表 ── */}
      {loading ? (
        <div className="flex items-center justify-center h-40 text-[var(--color-text-tertiary)] text-sm">加载中…</div>
      ) : devices.length === 0 ? (
        <div className="flex flex-col items-center justify-center h-40 text-[var(--color-text-tertiary)] text-sm gap-2">
          <Icon name="child_care" size="xl" className="text-[var(--color-text-muted)]" />
          <p>暂无孩子设备</p>
          <p className="text-xs">请先在「用户档案」中为孩子创建成员并关联设备</p>
        </div>
      ) : (
        <div className="grid gap-3 sm:grid-cols-1 lg:grid-cols-2 xl:grid-cols-3">
          {devices.map((d) => (
            <div key={d.mac} className={`
              p-4 rounded-xl border transition-colors
              ${d.blocked
                ? 'border-[var(--color-danger)]/30 bg-[color-mix(in_srgb,var(--color-danger)_5%,transparent)]'
                : d.online
                  ? 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]'
                  : 'border-[var(--color-border-subtle)] bg-[var(--color-surface-1)] opacity-70'
              }
            `}>
              {/* 头部 */}
              <div className="flex items-center justify-between mb-3">
                <div className="flex items-center gap-2 min-w-0">
                  <Icon name={d.online ? 'wifi' : 'wifi_off'} size="sm" className={d.online ? 'text-[var(--color-success)]' : 'text-[var(--color-text-muted)]'} />
                  <span className="text-sm font-medium text-[var(--color-text-primary)] truncate" title={d.name}>{d.name}</span>
                </div>
                <div className="flex items-center gap-1.5 shrink-0">
                  {d.blocked ? (
                    <span title="设备已被拉黑，无法上网"><Badge variant="danger">已断网</Badge></span>
                  ) : d.online ? (
                    <Badge variant="success">在线</Badge>
                  ) : (
                    <span title={d.lastOnline ? `最后在线: ${formatRelativeTime(d.lastOnline)}` : '未曾在线'}><Badge variant="default">离线</Badge></span>
                  )}
                </div>
              </div>

              {/* 信息 */}
              <div className="space-y-1 mb-3 text-xs text-[var(--color-text-tertiary)]">
                <div className="flex justify-between">
                  <span>用户</span>
                  <span className="text-[var(--color-text-secondary)]">{d.memberName}</span>
                </div>
                {d.ip && (
                  <div className="flex justify-between">
                    <span>IP</span>
                    <span className="font-mono text-[var(--color-text-secondary)]">{d.ip}</span>
                  </div>
                )}
                <div className="flex justify-between">
                  <span>MAC</span>
                  <span className="font-mono text-[var(--color-text-secondary)]">{d.mac}</span>
                </div>
                {d.vendor && (
                  <div className="flex justify-between">
                    <span>厂商</span>
                    <span className="truncate max-w-[140px]">{d.vendor}</span>
                  </div>
                )}
              </div>

              {/* 定时断网状态 */}
              {d.hasSchedule && d.scheduleStart && d.scheduleEnd && (
                <div className="mb-3 px-2 py-1.5 rounded-lg bg-[var(--color-surface-2)] text-xs flex items-center gap-1.5">
                  <Icon name="schedule" size="xs" className="text-[var(--color-info)]" />
                  <span className="text-[var(--color-text-secondary)]">定时断网 {d.scheduleStart} - {d.scheduleEnd}</span>
                </div>
              )}

              {/* 操作按钮 */}
              <div className="flex items-center gap-1.5 flex-wrap">
                <Button
                  variant={d.blocked ? 'primary' : 'danger'}
                  size="sm"
                  onClick={() => handleBlock(d)}
                  title={d.blocked ? '恢复该设备上网' : '立即阻断该设备上网'}
                >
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
                  title={d.hasSchedule ? '修改定时断网时间段' : '设置每天自动断网的时间段'}
                >
                  {d.hasSchedule ? '修改时段' : '定时'}
                </Button>

                {d.hasSchedule && (
                  <Button
                    variant="ghost"
                    size="sm"
                    onClick={() => handleRemoveSchedule(d)}
                    title="取消定时断网"
                  >
                    取消定时
                  </Button>
                )}

                {d.blocked && (
                  <Button
                    variant="primary"
                    size="sm"
                    onClick={() => { setRewardDevice(d); setRewardMinutes(30) }}
                    title="临时奖励：恢复上网一段时间后自动重新断网"
                  >
                    奖励
                  </Button>
                )}
              </div>
            </div>
          ))}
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
