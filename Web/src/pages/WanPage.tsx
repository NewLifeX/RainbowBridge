import { useEffect, useState, useCallback } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import {
  getWanInterfaces,
  addWanInterface,
  updateWanInterface,
  deleteWanInterface,
  setLoadBalanceMode,
  triggerFailoverCheck,
  type WanInterface,
} from '@/lib/api'

const KIND_OPTIONS = [
  { value: '0', label: 'DHCP' },
  { value: '1', label: 'PPPoE' },
  { value: '2', label: '静态IP' },
]

const EMPTY_FORM = { name: '', kind: 0, ip: '', gateway: '', weight: 1, displayName: '' }

export function WanPage() {
  const [wans, setWans] = useState<WanInterface[]>([])
  const [loading, setLoading] = useState(true)
  const [showModal, setShowModal] = useState(false)
  const [editingId, setEditingId] = useState<number | null>(null)
  const [form, setForm] = useState(EMPTY_FORM)

  const fetchData = useCallback(async () => {
    setLoading(true)
    try { setWans(await getWanInterfaces()) } catch { /* 静默 */ }
    setLoading(false)
  }, [])

  useEffect(() => { fetchData() }, [fetchData])

  const openAdd = () => { setEditingId(null); setForm(EMPTY_FORM); setShowModal(true) }

  const openEdit = (w: WanInterface) => {
    setEditingId(w.id)
    setForm({ name: w.name, kind: w.kind, ip: w.ip, gateway: w.gateway, weight: w.weight, displayName: w.displayName || '' })
    setShowModal(true)
  }

  const handleSave = async () => {
    if (!form.name) { showToast('warning', '请输入接口名称'); return }
    try {
      if (editingId != null) {
        await updateWanInterface(editingId, form)
        showToast('success', '已更新')
      } else {
        await addWanInterface(form)
        showToast('success', '已添加')
      }
      setShowModal(false)
      await fetchData()
    } catch { showToast('error', '操作失败') }
  }

  const handleDelete = async (id: number) => {
    try { await deleteWanInterface(id); showToast('success', '已删除'); await fetchData() }
    catch { showToast('error', '删除失败') }
  }

  const toggleEnable = async (w: WanInterface) => {
    try { await updateWanInterface(w.id, { enable: !w.enable }); await fetchData() }
    catch { showToast('error', '操作失败') }
  }

  const columns: DataColumn<WanInterface>[] = [
    {
      key: 'name', label: '接口', sortable: true,
      render: (r) => (
        <div>
          <span className="font-medium">{r.displayName || r.name}</span>
          {r.displayName && <span className="text-[var(--color-text-tertiary)] ml-1.5 text-xs">{r.name}</span>}
        </div>
      ),
    },
    {
      key: 'kind', label: '类型', sortable: true,
      render: (r) => <Badge variant="primary">{KIND_OPTIONS[r.kind]?.label || `类型${r.kind}`}</Badge>,
    },
    { key: 'ip', label: 'IP', render: (r) => <span className="font-mono text-xs">{r.ip || '-'}</span> },
    { key: 'gateway', label: '网关', render: (r) => <span className="font-mono text-xs">{r.gateway || '-'}</span> },
    { key: 'weight', label: '权重' },
    {
      key: 'enable', label: '状态', sortable: true,
      render: (r) => (
        <button onClick={() => toggleEnable(r)} className="cursor-pointer">
          <Badge variant={r.enable ? 'success' : 'default'}>{r.enable ? '启用' : '禁用'}</Badge>
        </button>
      ),
    },
    {
      key: 'actions', label: '操作',
      render: (r) => (
        <div className="flex gap-1">
          <Button variant="ghost" size="sm" onClick={() => openEdit(r)}>编辑</Button>
          <Button variant="ghost" size="sm" onClick={() => handleDelete(r.id)}>删除</Button>
        </div>
      ),
    },
  ]

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">多 WAN 管理</h1>
        <Button variant="primary" size="sm" onClick={openAdd}>新增 WAN</Button>
      </div>

      <DataTable
        data={wans}
        columns={columns}
        rowKey={(r) => r.id}
        loading={loading}
        emptyText="暂无 WAN 口配置"
      />

      <Modal
        open={showModal}
        onClose={() => setShowModal(false)}
        title={editingId != null ? '编辑 WAN 接口' : '新增 WAN 接口'}
      >
        <div className="space-y-4">
          <div>
            <label className="block text-sm font-medium mb-1">接口名称</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.name}
              onChange={(e) => setForm({ ...form, name: e.target.value })}
              placeholder="eth0"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">显示名称（可选）</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.displayName}
              onChange={(e) => setForm({ ...form, displayName: e.target.value })}
              placeholder="主路由"
            />
          </div>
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
          <div>
            <label className="block text-sm font-medium mb-1">IP 地址</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.ip}
              onChange={(e) => setForm({ ...form, ip: e.target.value })}
              placeholder="192.168.1.1"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">网关</label>
            <input
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.gateway}
              onChange={(e) => setForm({ ...form, gateway: e.target.value })}
              placeholder="192.168.1.254"
            />
          </div>
          <div>
            <label className="block text-sm font-medium mb-1">权重</label>
            <input
              type="number"
              className="w-full px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
              value={form.weight}
              onChange={(e) => setForm({ ...form, weight: Number(e.target.value) })}
              min={1}
              max={100}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <Button variant="ghost" onClick={() => setShowModal(false)}>取消</Button>
            <Button variant="primary" onClick={handleSave}>保存</Button>
          </div>
        </div>
      </Modal>

      {/* 负载均衡配置面板 */}
      {wans.length >= 2 && (
        <div className="mt-6 glass-panel p-4">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">负载均衡</h2>
          <div className="flex flex-wrap gap-2">
            {['roundrobin', 'weight', 'srchash'].map(mode => (
              <Button key={mode} variant="ghost" size="sm" onClick={async () => {
                try { await setLoadBalanceMode(mode); showToast('success', `已切换至 ${mode} 模式`) }
                catch { showToast('error', '切换失败') }
              }}>
                {mode === 'roundrobin' ? '轮询' : mode === 'weight' ? '权重' : '源地址哈希'}
              </Button>
            ))}
            <Button variant="ghost" size="sm" onClick={async () => {
              try { await triggerFailoverCheck(); showToast('success', '故障检测已触发') }
              catch { showToast('error', '检测失败') }
            }}>
              故障检测
            </Button>
          </div>
        </div>
      )}
    </div>
  )
}
