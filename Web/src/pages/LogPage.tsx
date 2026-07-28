import { useEffect, useState, useCallback } from 'react'
import { Button, Badge, Select } from '@/components/atoms'
import { DataTable, type DataColumn, type SortState } from '@/components/common/DataTable'
import { EmptyState, Drawer } from '@/components/common'
import { getLogs, exportLogs, type NetworkLog } from '@/lib/api'
import { showToast } from '@/stores/toastStore'

/** 将毫秒格式化为可读时长 */
function fmtElapsed(ms: number): string {
  if (ms < 1000) return `${ms}ms`
  if (ms < 60_000) return `${(ms / 1000).toFixed(1)}s`
  return `${Math.floor(ms / 60_000)}m ${Math.floor((ms % 60_000) / 1000)}s`
}

/** 格式化时间 */
function fmtTime(t: string): string {
  try {
    const d = new Date(t)
    return d.toLocaleString('zh-CN', {
      month: '2-digit', day: '2-digit',
      hour: '2-digit', minute: '2-digit', second: '2-digit',
    })
  } catch {
    return t
  }
}

/** 高亮 Shell 命令 */
function highlightCommand(cmd: string, args: string): string {
  if (!args) return cmd
  return `${cmd} ${args}`
}

/**
 * 操作日志页面
 * - 展示 NetworkLog 按天分表数据，支持分页加载（每页 50 条）
 * - 操作类型筛选：从已加载数据中提取去重 action 列表
 * - 查看详情：点击详情按钮在右侧抽屉展示 stdout/stderr 完整输出和执行耗时
 * - 导出：调用 exportLogs API 下载 CSV/JSON 格式日志文件
 */
