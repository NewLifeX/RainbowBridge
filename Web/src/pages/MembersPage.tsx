import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { Modal } from '@/components/common/Modal'
import { showToast } from '@/stores/toastStore'
import { getMembers, addMember, updateMember, deleteMember, type Member } from '@/lib/api'

const ROLE_LABELS: Record<string, string> = { Parent: '家长', Child: '孩子', Guest: '访客' }

export function MembersPage() {
  const [members, setMembers] = useState<Member[]>([])
  const [loading, setLoading] = useState(true)
  const [showAdd, setShowAdd] = useState(false)
  const [editing, setEditing] = useState<Member | null>(null)
  const [form, setForm] = useState({ name: '', displayName: '', mobile: '', role: 'Child', monthlyQuota: 0 })

  const fetchData = async () => {
    try { setMembers(await getMembers()) } catch { /* 静默 */ }
    setLoading(false)
  }

  useEffect(() => { fetchData() }, [])

  const resetForm = () => setForm({ name: '', displayName: '', mobile: '', role: 'Child', monthlyQuota: 0 })

  const handleAdd = async () => {
    if (!form.name) { showToast('warning', '姓名为必填'); return }
    try { await addMember(form); showToast('success', '成员已添加'); setShowAdd(false); resetForm(); await fetchData() }
    catch { showToast('error', '添加失败') }
  }

  const handleEdit = (m: Member) => {
    setEditing(m)
    setForm({
      name: m.name, displayName: m.displayName || '', mobile: m.mobile || '',
      role: m.role || 'Child', monthlyQuota: m.monthlyQuota || 0,
    })
  }

  const handleSaveEdit = async () => {
    if (!editing) return
    try { await updateMember(editing.id, form); showToast('success', '已更新'); setEditing(null); resetForm(); await fetchData() }
    catch { showToast('error', '更新失败') }
  }

  const handleDelete = async (id: number) => {
    try { await deleteMember(id); showToast('success', '已删除'); await fetchData() }
    catch { showToast('error', '删除失败') }
  }

  const handleToggle = async (m: Member) => {
    try { await updateMember(m.id, { name: m.name, displayName: m.displayName, role: m.role, monthlyQuota: m.monthlyQuota }); await fetchData() }
    catch { showToast('error', '操作失败') }
  }

  if (loading) return <div className="p-6 text-[var(--color-text-tertiary)]">加载中…</div>

  const roleBadgeVariant = (role: string) => {
    if (role === 'Parent') return 'primary' as const
    if (role === 'Child') return 'info' as const
    return 'default' as const
  }

  const quotaText = (bytes: number) => {
    if (bytes === 0) return '不限'
    if (bytes >= 1e9) return `${(bytes / 1e9).toFixed(0)} GB`
    if (bytes >= 1e6) return `${(bytes / 1e6).toFixed(0)} MB`
    return `${bytes} B`
  }

  return (
    <div className="p-6 max-w-5xl">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">用户管理</h1>
        <Button size="sm" variant="primary" onClick={() => { resetForm(); setShowAdd(true) }}>添加成员</Button>
      </div>

      <div className="glass-panel p-5">
        {members.length === 0 ? (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-12">暂无家庭成员，点击"添加成员"开始</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-sm">
              <thead>
                <tr className="border-b border-[var(--color-border-subtle)] text-[var(--color-text-secondary)]">
                  <th className="text-left py-2 px-3 font-medium">姓名</th>
                  <th className="text-left py-2 px-3 font-medium">显示名</th>
                  <th className="text-left py-2 px-3 font-medium">手机号</th>
                  <th className="text-left py-2 px-3 font-medium">角色</th>
                  <th className="text-left py-2 px-3 font-medium">流量配额</th>
                  <th className="text-left py-2 px-3 font-medium">状态</th>
                  <th className="text-right py-2 px-3 font-medium">操作</th>
                </tr>
              </thead>
              <tbody>
                {members.map((m) => (
                  <tr key={m.id} className="border-b border-[var(--color-border-subtle)] hover:bg-[var(--color-surface-1)]">
                    <td className="py-2 px-3 font-medium text-[var(--color-text-primary)]">{m.name}</td>
                    <td className="py-2 px-3 text-[var(--color-text-secondary)]">{m.displayName || '-'}</td>
                    <td className="py-2 px-3 text-[var(--color-text-secondary)]">{m.mobile || '-'}</td>
                    <td className="py-2 px-3"><Badge variant={roleBadgeVariant(m.role)}>{ROLE_LABELS[m.role] || m.role}</Badge></td>
                    <td className="py-2 px-3 text-[var(--color-text-secondary)]">{quotaText(m.monthlyQuota)}</td>
                    <td className="py-2 px-3">
                      <Badge variant={m.enable ? 'success' : 'default'}>{m.enable ? '启用' : '禁用'}</Badge>
                    </td>
                    <td className="py-2 px-3 text-right space-x-1">
                      <Button variant="ghost" size="sm" onClick={() => handleEdit(m)}>编辑</Button>
                      <Button variant="ghost" size="sm" onClick={() => handleToggle(m)}>{m.enable ? '禁用' : '启用'}</Button>
                      <Button variant="ghost" size="sm" onClick={() => handleDelete(m.id)}>删除</Button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* 添加/编辑弹窗 */}
      <Modal open={showAdd || !!editing} onClose={() => { setShowAdd(false); setEditing(null) }} maxWidth="max-w-sm">
        <div className="p-6">
          <h3 className="text-sm font-semibold mb-4 text-[var(--color-text-primary)]">{editing ? '编辑成员' : '添加成员'}</h3>
          <div className="space-y-3">
            <InputField label="姓名 *" value={form.name} onChange={(v) => setForm(f => ({ ...f, name: v }))} placeholder="张三" />
            <InputField label="显示名" value={form.displayName} onChange={(v) => setForm(f => ({ ...f, displayName: v }))} placeholder="爸爸" />
            <InputField label="手机号" value={form.mobile} onChange={(v) => setForm(f => ({ ...f, mobile: v }))} placeholder="可选" />
            <label className="block">
              <span className="text-xs text-[var(--color-text-secondary)]">角色</span>
              <select value={form.role} onChange={(e) => setForm(f => ({ ...f, role: e.target.value }))}
                className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)]">
                <option value="Parent">家长</option>
                <option value="Child">孩子</option>
                <option value="Guest">访客</option>
              </select>
            </label>
            <label className="block">
              <span className="text-xs text-[var(--color-text-secondary)]">月度流量配额（GB，0=不限）</span>
              <input type="number" value={form.monthlyQuota} onChange={(e) => setForm(f => ({ ...f, monthlyQuota: Number(e.target.value) }))}
                className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40" />
            </label>
          </div>
          <div className="flex justify-end gap-2 mt-4">
            <Button variant="secondary" size="sm" onClick={() => { setShowAdd(false); setEditing(null) }}>取消</Button>
            <Button variant="primary" size="sm" onClick={editing ? handleSaveEdit : handleAdd}>确定</Button>
          </div>
        </div>
      </Modal>
    </div>
  )
}

function InputField({ label, value, onChange, placeholder }: {
  label: string; value: string; onChange: (v: string) => void; placeholder?: string
}) {
  return (
    <label className="block">
      <span className="text-xs text-[var(--color-text-secondary)]">{label}</span>
      <input value={value} onChange={(e) => onChange(e.target.value)} placeholder={placeholder}
        className="mt-1 w-full px-3 py-2 text-sm rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-[var(--color-text-primary)] focus:outline-none focus:ring-2 focus:ring-[color:var(--color-brand-500)]/40" />
    </label>
  )
}
