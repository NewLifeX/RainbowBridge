import { useEffect, useState, useCallback, useRef } from 'react'
import { useSearchParams } from 'react-router-dom'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn, type SortState } from '@/components/common/DataTable'
import { Icon } from '@/components/common/Icon'
import { getConnections, type NetworkConnection } from '@/lib/api'

// 格式化字节数（为 0 时返回 "-"）
function fmtBytes(bytes: number): string {
  if (bytes <= 0) return '-'
  if (bytes >= 1e12) return `${(bytes / 1e12).toFixed(1)} TB`
  if (bytes >= 1e9) return `${(bytes / 1e9).toFixed(1)} GB`
  if (bytes >= 1e6) return `${(bytes / 1e6).toFixed(1)} MB`
  if (bytes >= 1e3) return `${(bytes / 1e3).toFixed(1)} KB`
  return `${bytes} B`
}

// 格式化包数（为 0 时返回 "-"）
function fmtPackets(packets: number): string {
  return packets > 0 ? `${packets} 包` : '-'
}

// 协议名映射：数字→名称
const PROTOCOL_NAMES: Record<string, string> = {
  '6': 'TCP',
  '17': 'UDP',
  '1': 'ICMP',
  '2': 'IGMP',
  '47': 'GRE',
  '50': 'ESP',
  '51': 'AH',
  '112': 'VRRP',
}

// 状态中文映射
const STATUS_LABELS: Record<string, string> = {
  'ESTABLISHED': '已建立',
  'ASSURED': '已确认',
  'TIME_WAIT': '等待关闭',
  'CLOSE_WAIT': '关闭等待',
  'FIN_WAIT': '终止等待',
  'LAST_ACK': '最后确认',
  'NONE': '无状态',
  'SYN_SENT': '连接中',
  'SYN_RECV': '接收同步',
}

// 协议色标
function protocolBadge(protocol: string) {
  const p = protocol.toUpperCase()
  // 尝试从名称映射（处理后端返回的数字协议号）
  const name = PROTOCOL_NAMES[p] || p
  if (name === 'TCP') return <Badge variant="info">TCP</Badge>
  if (name === 'UDP') return <Badge variant="warning">UDP</Badge>
  if (name === 'ICMP') return <Badge variant="danger">ICMP</Badge>
  // 协议为空或未知
  if (!protocol) return <span className="text-[var(--color-text-tertiary)] text-xs">-</span>
  return <Badge variant="default">{name}</Badge>
}

// 状态色标（显示友好中文）
function statusBadge(status: string) {
  if (!status) return <span className="text-[var(--color-text-tertiary)] text-xs">-</span>
  const upper = status.toUpperCase()
  const label = STATUS_LABELS[upper] || status
  if (upper === 'ESTABLISHED' || upper === 'ASSURED')
    return <Badge variant="success">{label}</Badge>
  if (upper === 'TIME_WAIT' || upper === 'CLOSE_WAIT' || upper === 'FIN_WAIT' || upper === 'LAST_ACK')
    return <Badge variant="default">{label}</Badge>
  if (upper === 'NONE')
    return <Badge variant="default">无状态</Badge>
  return <Badge variant="warning">{label}</Badge>
}

const SIZE_OPTIONS = [20, 50, 100, 200]

