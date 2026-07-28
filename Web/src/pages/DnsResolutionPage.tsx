import { useEffect, useState, useCallback } from 'react'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { Icon } from '@/components/common/Icon'
import { AppSkeleton } from '@/components/common/AppSkeleton'
import { EmptyState } from '@/components/common/EmptyState'
import { getDnsResolutions, type DnsResolution } from '@/lib/api'

function fmtTime(iso: string): string {
  try { return new Date(iso).toLocaleString() } catch { return iso }
}

export function DnsResolutionPage() {
  const [data, setData] = useState<DnsResolution[]>([])
  const [total, setTotal] = useState(0)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(false)
  const [page, setPage] = useState(1)
  const [size, setSize] = useState(50)

  const [domain, setDomain] = useState('')
  const [ip, setIp] = useState('')
  const [searchDomain, setSearchDomain] = useState('')
  const [searchIp, setSearchIp] = useState('')

  const fetchData = useCallback(async () => {
    setLoading(true)
    setError(false)
    try {
      const resp = await getDnsResolutions({
        pageIndex: page, pageSize: size,
        domain: searchDomain || undefined,
        ip: searchIp || undefined,
      })
      setData(resp.data)
      setTotal(resp.page?.totalCount ?? 0)
    } catch { setError(true) }
    setLoading(false)
  }, [page, size, searchDomain, searchIp])

  useEffect(() => { fetchData() }, [fetchData])

  const handleSearch = () => {
    setSearchDomain(domain)
    setSearchIp(ip)
    setPage(1)
  }

  const handleReset = () => {
    setDomain(''); setIp('')
    setSearchDomain(''); setSearchIp('')
    setPage(1)
  }

  const columns: DataColumn<DnsResolution>[] = [
    {
      key: 'domain', label: '域名', sortable: false, className: 'text-xs',
      render: (d) => <span className="text-[var(--color-brand-500)]">{d.domain}</span>,
    },
    {
      key: 'ip', label: '解析 IP', sortable: false, className: 'font-mono text-xs',
      render: (d) => d.ip,
    },
    {
      key: 'queryType', label: '类型', sortable: false, className: 'text-xs text-center w-16',
      render: (d) => d.queryType || 'A',
    },
    {
      key: 'lastSeen', label: '最后观测', sortable: false, className: 'text-xs whitespace-nowrap',
      render: (d) => fmtTime(d.lastSeen),
    },
    {
      key: 'hitCount', label: '命中次数', sortable: false, className: 'text-xs text-right font-mono',
      render: (d) => d.hitCount.toLocaleString(),
    },
  ]

  if (error) return <EmptyState preset="error" title="加载失败" description="DNS 解析表接口不可用" />
  if (loading && data.length === 0) return <AppSkeleton />

  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold flex items-center gap-2 text-[var(--color-text-primary)]">
          <Icon name="lan" size="lg" className="text-[var(--color-brand-500)]" />
          DNS 解析表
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
            <label className="text-xs">域名</label>
            <input className="input h-8 px-2 text-xs w-48" value={domain} onChange={e => setDomain(e.target.value)} onKeyDown={e => e.key === 'Enter' && handleSearch()} placeholder="如 baidu.com" />
          </div>
          <div>
            <label className="text-xs">IP</label>
            <input className="input h-8 px-2 text-xs w-40" value={ip} onChange={e => setIp(e.target.value)} onKeyDown={e => e.key === 'Enter' && handleSearch()} placeholder="如 1.2.3.4" />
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
        emptyText="暂无 DNS 解析记录"
      />
    </div>
  )
}
