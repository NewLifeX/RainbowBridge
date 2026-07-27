import { useEffect, useState, useCallback, useRef } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import { Icon } from '@/components/common/Icon'
import {
  getFirewallRules,
  addFirewallRule,
  deleteFirewallRule,
  saveFirewallRules,
  scanFirewallRules,
  type FirewallRule,
  type FirewallScanResult,
} from '@/lib/api'

// ── 选项常量 ──

const PROTOCOL_OPTIONS = [
  { value: 'TCP', label: 'TCP' },
  { value: 'UDP', label: 'UDP' },
  { value: 'TCP/UDP', label: 'TCP/UDP' },
]

// 端口转发表单默认值：预设正确的底层链和动作
const DNAT_FORM = { kind: 0, protocol: 'TCP', extPort: 0, intIp: '', intPort: 0, enable: true, chain: 'PREROUTING', action: 'DNAT', source: '0.0.0.0/0', description: '' }

// 过滤器表单默认值
const FILTER_FORM = { kind: 2, protocol: 'TCP', extPort: 0, intIp: '', intPort: 0, enable: true, chain: 'FORWARD', action: 'DROP', source: '', description: '' }

const SCAN_TIMEOUT = 1000

type TabKey = 'dnat' | 'filter' | 'all'

// ── 表格列：端口转发（组件内定义，便于访问 fetchData） ──

function useFirewallColumns(fetchData: () => Promise<void>) {
  const dnatColumns: DataColumn<FirewallRule>[] = [
    {
      key: 'description', label: '名称',
      render: (r) => r.description ? <span title={r.description} className="text-sm">{r.description}</span> : <span className="text-[var(--color-text-tertiary)]">未命名</span>,
    },
    {
      key: 'protocol', label: '协议', sortable: true,
      render: (r) => <Badge variant="default">{r.protocol}</Badge>,
    },
    {
      key: 'extPort', label: '外部端口',
      render: (r) => <span className="font-mono text-sm font-medium text-[var(--color-brand-500)]">{r.extPort || '—'}</span>,
    },
    {
      key: 'intIp', label: '内网地址',
      render: (r) => r.intIp ? <span className="font-mono text-sm">{r.intIp}{r.intPort > 0 ? `:${r.intPort}` : ''}</span> : <span className="text-[var(--color-text-tertiary)]">—</span>,
    },
    {
      key: 'enable', label: '状态', sortable: true,
      render: (r) => (
        <span title={r.enable ? '规则已启用' : '规则已禁用'}>
          <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>
        </span>
      ),
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <button
          onClick={async () => { try { await deleteFirewallRule(r.id); showToast('success', '已删除'); await fetchData() } catch { showToast('error', '删除失败') } }}
          className="inline-flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-danger)] hover:bg-[var(--color-surface-2)] transition-colors"
          title="删除此端口转发规则"
        >
          <Icon name="delete" size="sm" />
        </button>
      ),
    },
  ];

  const filterColumns: DataColumn<FirewallRule>[] = [
    {
      key: 'chain', label: '链',
      render: (r) => <Badge variant="info">{r.chain || '—'}</Badge>,
    },
    {
      key: 'action', label: '动作',
      render: (r) => {
        const v = r.action === 'ACCEPT' ? 'success' : r.action === 'DROP' ? 'danger' : r.action === 'REJECT' ? 'warning' : 'default'
        const t = { ACCEPT: '允许通过', DROP: '直接丢弃', REJECT: '拒绝并回复', DNAT: '目标地址转换', SNAT: '源地址转换', MASQUERADE: '地址伪装', LOG: '记录日志' }[r.action || ''] || r.action
        return <span title={t}><Badge variant={v as 'success' | 'danger' | 'warning' | 'default'}>{r.action || '—'}</Badge></span>
      },
    },
    { key: 'protocol', label: '协议', sortable: true },
    {
      key: 'source', label: '来源',
      render: (r) => r.source && r.source !== '0.0.0.0/0' ? <span className="font-mono text-xs">{r.source}</span> : <span className="text-[var(--color-text-tertiary)]">任意</span>,
    },
    {
      key: 'extPort', label: '端口',
      render: (r) => r.extPort > 0 ? <span className="font-mono text-sm">{r.extPort}</span> : '—',
    },
    {
      key: 'intIp', label: '目标',
      render: (r) => r.intIp ? <span className="font-mono text-sm">{r.intIp}{r.intPort > 0 ? `:${r.intPort}` : ''}</span> : '—',
    },
    {
      key: 'enable', label: '状态', sortable: true,
      render: (r) => (
        <span title={r.enable ? '规则已启用' : '规则已禁用'}>
          <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>
        </span>
      ),
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <button
          onClick={async () => { try { await deleteFirewallRule(r.id); showToast('success', '已删除'); await fetchData() } catch { showToast('error', '删除失败') } }}
          className="inline-flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-danger)] hover:bg-[var(--color-surface-2)] transition-colors"
          title="删除此规则"
        >
          <Icon name="delete" size="sm" />
        </button>
      ),
    },
  ];

  const allColumns: DataColumn<FirewallRule>[] = [
    {
      key: 'kind', label: '类型', sortable: true,
      render: (r) => <Badge variant="primary">{['端口转发', 'SNAT', '过滤'][r.kind] || `类型${r.kind}`}</Badge>,
    },
    {
      key: 'chain', label: '链',
      render: (r) => r.chain ? <span title="iptables 链"><Badge variant="default">{r.chain}</Badge></span> : '—',
    },
    {
      key: 'action', label: '动作',
      render: (r) => {
        const v = r.action === 'ACCEPT' ? 'success' : r.action === 'DROP' ? 'danger' : 'default'
        return <Badge variant={v as 'success' | 'danger' | 'default'}>{r.action || '—'}</Badge>
      },
    },
    { key: 'protocol', label: '协议', sortable: true },
    {
      key: 'source', label: '来源',
      render: (r) => r.source && r.source !== '0.0.0.0/0' ? <span className="font-mono text-xs">{r.source}</span> : <span className="text-[var(--color-text-tertiary)]">任意</span>,
    },
    {
      key: 'extPort', label: '外部端口',
      render: (r) => r.extPort > 0 ? <span className="font-mono text-sm">{r.extPort}</span> : '—',
    },
    {
      key: 'intIp', label: '内网地址',
      render: (r) => r.intIp ? <span className="font-mono text-sm">{r.intIp}{r.intPort > 0 ? `:${r.intPort}` : ''}</span> : '—',
    },
    {
      key: 'enable', label: '状态', sortable: true,
      render: (r) => (
        <span title={r.enable ? '启用' : '禁用'}>
          <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>
        </span>
      ),
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <button
          onClick={async () => { try { await deleteFirewallRule(r.id); showToast('success', '已删除'); await fetchData() } catch { showToast('error', '删除失败') } }}
          className="inline-flex items-center justify-center w-7 h-7 rounded-lg text-[var(--color-text-tertiary)] hover:text-[var(--color-danger)] hover:bg-[var(--color-surface-2)] transition-colors"
          title="删除此规则"
        >
          <Icon name="delete" size="sm" />
        </button>
      ),
    },
  ];

  return { dnatColumns, filterColumns, allColumns };
}