export function LogPage() {
  const [logs, setLogs] = useState<NetworkLog[]>([])
  const [loading, setLoading] = useState(true)
  const [page, setPage] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [actionFilter, setActionFilter] = useState('')
  const [detailLog, setDetailLog] = useState<NetworkLog | null>(null)
  const [sort, setSort] = useState<SortState>({ key: '', dir: null })
  const pageSize = 50

  const fetchLogs = useCallback(async () => {
    setLoading(true)
    try {
      const resp = await getLogs(actionFilter || undefined, page, pageSize, sort.key || undefined, sort.dir === 'desc')
      setLogs(resp.data)
      setTotalCount(resp.page?.totalCount ?? 0)
    } catch {
      showToast('error', '加载日志失败')
    }
    setLoading(false)
  }, [actionFilter, page, sort.key, sort.dir])

  useEffect(() => { fetchLogs() }, [fetchLogs])

  // 操作类型筛选变化时重置页码
  const handleActionFilterChange = (value: string) => {
    setActionFilter(value)
    setPage(1)
  }

  // 日志操作类型列表（从数据中提取去重）
  const actionTypes = [...new Set(logs.map(l => l.action).filter(Boolean))]
  const actionOptions = [
    { value: '', label: '全部操作' },
    ...actionTypes.map(a => ({ value: a, label: a })),
  ]

  const columns: DataColumn<NetworkLog>[] = [
    {
      key: 'createTime', label: '时间', sortable: true, width: 160,
      render: (r) => <span className="font-mono text-xs text-[var(--color-text-secondary)]">{fmtTime(r.createTime)}</span>,
    },
    {
      key: 'action', label: '操作', sortable: true, width: 120,
      render: (r) => <Badge variant="primary">{r.action}</Badge>,
    },
    {
      key: 'command', label: '命令', className: 'font-mono text-xs min-w-[200px]',
      render: (r) => (
        <span className="text-[var(--color-text-primary)]" title={r.arguments}>
          {highlightCommand(r.command, r.arguments)}
        </span>
      ),
    },
    {
      key: 'elapsed', label: '耗时', width: 80,
      render: (r) => <span className="font-mono text-xs text-[var(--color-text-tertiary)]">{fmtElapsed(r.elapsed)}</span>,
    },
    {
      key: 'success', label: '状态', width: 80,
      render: (r) => <Badge variant={r.success ? 'success' : 'danger'}>{r.success ? '成功' : '失败'}</Badge>,
    },
    {
      key: 'exitCode', label: '退出码', width: 72,
      render: (r) => <span className="font-mono text-xs">{r.exitCode}</span>,
    },
    {
      key: 'actions', label: '详情', width: 60,
      render: (r) => (
        <Button
          variant="ghost"
          size="sm"
          onClick={() => setDetailLog(r)}
        >
          详情
        </Button>
      ),
    },
  ]

  // 抽屉详情内容
  const renderDetailContent = (log: NetworkLog) => (
    <div className="p-5 space-y-4">
      <div className="grid grid-cols-2 gap-3 text-sm">
        <div>
          <span className="text-[var(--color-text-tertiary)]">操作类型：</span>
          <span className="text-[var(--color-text-primary)] ml-1">{log.action}</span>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">执行时间：</span>
          <span className="font-mono text-[var(--color-text-primary)] ml-1">{fmtTime(log.createTime)}</span>
        </div>
        <div className="col-span-2">
          <span className="text-[var(--color-text-tertiary)]">命令：</span>
          <code className="font-mono text-[var(--color-brand-500)] ml-1">{log.command}</code>
        </div>
        <div className="col-span-2">
          <span className="text-[var(--color-text-tertiary)]">参数：</span>
          <code className="font-mono text-[var(--color-text-primary)] ml-1">{log.arguments || '-'}</code>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">退出码：</span>
          <span className="font-mono ml-1">{log.exitCode}</span>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">耗时：</span>
          <span className="font-mono ml-1">{fmtElapsed(log.elapsed)}</span>
        </div>
        <div className="col-span-2">
          <span className="text-[var(--color-text-tertiary)]">状态：</span>
          <Badge variant={log.success ? 'success' : 'danger'} className="ml-1">{log.success ? '成功' : '失败'}</Badge>
        </div>
      </div>

      <hr className="border-[var(--color-border-subtle)]" />

      {log.stdout ? (
        <div>
          <div className="text-xs text-[var(--color-text-tertiary)] mb-1">标准输出：</div>
          <pre className="font-mono text-xs p-3 bg-[var(--color-surface-0)] rounded-lg overflow-x-auto whitespace-pre-wrap">{log.stdout}</pre>
        </div>
      ) : (
        <div>
          <div className="text-xs text-[var(--color-text-tertiary)] mb-1">标准输出：</div>
          <div className="text-xs text-[var(--color-text-muted)] italic">无输出</div>
        </div>
      )}

      {log.stderr && (
        <div>
          <div className="text-xs text-[var(--color-text-tertiary)] mb-1">错误输出：</div>
          <pre className="font-mono text-xs p-3 bg-[var(--color-surface-0)] rounded-lg overflow-x-auto whitespace-pre-wrap text-red-500">{log.stderr}</pre>
        </div>
      )}
    </div>
  )

  return (
    <div>
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">操作日志</h1>
        <div className="flex gap-2">
          <Select
            options={actionOptions}
            value={actionFilter}
            onChange={handleActionFilterChange}
            className="w-32"
          />
          <Button variant="soft" size="sm" onClick={fetchLogs}>刷新</Button>
          <Button variant="primary" size="sm" onClick={() => {
            exportLogs('csv', actionFilter || undefined)
            showToast('success', '日志导出已开始')
          }}>导出 CSV</Button>
        </div>
      </div>

      {loading && logs.length === 0 ? (
        <div className="flex items-center justify-center h-48 text-[var(--color-text-tertiary)]">
          加载中...
        </div>
      ) : logs.length === 0 ? (
        <EmptyState preset="offline" title="暂无日志" description="系统尚未执行任何 Shell 命令" />
      ) : (
        <div className="space-y-1">
          <DataTable
            data={logs}
            columns={columns}
            rowKey={(r) => r.id}
            loading={loading}
            emptyText="暂无日志记录"
            sort={sort}
            onSortChange={setSort}
            pageSize={pageSize}
            totalCount={totalCount}
            page={page}
            onPageChange={setPage}
          />
        </div>
      )}

      {/* 右侧抽屉 — 日志详情 */}
      <Drawer
        open={detailLog != null}
        onClose={() => setDetailLog(null)}
        title={detailLog ? `操作日志 · ${detailLog.action}` : '操作日志详情'}
        maxWidth="max-w-lg"
      >
        {detailLog && renderDetailContent(detailLog)}
      </Drawer>
    </div>
  )
}
