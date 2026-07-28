import { useEffect, useState, useCallback } from 'react'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Icon } from '@/components/common/Icon'
import { AppSkeleton } from '@/components/common/AppSkeleton'
import { EmptyState } from '@/components/common/EmptyState'
import { getDnsQueryLogs, type DnsQueryLog } from '@/lib/api'

function fmtTime(iso: string): string {
  try { return new Date(iso).toLocaleString() } catch { return iso }
}

export function DnsQueryLogPage() {
  const [data, setData] = useState<DnsQueryLog[]>([])
  const [total, setTotal] = useState(0)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(false)
  const [page, setPage] = useState(1)
  const [size, setSize] = useState(50)

  const [clientIp, setClientIp] = useState('')
  const [domain, setDomain] = useState('')
  const [searchClientIp, setSearchClientIp] = useState('')
  const [searchDomain, setSearchDomain] = useState('')

  const fetchData = useCallback(async () => {
    setLoading(true)
    setError(false)
    try {
      const resp = await getDnsQueryLogs({
        pageIndex: page, pageSize: size,
        clientIp: searchClientIp || undefined,
        domain: searchDomain || undefined,
      })
      setData(resp.data)
      setTotal(resp.page?.totalCount ?? 0)
    } catch { setError(true) }
    setLoading(false)
  }, [page, size, searchClientIp, searchDomain])

  useEffect(() => { fetchData() }, [fetchData])

  const handleSearch = () => {
    setSearchClientIp(clientIp)
    setSearchDomain(domain)
    setPage(1)
  }

  const handleReset = () => {
    setClientIp(''); setDomain('')
    setSearchClientIp(''); setSearchDomain('')
    setPage(1)
  }

  const columns: DataColumn<DnsQueryLog>[] = [
    {
      key: 'queryTime', label: '时间', sortable: false, className: 'text-xs whitespace-nowrap',
      render: (d) => fmtTime(d.queryTime),
    },
    {
      key: 'clientIP', label: '客户端 IP', sortable: false, className: 'font-mono text-xs',
      render: (d) => d.clientIP || '-',
    },
    {
      key: 'domain', label: '域名', sortable: false, className: 'text-xs',
      render: (d) => <span className="text-[var(--color-brand-500)]">{d.domain}</span>,
    },
    {
      key: 'queryType', label: '类型', sortable: false, className: 'text-xs text-center',
      render: (d) => d.queryType || '-',
    },
    {
      key: 'replyIP', label: '回复 IP', sortable: false, className: 'font-mono text-xs',
      render: (d) => d.replyIP || '-',
    },
    {
      key: 'replyCode', label: '状态', sortable: false, className: 'text-xs',
      render: (d) => {
        const code = d.replyCode
        if (!code) return '-'
        const color = code === 'resolved' ? 'text-[var(--color-success)]' : code === 'cached' ? 'text-[var(--color-warning)]' : 'text-[var(--color-text-tertiary)]'
        return <span className={color}>{code}</span>
      },
    },
  ]

  if (error) return <EmptyState preset="error" title="加载失败" description="DNS 查询日志接口不可用" />
  if (loading && data.length === 0) return <AppSkeleton />

  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold flex items-center gap-2 text-[var(--color-text-primary)]">
          <Icon name="dns" size="lg" className="text-[var(--color-brand-500)]" />
          DNS 查询日志
        </h1>
        <span className="text-xs text-[var(--color-text-tertiary)]">共 {total} 条</span>
        <div className="flex items-center gap-2">
          <span className="text-xs text-[var(--color-text-tertiary)]">每页</span>
          <select
            className="input h-8 px-2 text-xs w-16"
            value={size}
            onChange={(e) => { setSize(Number(e.target.value)); setPage(1); }}
          >
            {[20, 50, 100, 200].map((s) => (
              <option key={s} value={s}>{s}</option>
            ))}
          </select>
          <span className="text-xs text-[var(--color-text-tertiary)]">条</span>
        </div>
      </div>

      <div className="glass-panel p-3 mb-4">
        <div className="flex flex-wrap items-end gap-3">
          <div>
            <label className="text-xs">客户端 IP</label>
            <input className="input h-8 px-2 text-xs w-36" value={clientIp} onChange={e => setClientIp(e.target.value)} onKeyDown={e => e.key === 'Enter' && handleSearch()} placeholder="如 192.168.1.100" />
          </div>
          <div>
            <label className="text-xs">域名</label>
            <input className="input h-8 px-2 text-xs w-48" value={domain} onChange={e => setDomain(e.target.value)} onKeyDown={e => e.key === 'Enter' && handleSearch()} placeholder="如 baidu.com" />
          </div>
          <button className="btn btn-primary h-8 px-3 text-xs" onClick={handleSearch}>搜索</button>
          <button className="btn btn-ghost h-8 px-3 text-xs" onClick={handleReset}>重置</button>
        </div>
      </div>

      <DataTable
        columns={columns}
        data={data}
        loading={loading}
        pageSize={size}
        totalCount={total}
        page={page}
        onPageChange={(p) => { setPage(p); }}
        emptyText="暂无 DNS 查询记录"
      />
    </div>
  )
}
