import { useEffect, useState } from 'react'
import { Button } from '@/components/atoms'
import { useSettingsStore, type ThemeMode } from '@/stores/settingsStore'
import { getSystemInfo, logout, type SystemInfo } from '@/lib/api'
import { useAuth } from '@/App'

const themeLabels: Record<ThemeMode, string> = { light: '浅色', dark: '深色', system: '跟随系统' }

export function SettingsPage() {
  const { user, isAdmin } = useAuth()
  const { theme, update } = useSettingsStore()
  const [info, setInfo] = useState<SystemInfo | null>(null)

  useEffect(() => {
    getSystemInfo().then(setInfo).catch(() => {})
  }, [])

  const handleThemeChange = (mode: ThemeMode) => {
    update({ theme: mode })
  }

  return (
    <div className="p-6 max-w-3xl">
      <h1 className="text-lg font-bold text-[var(--color-text-primary)] mb-4">系统设置</h1>

      {/* 主题 */}
      <div className="glass-panel p-5 mb-4">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">外观主题</h2>
        <div className="flex gap-2">
          {(Object.keys(themeLabels) as ThemeMode[]).map((mode) => (
            <Button
              key={mode}
              variant={theme === mode ? 'primary' : 'secondary'}
              size="sm"
              onClick={() => handleThemeChange(mode)}
            >
              {themeLabels[mode]}
            </Button>
          ))}
        </div>
      </div>

      {/* 系统信息 */}
      <div className="glass-panel p-5 mb-4">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">系统信息</h2>
        {info ? (
          <div className="grid grid-cols-2 gap-3 text-sm">
            <InfoRow label="主机名" value={info.hostName || '-'} />
            <InfoRow label="操作系统" value={info.osVersion || '-'} />
            <InfoRow label=".NET 版本" value={info.dotNetVersion || '-'} />
            <InfoRow label="平台" value={info.isLinux ? 'Linux' : 'Windows / macOS'} />
          </div>
        ) : (
          <p className="text-sm text-[var(--color-text-tertiary)]">加载中…</p>
        )}
      </div>

      {/* 用户信息 */}
      <div className="glass-panel p-5 mb-4">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">当前用户</h2>
        <div className="grid grid-cols-2 gap-3 text-sm">
          <InfoRow label="账号" value={user?.account || '-'} />
          <InfoRow label="昵称" value={user?.nickname || '-'} />
          <InfoRow label="角色" value={isAdmin ? '管理员' : '普通用户'} />
        </div>
      </div>

      {/* 操作 */}
      <div className="glass-panel p-5">
        <h2 className="text-sm font-semibold text-[var(--color-text-primary)] mb-3">操作</h2>
        <div className="flex gap-3 flex-wrap">
          {isAdmin && (
            <Button variant="secondary" size="sm" onClick={() => window.location.href = '/admin'}>
              后台管理
            </Button>
          )}
          <Button variant="danger" size="sm" onClick={logout}>
            退出登录
          </Button>
        </div>
      </div>
    </div>
  )
}

function InfoRow({ label, value }: { label: string; value: string }) {
  return (
    <div>
      <p className="text-xs text-[var(--color-text-tertiary)]">{label}</p>
      <p className="text-[var(--color-text-primary)]">{value}</p>
    </div>
  )
}