export function Connections() {
  const [searchParams] = useSearchParams()
  const deviceIdParam = searchParams.get('deviceId')

  const [data, setData] = useState<NetworkConnection[]>([])
  const [total, setTotal] = useState(0)
  const [loading, setLoading] = useState(true)
  const [page, setPage] = useState(1)
  const [size, setSize] = useState(50)
  const [sort, setSort] = useState<SortState>({ key: '', dir: null })
  const [polling, setPolling] = useState(false)
  const pollingTimerRef = useRef<ReturnType<typeof setInterval> | null>(null)

  // 筛选条件
  const [sourceIp, setSourceIp] = useState('')
  const [destIp, setDestIp] = useState('')
  const [protocolFilter, setProtocolFilter] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  // 搜索用的值（提交时才更新）
  const [searchSourceIp, setSearchSourceIp] = useState('')
  const [searchDestIp, setSearchDestIp] = useState('')
  const [searchProtocol, setSearchProtocol] = useState('')
  const [searchStatus, setSearchStatus] = useState('')

  // 从 URL 参数读取设备 ID
  const [filterDeviceId, setFilterDeviceId] = useState<number | undefined>(
    deviceIdParam ? parseInt(deviceIdParam) : undefined
  )
  const [filterDeviceName, setFilterDeviceName] = useState('')

  const fetchData = useCallback(async () => {
    setLoading(true)
    try {
      const resp = await getConnections({
        sourceIp: searchSourceIp || undefined,
        destIp: searchDestIp || undefined,
        protocol: searchProtocol || undefined,
        status: searchStatus || undefined,
        deviceId: filterDeviceId,
        pageIndex: page,
        pageSize: size,
        sort: sort.dir ? sort.key : undefined,
        desc: sort.dir === 'desc' || undefined,
      })
      setData(resp.data)
      setTotal(resp.page?.totalCount ?? 0)

      // 如果是设备筛选模式，尝试获取设备名
      if (filterDeviceId && !filterDeviceName) {
        const first = resp.data.find(
          (c) => c.sourceDeviceId === filterDeviceId && c.sourceDeviceName
        )
        if (first?.sourceDeviceName) {
          setFilterDeviceName(first.sourceDeviceName)
        } else {
          const dst = resp.data.find(
            (c) => c.destDeviceId === filterDeviceId && c.destDeviceName
          )
          if (dst?.destDeviceName) setFilterDeviceName(dst.destDeviceName)
        }
      }
    } catch {
      // 静默
    }
    setLoading(false)
  }, [searchSourceIp, searchDestIp, searchProtocol, searchStatus, filterDeviceId, page, size, sort, filterDeviceName])

  // 首次加载 + 参数变化时获取数据
  useEffect(() => {
    fetchData()
  }, [fetchData])

  // 轮询：每 5 秒自动刷新
  useEffect(() => {
    if (polling) {
      pollingTimerRef.current = setInterval(() => {
        fetchData()
      }, 5000)
    }
    return () => {
      if (pollingTimerRef.current) {
        clearInterval(pollingTimerRef.current)
        pollingTimerRef.current = null
      }
    }
  }, [polling, fetchData])

  const handleSearch = () => {
    setSearchSourceIp(sourceIp)
    setSearchDestIp(destIp)
    setSearchProtocol(protocolFilter)
    setSearchStatus(statusFilter)
    setPage(1)
  }

  const handleReset = () => {
    setSourceIp('')
    setDestIp('')
    setProtocolFilter('')
    setStatusFilter('')
    setSearchSourceIp('')
    setSearchDestIp('')
    setSearchProtocol('')
    setSearchStatus('')
    setFilterDeviceId(undefined)
    setFilterDeviceName('')
    setPage(1)
  }

  const handleSortChange = (newSort: SortState) => {
    setSort(newSort)
    setPage(1)
  }

  const columns: DataColumn<NetworkConnection>[] = [
    {
      key: 'sourceIP',
      label: '来源 IP',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => (
        <span>
          {d.sourceIP}
          {d.sourcePort > 0 && (
            <span className="text-[var(--color-text-tertiary)]">:{d.sourcePort}</span>
          )}
        </span>
      ),
    },
    {
      key: 'destIP',
      label: '目的 IP',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => (
        <span>
          {d.destIP}
          {d.destPort > 0 && (
            <span className="text-[var(--color-text-tertiary)]">:{d.destPort}</span>
          )}
        </span>
      ),
    },
    {
      key: 'protocol',
      label: '协议',
      sortable: true,
      className: 'text-center',
      render: (d) => protocolBadge(d.protocol),
    },
    {
      key: 'status',
      label: '状态',
      sortable: true,
      className: 'text-left',
      render: (d) => statusBadge(d.status),
    },
    {
      key: 'rxBytes',
      label: '↓ 接收',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => (
        <div>
          <div className="text-[var(--color-info)]">{d.rxBytes > 0 ? fmtBytes(d.rxBytes) : <span className="text-[var(--color-text-tertiary)]">-</span>}</div>
          <div className="text-[var(--color-text-tertiary)] text-[10px]">{fmtPackets(d.rxPackets)}</div>
        </div>
      ),
    },
    {
      key: 'txBytes',
      label: '↑ 发送',
      sortable: true,
      className: 'font-mono text-xs text-right',
      render: (d) => (
        <div>
          <div className="text-[var(--color-warning)]">{d.txBytes > 0 ? fmtBytes(d.txBytes) : <span className="text-[var(--color-text-tertiary)]">-</span>}</div>
          <div className="text-[var(--color-text-tertiary)] text-[10px]">{fmtPackets(d.txPackets)}</div>
        </div>
      ),
    },
    {
      key: 'sourceDeviceName',
      label: '来源设备',
      sortable: false,
      className: 'text-xs',
      render: (d) =>
        d.sourceDeviceName ? (
          <a
            href={`/devices?id=${d.sourceDeviceId}`}
            className="hover:underline text-[var(--color-brand-500)]"
          >
            {d.sourceDeviceName}
          </a>
        ) : (
          <span className="text-[var(--color-text-tertiary)]">-</span>
        ),
    },
    {
      key: 'destDeviceName',
      label: '目的设备',
      sortable: false,
      className: 'text-xs',
      render: (d) =>
        d.destDeviceName ? (
          <a
            href={`/devices?id=${d.destDeviceId}`}
            className="hover:underline text-[var(--color-brand-500)]"
          >
            {d.destDeviceName}
          </a>
        ) : (
          <span className="text-[var(--color-text-tertiary)]">-</span>
        ),
    },
  ]

  const totalPages = Math.max(1, Math.ceil(total / size))

  return (
    <div className="animate-fade-in">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold flex items-center gap-2 text-[var(--color-text-primary)]">
          <Icon name="lan" size="lg" className="text-[var(--color-brand-500)]" />
          网络连接
          {filterDeviceName && (
            <span className="text-sm font-normal text-[var(--color-text-tertiary)] ml-2">
              — 设备：{filterDeviceName}
            </span>
          )}
        </h1>
        <div className="flex items-center gap-2">
          <span className="text-xs text-[var(--color-text-tertiary)]">
            共 {total} 条连接
          </span>
          <Button
            variant="ghost"
            size="sm"
            onClick={() => setPolling(!polling)}
          >
            <Icon name={polling ? 'pause' : 'play_arrow'} size="sm" className="mr-1" />
            {polling ? '停止刷新' : '自动刷新'}
          </Button>
          <Button variant="primary" size="sm" onClick={fetchData}>
            <Icon name="refresh" size="sm" className="mr-1" />
            刷新
          </Button>
        </div>
      </div>

      {/* 设备筛选提示 */}
      {filterDeviceId && (
        <div className="glass-panel p-3 mb-4 flex items-center justify-between">
          <span className="text-sm text-[var(--color-text-secondary)]">
            当前查看设备 <strong>{filterDeviceName || `#${filterDeviceId}`}</strong> 的进出连接
            {filterDeviceName && (
              <span className="text-xs ml-2 text-[var(--color-text-tertiary)]">
                （来源IP或目的IP匹配该设备的连接）
              </span>
            )}
          </span>
          <Button variant="ghost" size="sm" onClick={handleReset}>
            <Icon name="close" size="sm" className="mr-1" />
            清除筛选
          </Button>
        </div>
      )}

      {/* 搜索区域 */}
      <div className="glass-panel p-3 mb-4">
        <div className="flex flex-wrap items-end gap-3">
          <div className="flex flex-col gap-1">
            <label className="text-xs text-[var(--color-text-tertiary)]">来源 IP</label>
            <input
              type="text"
              className="input h-8 px-2 text-xs w-36"
              placeholder="来源 IP…"
              value={sourceIp}
              onChange={(e) => setSourceIp(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
            />
          </div>
          <div className="flex flex-col gap-1">
            <label className="text-xs text-[var(--color-text-tertiary)]">目的 IP</label>
            <input
              type="text"
              className="input h-8 px-2 text-xs w-36"
              placeholder="目的 IP…"
              value={destIp}
              onChange={(e) => setDestIp(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
            />
          </div>
          <div className="flex flex-col gap-1">
            <label className="text-xs text-[var(--color-text-tertiary)]">协议</label>
            <select
              className="input h-8 px-2 text-xs w-24"
              value={protocolFilter}
              onChange={(e) => setProtocolFilter(e.target.value)}
            >
              <option value="">全部</option>
              <option value="tcp">TCP</option>
              <option value="udp">UDP</option>
              <option value="icmp">ICMP</option>
            </select>
          </div>
          <div className="flex flex-col gap-1">
            <label className="text-xs text-[var(--color-text-tertiary)]">状态</label>
            <select
              className="input h-8 px-2 text-xs w-36"
              value={statusFilter}
              onChange={(e) => setStatusFilter(e.target.value)}
            >
              <option value="">全部</option>
              <option value="ESTABLISHED">已建立 (ESTABLISHED)</option>
              <option value="TIME_WAIT">等待关闭 (TIME_WAIT)</option>
              <option value="CLOSE_WAIT">关闭等待 (CLOSE_WAIT)</option>
              <option value="FIN_WAIT">终止等待 (FIN_WAIT)</option>
              <option value="LAST_ACK">最后确认 (LAST_ACK)</option>
              <option value="NONE">无状态 (NONE)</option>
            </select>
          </div>
          <Button variant="primary" size="sm" onClick={handleSearch}>
            <Icon name="search" size="sm" className="mr-1" />
            搜索
          </Button>
          <Button variant="ghost" size="sm" onClick={handleReset}>
            重置
          </Button>
        </div>
      </div>

      {/* 数据表格 */}
      <div className="glass-panel">
        <DataTable
          columns={columns}
          data={data}
          loading={loading}
          rowKey={(d) => d.id}
          sort={sort}
          onSortChange={handleSortChange}
          pageSize={size}
          emptyText="暂无连接数据（需在 Linux 环境运行）"
        />

        {/* 分页 */}
        {total > 0 && (
          <div className="flex items-center justify-between px-4 py-3 border-t border-[var(--color-border-subtle)]">
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--color-text-tertiary)]">每页</span>
              <select
                className="input h-7 px-1 text-xs w-16"
                value={size}
                onChange={(e) => {
                  setSize(parseInt(e.target.value))
                  setPage(1)
                }}
              >
                {SIZE_OPTIONS.map((s) => (
                  <option key={s} value={s}>
                    {s}
                  </option>
                ))}
              </select>
              <span className="text-xs text-[var(--color-text-tertiary)]">条</span>
            </div>
            <div className="flex items-center gap-1">
              <Button
                variant="ghost"
                size="sm"
                disabled={page <= 1}
                onClick={() => setPage(1)}
              >
                首页
              </Button>
              <Button
                variant="ghost"
                size="sm"
                disabled={page <= 1}
                onClick={() => setPage(page - 1)}
              >
                上一页
              </Button>
              <span className="text-xs text-[var(--color-text-secondary)] px-3">
                {page} / {totalPages}
              </span>
              <Button
                variant="ghost"
                size="sm"
                disabled={page >= totalPages}
                onClick={() => setPage(page + 1)}
              >
                下一页
              </Button>
              <Button
                variant="ghost"
                size="sm"
                disabled={page >= totalPages}
                onClick={() => setPage(totalPages)}
              >
                末页
              </Button>
            </div>
          </div>
        )}
      </div>
    </div>
  )
}
