import { useEffect, useState, useCallback } from 'react'
import { Button, Badge, Select } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { EmptyState } from '@/components/common'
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
 * - 展开详情：点击行切换展开/收起，展示 stdout/stderr 完整输出和执行耗时
 * - 导出：调用 exportLogs API 下载 CSV/JSON 格式日志文件
 */
export function LogPage() {
  const [logs, setLogs] = useState<NetworkLog[]>([])
  const [loading, setLoading] = useState(true)
  const [page, setPage] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [actionFilter, setActionFilter] = useState('')
  const [expandedId, setExpandedId] = useState<number | null>(null)
  const pageSize = 50

  const fetchLogs = useCallback(async () => {
    setLoading(true)
    try {
      const resp = await getLogs(actionFilter || undefined, page, pageSize)
      setLogs(resp.data)
      setTotalCount(resp.page?.totalCount ?? 0)
    } catch {
      showToast('error', '加载日志失败')
    }
    setLoading(false)
  }, [actionFilter, page])

  useEffect(() => { fetchLogs() }, [fetchLogs])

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
          onClick={() => setExpandedId(expandedId === r.id ? null : r.id)}
        >
          {expandedId === r.id ? '收起' : '详情'}
        </Button>
      ),
    },
  ]

  // 展开行的详细内容
  const renderExpanded = (log: NetworkLog) => (
    <div className="p-3 space-y-2 bg-[var(--color-surface-1)] rounded-lg mx-2 mb-2">
      <div className="grid grid-cols-2 gap-2 text-xs">
        <div>
          <span className="text-[var(--color-text-tertiary)]">操作类型：</span>
          <span className="text-[var(--color-text-primary)]">{log.action}</span>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">执行时间：</span>
          <span className="font-mono text-[var(--color-text-primary)]">{fmtTime(log.createTime)}</span>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">命令：</span>
          <code className="font-mono text-[var(--color-brand-500)]">{log.command}</code>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">参数：</span>
          <code className="font-mono text-[var(--color-text-primary)]">{log.arguments || '-'}</code>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">退出码：</span>
          <span className="font-mono">{log.exitCode}</span>
        </div>
        <div>
          <span className="text-[var(--color-text-tertiary)]">耗时：</span>
          <span className="font-mono">{fmtElapsed(log.elapsed)}</span>
        </div>
      </div>
      {log.stdout && (
        <div>
          <span className="text-xs text-[var(--color-text-tertiary)]">标准输出：</span>
          <pre className="font-mono text-xs mt-1 p-2 bg-[var(--color-surface-0)] rounded overflow-x-auto">{log.stdout}</pre>
        </div>
      )}
      {log.stderr && (
        <div>
          <span className="text-xs text-[var(--color-text-tertiary)]">错误输出：</span>
          <pre className="font-mono text-xs mt-1 p-2 bg-[var(--color-surface-0)] rounded overflow-x-auto text-red-500">{log.stderr}</pre>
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
            onChange={setActionFilter}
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
          />
          {expandedId != null && (
            renderExpanded(logs.find(l => l.id === expandedId)!)
          )}
          {/* 简易分页 */}
          <div className="flex items-center justify-between pt-3">
            <span className="text-xs text-[var(--color-text-tertiary)]">
              共 {totalCount} 条，每页 {pageSize} 条
            </span>
            <div className="flex gap-2">
              <Button
                variant="ghost"
                size="sm"
                disabled={page <= 1}
                onClick={() => setPage(p => Math.max(1, p - 1))}
              >
                上一页
              </Button>
              <span className="text-sm text-[var(--color-text-secondary)] self-center">
                第 {page} / {totalCount > 0 ? Math.ceil(totalCount / pageSize) : 1} 页
              </span>
              <Button
                variant="ghost"
                size="sm"
                disabled={page >= Math.ceil(totalCount / pageSize)}
                onClick={() => setPage(p => p + 1)}
              >
                下一页
              </Button>
            </div>
          </div>
        </div>
      )}
    </div>
  )
}
