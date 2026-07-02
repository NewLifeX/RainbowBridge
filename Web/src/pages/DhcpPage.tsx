import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import {
  getDhcpPools, getDhcpBindings, addDhcpBinding, deleteDhcpBinding,
  type DhcpPool, type DhcpBinding,
} from '@/lib/api'

export function DhcpPage() {
  const [pools, setPools] = useState<DhcpPool[]>([])
  const [bindings, setBindings] = useState<DhcpBinding[]>([])
  const [loading, setLoading] = useState(true)
  const [showAdd, setShowAdd] = useState(false)
  const [form, setForm] = useState({ mac: '', ip: '', hostName: '' })

  const fetchData = async () => {
    try {
      const [p, b] = await Promise.all([getDhcpPools(), getDhcpBindings()])
      setPools(p)
      setBindings(b)
    } catch { /* 静默 */ }
    setLoading(false)
  }

  useEffect(() => { fetchData() }, [])

  const handleAdd = async () => {
    if (!form.mac || !form.ip) { showToast('warning', 'MAC 和 IP 为必填'); return }
    try { await addDhcpBinding(form); showToast('success', '静态绑定已添加'); setShowAdd(false); setForm({ mac: '', ip: '', hostName: '' }); await fetchData() }
    catch { showToast('error', '添加失败') }
  }

  const handleDelete = async (id: number) => {
    try { await deleteDhcpBinding(id); showToast('success', '已删除'); await fetchData() }
    catch { showToast('error', '删除失败') }
  }

  if (loading) return <div className="p-6 text-[var(--color-text-tertiary)]">加载中…</div>

  return (
    <div className="p-6 max-w-5xl">
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">DHCP 管理</h1>

      {/* 地址池 */}
      <div className="glass-panel p-5 mb-6">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">地址池</h2>
        {pools.length === 0 ? (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-4">暂无地址池配置</p>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
            {pools.map((p) => (
              <div key={p.id} className="p-3 rounded-lg border border-[var(--color-border-subtle)] bg-[var(--color-surface-1)]">
                <div className="flex items-center justify-between mb-2">
                  <span className="text-sm font-medium text-[var(--color-text-primary)]">{p.interfaceName}</span>
                  <Badge variant={p.enable ? 'success' : 'default'}>{p.enable ? '启用' : '禁用'}</Badge>
                </div>
                <p className="text-xs text-[var(--color-text-tertiary)]">范围：{p.startIp} – {p.endIp}</p>
                <p className="text-xs text-[var(--color-text-tertiary)]">网关：{p.gateway}</p>
                {p.dns && <p className="text-xs text-[var(--color-text-tertiary)]">DNS：{p.dns}</p>}
              </div>
            ))}
          </div>
        )}
      </div>

      {/* 静态绑定 */}
      <div className="glass-panel p-5">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-sm font-semibold text-[var(--color-text-primary)]">静态绑定</h2>
          <Button size="sm" variant="soft" onClick={() => setShowAdd(true)}>添加绑定</Button>
        </div>

        {bindings.length === 0 ? (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-8">暂无静态绑定</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-[var(--color-border-subtle)] text-[var(--color-text-secondary)]">
                  <th className="text-left py-2 px-3 font-medium">MAC 地址</th>
                  <th className="text-left py-2 px-3 font-medium">IP 地址</th>
                  <th className="text-left py-2 px-3 font-medium">主机名</th>
                  <th className="text-left py-2 px-3 font-medium">状态</th>
                  <th className="text-right py-2 px-3 font-medium">操作</th>
                </tr>
              </thead>
              <tbody>
                {bindings.map((b) => (
                  <tr key={b.id} className="border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)]">
                    <td className="py-2 px-3 font-mono text-xs text-[var(--color-text-primary)]">{b.mac}</td>
                    <td className="py-2 px-3 text-[var(--color-text-secondary)]">{b.ip}</td>
                    <td className="py-2 px-3 text-[var(--color-text-secondary)]">{b.hostName || '-'}</td>
                    <td className="py-2 px-3">
                      <Badge variant={b.enable ? 'success' : 'default'}>{b.enable ? '启用' : '禁用'}</Badge>
                    </td>
                    <td className="py-2 px-3 text-right">
                      <Button variant="ghost" size="sm" onClick={() => handleDelete(b.id)}>删除</Button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      <Modal open={showAdd} onClose={() => setShowAdd(false)} maxWidth="max-w-sm">
        <div className="p-6">
          <h3 className="text-sm font-semibold mb-4 text-[var(--color-text-primary)]">添加静态绑定</h3>
          <div className="space-y-3">
            <label className="block">
              <span className="text-xs text-[var(--color-text-secondary)]">MAC 地址 *</span>
              <input value={form.mac} onChange={(e) => setForm(f => ({ ...f, mac: e.target.value }))} placeholder="AA:BB:CC:DD:EE:FF"
                className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40" />
            </label>
            <label className="block">
              <span className="text-xs text-[var(--color-text-secondary)]">IP 地址 *</span>
              <input value={form.ip} onChange={(e) => setForm(f => ({ ...f, ip: e.target.value }))} placeholder="192.168.1.100"
                className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40" />
            </label>
            <label className="block">
              <span className="text-xs text-[var(--color-text-secondary)]">主机名</span>
              <input value={form.hostName} onChange={(e) => setForm(f => ({ ...f, hostName: e.target.value }))} placeholder="可选"
                className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40" />
            </label>
          </div>
          <div className="flex justify-end gap-2 mt-4">
            <Button variant="secondary" size="sm" onClick={() => setShowAdd(false)}>取消</Button>
            <Button variant="primary" size="sm" onClick={handleAdd}>确定</Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}