// ── 主组件 ──

export function FirewallPage() {
  const [rules, setRules] = useState<FirewallRule[]>([])
  const [loading, setLoading] = useState(true)
  const [scanning, setScanning] = useState(false)
  const [activeTab, setActiveTab] = useState<TabKey>('dnat')
  const [showDnatModal, setShowDnatModal] = useState(false)
  const [showFilterModal, setShowFilterModal] = useState(false)
  const [dnatForm, setDnatForm] = useState(DNAT_FORM)
  const [filterForm, setFilterForm] = useState(FILTER_FORM)
  const scanStartedRef = useRef(false)

  const fetchData = useCallback(async () => {
    setLoading(true)
    try { const resp = await getFirewallRules(); setRules(resp.data) } catch { /* 静默 */ }
    setLoading(false)
  }, [])

  // 页面加载：立即显示 DB 缓存 + 后台异步扫描系统
  useEffect(() => {
    fetchData()
    if (scanStartedRef.current) return
    scanStartedRef.current = true

    let cancelled = false
    setScanning(true)

    scanFirewallRules()
      .then((result: FirewallScanResult) => {
        if (cancelled) return
        setTimeout(() => {
          if (!cancelled) {
            fetchData()
            setScanning(false)
            if (result.summary) showToast('success', result.summary)
          }
        }, 100)
      })
      .catch(() => { if (!cancelled) setScanning(false) })

    const timeoutId = setTimeout(() => { if (!cancelled) setScanning(false) }, SCAN_TIMEOUT)

    return () => { cancelled = true; clearTimeout(timeoutId) }
  }, [fetchData])

  // ── 操作函数 ──

  const handleScan = async () => {
    setScanning(true)
    try { const result = await scanFirewallRules(); await fetchData(); if (result.summary) showToast('success', result.summary) }
    catch { showToast('error', '扫描失败') }
    setScanning(false)
  }

  const handleSaveAll = async () => {
    try { await saveFirewallRules(); showToast('success', '规则已永久保存到系统') }
    catch { showToast('error', '保存失败') }
  }

  const addDnat = async () => {
    if (!dnatForm.intIp.trim()) { showToast('warning', '请输入内网 IP 地址'); return }
    if (!dnatForm.extPort || dnatForm.extPort <= 0) { showToast('warning', '请输入有效的外部端口号（1-65535）'); return }
    if (!dnatForm.intPort || dnatForm.intPort <= 0) { showToast('warning', '请输入有效的内网端口号（1-65535）'); return }
    try {
      await addFirewallRule(dnatForm as FirewallRule)
      showToast('success', '端口转发规则已添加')
      setShowDnatModal(false)
      setDnatForm(DNAT_FORM)
      await fetchData()
    } catch { showToast('error', '添加失败') }
  }

  const addFilter = async () => {
    if (!filterForm.description.trim()) { showToast('warning', '请输入规则描述'); return }
    try {
      await addFirewallRule(filterForm as FirewallRule)
      showToast('success', '访问规则已添加')
      setShowFilterModal(false)
      setFilterForm(FILTER_FORM)
      await fetchData()
    } catch { showToast('error', '添加失败') }
  }

  // ── 按 Tab 过滤数据 ──

  const dnatRules = rules.filter(r => r.kind === 0) // DNAT
  const filterRules = rules.filter(r => r.kind === 1 || r.kind === 2) // SNAT + Filter
  const activeRules = activeTab === 'dnat' ? dnatRules : activeTab === 'filter' ? filterRules : rules

  // ── 列定义（组件内，可访问 fetchData） ──

  const { dnatColumns, filterColumns, allColumns } = useFirewallColumns(fetchData)
  const activeColumns = activeTab === 'dnat' ? dnatColumns : activeTab === 'filter' ? filterColumns : allColumns
  const searchFields = activeTab === 'dnat' ? ['description', 'intIp', 'protocol'] : ['protocol', 'intIp', 'chain', 'action', 'source']
  const searchPlaceholder = activeTab === 'dnat' ? '搜索名称 / 内网 IP / 协议…' : '搜索协议 / IP / 链 / 动作…'
  const emptyText = activeTab === 'dnat'
    ? '暂无端口转发规则，点击「新增端口转发」开始配置'
    : activeTab === 'filter'
      ? '暂无访问规则，点击「新增规则」添加过滤或 SNAT 规则'
      : '暂无规则，点击「扫描系统」从系统加载现有规则'

  // ── Tab 计数 ──

  const dnatCount = dnatRules.length
  const filterCount = filterRules.length
  const allCount = rules.length

  return (
    <div>
      {/* ── 标题栏 ── */}
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <h1 className="text-lg font-bold text-[var(--color-text-primary)]">防火墙</h1>
          {scanning && <Badge variant="warning">扫描系统中…</Badge>}
        </div>
        <div className="flex gap-2">
          <Button variant="ghost" size="sm" onClick={handleScan} disabled={scanning} title="从系统 iptables/nftables 扫描当前生效的防火墙规则并导入数据库">
            {scanning ? '扫描中…' : '扫描系统'}
          </Button>
          <Button variant="soft" size="sm" onClick={handleSaveAll} title="将数据库中的所有规则写入系统并持久化（iptables-save）">
            <Icon name="save" size="sm" className="mr-1" />
            保存到系统
          </Button>
          {activeTab === 'dnat' ? (
            <Button variant="primary" size="sm" onClick={() => setShowDnatModal(true)} title="添加端口转发规则，将外网端口映射到内网设备">
              <Icon name="add" size="sm" className="mr-1" />
              新增端口转发
            </Button>
          ) : (
            <Button variant="primary" size="sm" onClick={() => setShowFilterModal(true)} title="添加自定义访问规则">
              <Icon name="add" size="sm" className="mr-1" />
              新增规则
            </Button>
          )}
        </div>
      </div>

      {/* ── Tab 切换栏 ── */}
      <div className="flex items-center gap-1 mb-4">
        {([
          { key: 'dnat' as TabKey, label: '端口转发', icon: 'swap_horiz', desc: '外网端口映射到内网设备', count: dnatCount },
          { key: 'filter' as TabKey, label: '访问规则', icon: 'filter_alt', desc: '过滤/SNAT 规则', count: filterCount },
          { key: 'all' as TabKey, label: '全部规则', icon: 'list', desc: '所有防火墙规则', count: allCount },
        ]).map((tab) => (
          <button
            key={tab.key}
            onClick={() => setActiveTab(tab.key)}
            title={`${tab.label}：${tab.desc}`}
            className={`relative inline-flex items-center gap-1.5 px-3 py-1.5 text-sm font-medium rounded-lg transition-colors
              ${activeTab === tab.key
                ? 'text-[color:var(--color-brand-600)] dark:text-[color:var(--color-brand-400)] bg-[color:var(--color-brand-50)]/70 dark:bg-[color:var(--color-brand-900)]/30'
                : 'text-[var(--color-text-tertiary)] hover:text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]'}
            `}
          >
            <Icon name={tab.icon} size="sm" />
            {tab.label}
            <span className={`ml-0.5 text-xs ${activeTab === tab.key ? 'opacity-80' : 'opacity-50'}`}>({tab.count})</span>
          </button>
        ))}
      </div>

      {/* ── 数据表格 ── */}
      <DataTable
        data={activeRules}
        columns={activeColumns}
        rowKey={(r) => r.id}
        searchFields={searchFields}
        searchPlaceholder={searchPlaceholder}
        loading={loading}
        emptyText={emptyText}
      />

      {/* ── 端口转发新增弹窗 ── */}
      <Modal open={showDnatModal} onClose={() => { setShowDnatModal(false); setDnatForm(DNAT_FORM) }} title="新增端口转发">
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1" title="给这条规则起个好记的名字，如「RDP 远程桌面」">名称</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={dnatForm.description}
              onChange={(e) => setDnatForm({ ...dnatForm, description: e.target.value })}
              placeholder="如：RDP 远程桌面"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1" title="选择转发协议，常用 TCP">协议</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={dnatForm.protocol}
              onChange={(e) => setDnatForm({ ...dnatForm, protocol: e.target.value })}
            >
              {PROTOCOL_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium mb-1" title="公网访问端口，如 33890">外部端口</label>
              <input
                type="number" min="1" max="65535"
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
                value={dnatForm.extPort || ''}
                onChange={(e) => setDnatForm({ ...dnatForm, extPort: Number(e.target.value) })}
                placeholder="33890"
              />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1" title="内网设备端口，如 3389">内网端口</label>
              <input
                type="number" min="1" max="65535"
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
                value={dnatForm.intPort || ''}
                onChange={(e) => setDnatForm({ ...dnatForm, intPort: Number(e.target.value) })}
                placeholder="3389"
              />
            </div>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1" title="转发目标内网 IP 地址，如 10.0.0.3">内网 IP</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
              value={dnatForm.intIp}
              onChange={(e) => setDnatForm({ ...dnatForm, intIp: e.target.value })}
              placeholder="10.0.0.3"
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button variant="ghost" onClick={() => { setShowDnatModal(false); setDnatForm(DNAT_FORM) }}>取消</Button>
            <Button variant="primary" onClick={addDnat}>添加端口转发</Button>
          </div>
        </div>
      </Modal>

      {/* ── 访问规则新增弹窗 ── */}
      <Modal open={showFilterModal} onClose={() => { setShowFilterModal(false); setFilterForm(FILTER_FORM) }} title="新增访问规则">
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1" title="描述这条规则的作用">描述</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={filterForm.description}
              onChange={(e) => setFilterForm({ ...filterForm, description: e.target.value })}
              placeholder="如：封禁某IP访问内网"
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium mb-1" title="iptables 链：FORWARD=转发, INPUT=入站, OUTPUT=出站">链</label>
              <select
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
                value={filterForm.chain}
                onChange={(e) => setFilterForm({ ...filterForm, chain: e.target.value })}
              >
                <option value="INPUT">INPUT（入站）</option>
                <option value="OUTPUT">OUTPUT（出站）</option>
                <option value="FORWARD">FORWARD（转发）</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium mb-1" title="ACCEPT=允许, DROP=丢弃, REJECT=拒绝并通知">动作</label>
              <select
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
                value={filterForm.action}
                onChange={(e) => setFilterForm({ ...filterForm, action: e.target.value })}
              >
                <option value="ACCEPT">ACCEPT（允许）</option>
                <option value="DROP">DROP（丢弃）</option>
                <option value="REJECT">REJECT（拒绝）</option>
              </select>
            </div>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium mb-1" title="来源 IP 或网段，如 192.168.1.100 或 10.0.0.0/24">来源 IP</label>
              <input
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
                value={filterForm.source}
                onChange={(e) => setFilterForm({ ...filterForm, source: e.target.value })}
                placeholder="留空=任意来源"
              />
            </div>
            <div>
              <label className="block text-sm font-medium mb-1" title="目标端口号（可选）">端口</label>
              <input
                type="number" min="0" max="65535"
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
                value={filterForm.extPort || ''}
                onChange={(e) => setFilterForm({ ...filterForm, extPort: Number(e.target.value) })}
                placeholder="0=不限制端口"
              />
            </div>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1" title="协议：TCP/UDP/两者">协议</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={filterForm.protocol}
              onChange={(e) => setFilterForm({ ...filterForm, protocol: e.target.value })}
            >
              {PROTOCOL_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1" title="目标内网 IP 地址（可选）">内网 IP</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm font-mono"
              value={filterForm.intIp}
              onChange={(e) => setFilterForm({ ...filterForm, intIp: e.target.value })}
              placeholder="留空=任意目标"
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button variant="ghost" onClick={() => { setShowFilterModal(false); setFilterForm(FILTER_FORM) }}>取消</Button>
            <Button variant="primary" onClick={addFilter}>添加规则</Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}

