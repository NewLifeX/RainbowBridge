import { useState } from 'react'
import { Button } from '@/components/atoms'
import { showToast } from '@/stores/toastStore'

const BASE = '/api'

/**
 * 网络诊断页面
 * 提供 Ping 和 Traceroute 工具，用于排查网络连通性问题。
 * - 输入目标地址后点击 Ping 执行 ICMP 探测
 * - 点击 Traceroute 追踪路由路径
 * - 结果以等宽字体 pre 元素展示原始输出
 * - 空输入时按钮点击触发 Toast 警告提示
 */
export function DiagnosticPage() {
  const [host, setHost] = useState('')
  const [pingOutput, setPingOutput] = useState('')
  const [traceOutput, setTraceOutput] = useState('')
  const [pinging, setPinging] = useState(false)
  const [tracing, setTracing] = useState(false)

  const runPing = async () => {
    if (!host) { showToast('warning', '请输入目标地址'); return }
    setPinging(true)
    setPingOutput('')
    try {
      const res = await fetch(`${BASE}/system/ping?host=${encodeURIComponent(host)}`)
      const data = await res.json()
      setPingOutput(data.output || '无输出')
    } catch {
      setPingOutput('请求失败')
    }
    setPinging(false)
  }

  const runTraceroute = async () => {
    if (!host) { showToast('warning', '请输入目标地址'); return }
    setTracing(true)
    setTraceOutput('')
    try {
      const res = await fetch(`${BASE}/system/traceroute?host=${encodeURIComponent(host)}`)
      const data = await res.json()
      setTraceOutput(data.output || '无输出')
    } catch {
      setTraceOutput('请求失败')
    }
    setTracing(false)
  }

  return (
    <div>
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">网络诊断</h1>

      <div className="glass-panel p-5 mb-6">
        <div className="flex items-center gap-3 mb-4">
          <input
            className="flex-1 px-3 py-2 rounded-lg border border-[var(--color-border-default)] bg-[var(--color-surface-0)] text-sm"
            value={host}
            onChange={(e) => setHost(e.target.value)}
            placeholder="输入域名或 IP 地址，如 google.com"
            onKeyDown={(e) => e.key === 'Enter' && runPing()}
          />
          <Button variant="primary" size="sm" onClick={runPing} disabled={pinging}>
            {pinging ? 'Ping 中...' : 'Ping'}
          </Button>
          <Button variant="soft" size="sm" onClick={runTraceroute} disabled={tracing}>
            {tracing ? '追踪中...' : 'Traceroute'}
          </Button>
        </div>

        {pingOutput && (
          <div className="mb-4">
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-2">Ping 结果</h2>
            <pre className="font-mono text-xs p-3 rounded-lg bg-[var(--color-surface-1)] border border-[var(--color-border-subtle)] overflow-x-auto whitespace-pre-wrap">
              {pingOutput}
            </pre>
          </div>
        )}

        {traceOutput && (
          <div>
            <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-2">Traceroute 结果</h2>
            <pre className="font-mono text-xs p-3 rounded-lg bg-[var(--color-surface-1)] border border-[var(--color-border-subtle)] overflow-x-auto whitespace-pre-wrap">
              {traceOutput}
            </pre>
          </div>
        )}

        {!pingOutput && !traceOutput && (
          <p className="text-sm text-[var(--color-text-tertiary)] text-center py-8">
            输入目标地址后点击 Ping 或 Traceroute 开始诊断
          </p>
        )}
      </div>
    </div>
  )
}
