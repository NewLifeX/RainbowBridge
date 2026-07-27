import { useEffect, useState, useCallback, useRef } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import {
  getFirewallRules,
  addFirewallRule,
  deleteFirewallRule,
  saveFirewallRules,
  scanFirewallRules,
  type FirewallRule,
  type FirewallScanResult,
} from '@/lib/api'

const KIND_OPTIONS = [
  { value: '0', label: '端口转发' },
  { value: '1', label: 'DMZ' },
  { value: '2', label: '自定义' },
]

const PROTOCOL_OPTIONS = [
  { value: 'TCP', label: 'TCP' },
  { value: 'UDP', label: 'UDP' },
  { value: 'TCP/UDP', label: 'TCP/UDP' },
  { value: 'ICMP', label: 'ICMP' },
]

const EMPTY_FORM = { kind: 0, protocol: 'TCP', extPort: 0, intIP: '', intPort: 0, enable: true, chain: 'FORWARD', action: 'ACCEPT', source: '0.0.0.0/0', description: '' }

const SCAN_TIMEOUT = 1000 // 毫秒

export function FirewallPage() {
  const [rules, setRules] = useState<FirewallRule[]>([])
  const [loading, setLoading] = useState(true)
  const [scanning, setScanning] = useState(false)
  const [showModal, setShowModal] = useState(false)
  const [form, setForm] = useState(EMPTY_FORM)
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

    // 启动异步扫描
    scanFirewallRules()
      .then((result: FirewallScanResult) => {
        if (cancelled) return
        // 扫描完成，延迟一小段时间（若 < 1000ms 则立即刷新）
        // 使用 requestAnimationFrame 确保 UI 更新流畅
        setTimeout(() => {
          if (!cancelled) {
            fetchData()
            setScanning(false)
            if (result.summary) {
              showToast('success', result.summary)
            }
          }
        }, 100)
      })
      .catch(() => {
        if (!cancelled) {
          setScanning(false)
        }
      })

    // 1000ms 超时标记：如果扫描超过 1 秒，先让用户看到已有数据
    const timeoutId = setTimeout(() => {
      if (!cancelled) {
        // 扫描还在进行中，不阻塞用户
        setScanning(false)
      }
    }, SCAN_TIMEOUT)

    return () => {
      cancelled = true
      clearTimeout(timeoutId)
    }
  }, [fetchData])

  const openAdd = () => { setForm(EMPTY_FORM); setShowModal(true) }

  const handleSave = async () => {
    if (!form.intIP) { showToast('warning', '请输入内网 IP'); return }
    if (!form.extPort) { showToast('warning', '请输入外部端口'); return }
    try {
      await addFirewallRule(form as FirewallRule)
      showToast('success', '规则已添加')
      setShowModal(false)
      await fetchData()
    } catch { showToast('error', '添加失败') }
  }

  const handleDelete = async (id: number) => {
    try { await deleteFirewallRule(id); showToast('success', '已删除'); await fetchData() }
    catch { showToast('error', '删除失败') }
  }

  const handleSaveAll = async () => {
    try { await saveFirewallRules(); showToast('success', '规则已持久化') }
    catch { showToast('error', '持久化失败') }
  }

  const handleScan = async () => {
    setScanning(true)
    try {
      const result = await scanFirewallRules()
      await fetchData()
      if (result.summary) {
        showToast('success', result.summary)
      }
    } catch {
      showToast('error', '扫描失败')
    }
    setScanning(false)
  }

  const columns: DataColumn<FirewallRule>[] = [
    {
      key: 'kind', label: '类型', sortable: true,
      render: (r) => <Badge variant="primary">{KIND_OPTIONS[r.kind]?.label || `类型${r.kind}`}</Badge>,
    },
    { key: 'chain', label: '链', render: (r) => r.chain ? <Badge variant="default">{r.chain}</Badge> : '—' },
    { key: 'action', label: '动作', render: (r) => {
      const variant = r.action === 'ACCEPT' ? 'success' : r.action === 'DROP' ? 'danger' : 'default'
      return <Badge variant={variant as 'success' | 'danger' | 'default'}>{r.action || '—'}</Badge>
    }},
    { key: 'protocol', label: '协议', sortable: true },
    { key: 'source', label: '来源', render: (r) => r.source ? <span className="font-mono text-xs">{r.source}</span> : '—' },
    { key: 'extPort', label: '外部端口', render: (r) => r.extPort > 0 ? r.extPort : '—' },
    { key: 'intIP', label: '内网 IP', render: (r) => r.intIP ? `${r.intIP}:${r.intPort}` : '—' },
    { key: 'enable', label: '状态', sortable: true,
      render: (r) => <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>,
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button>
      ),
    },
  ]

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center gap-3">
          <h1 className="text-lg font-bold text-[var(--color-text-primary)]">防火墙规则</h1>
          {scanning && (
            <Badge variant="warning">扫描系统中…</Badge>
          )}
        </div>
        <div className="flex gap-2">
          <Button variant="ghost" size="sm" onClick={handleScan} disabled={scanning}>
            {scanning ? '扫描中…' : '扫描系统'}
          </Button>
          <Button variant="soft" size="sm" onClick={handleSaveAll}>保存到系统</Button>
          <Button variant="primary" size="sm" onClick={openAdd}>新增规则</Button>
        </div>
      </div>
      <DataTable
        data={rules}
        columns={columns}
        rowKey={(r) => r.id}
        searchFields={['protocol', 'intIP', 'chain', 'action']}
        searchPlaceholder="搜索协议 / IP / 链…"
        loading={loading}
        emptyText="暂无规则，点击「扫描系统」从系统加载现有规则"
      />

      <Modal
        open={showModal}
        onClose={() => setShowModal(false)}
        title="新增防火墙规则"
      >
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1">类型</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={String(form.kind)}
              onChange={(e) => setForm({ ...form, kind: Number(e.target.value) })}
            >
              {KIND_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium mb-1">链</label>
              <select
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
                value={form.chain || 'FORWARD'}
                onChange={(e) => setForm({ ...form, chain: e.target.value })}
              >
                <option value="INPUT">INPUT</option>
                <option value="OUTPUT">OUTPUT</option>
                <option value="FORWARD">FORWARD</option>
                <option value="PREROUTING">PREROUTING</option>
                <option value="POSTROUTING">POSTROUTING</option>
              </select>
            </div>
            <div>
              <label className="block text-sm font-medium mb-1">动作</label>
              <select
                className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
                value={form.action || 'ACCEPT'}
                onChange={(e) => setForm({ ...form, action: e.target.value })}
              >
                <option value="ACCEPT">ACCEPT</option>
                <option value="DROP">DROP</option>
                <option value="REJECT">REJECT</option>
                <option value="DNAT">DNAT</option>
                <option value="SNAT">SNAT</option>
                <option value="MASQUERADE">MASQUERADE</option>
                <option value="LOG">LOG</option>
              </select>
            </div>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">来源 IP</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.source || ''}
              onChange={(e) => setForm({ ...form, source: e.target.value })}
              placeholder="0.0.0.0/0"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">协议</label>
            <select
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.protocol}
              onChange={(e) => setForm({ ...form, protocol: e.target.value })}
            >
              {PROTOCOL_OPTIONS.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">外部端口</label>
            <input
              type="number"
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.extPort || ''}
              onChange={(e) => setForm({ ...form, extPort: Number(e.target.value) })}
              placeholder="8080"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">内网 IP</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.intIP}
              onChange={(e) => setForm({ ...form, intIP: e.target.value })}
              placeholder="192.168.1.100"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">内网端口</label>
            <input
              type="number"
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.intPort || ''}
              onChange={(e) => setForm({ ...form, intPort: Number(e.target.value) })}
              placeholder="80"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">规则描述</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.description || ''}
              onChange={(e) => setForm({ ...form, description: e.target.value })}
              placeholder="如：允许 SSH 访问内网服务器"
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button variant="ghost" onClick={() => setShowModal(false)}>取消</Button>
            <Button variant="primary" onClick={handleSave}>添加</Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}
