import { useEffect, useState } from 'react'
import { cn } from '@/lib/utils'
import { Button } from '@/components/atoms'
import { Icon } from '@/components/common/Icon'
import { ScrollArea } from '@/components/common/ScrollArea'
import { useSettingsStore, type ThemeMode } from '@/stores/settingsStore'
import { getSystemInfo, logout, type SystemInfo } from '@/lib/api'
import { useAuth } from '@/App'

type SettingsTab = 'general' | 'appearance' | 'about'

interface TabItem {
  id: SettingsTab
  icon: string
  label: string
}

const tabs: TabItem[] = [
  { id: 'general', icon: 'tune', label: '常规' },
  { id: 'appearance', icon: 'palette', label: '外观' },
  { id: 'about', icon: 'info', label: '关于' },
]

export function SettingsPage() {
  const { user, isAdmin } = useAuth()
  const { theme, update } = useSettingsStore()
  const [activeTab, setActiveTab] = useState<SettingsTab>('general')
  const [info, setInfo] = useState<SystemInfo | null>(null)

  useEffect(() => {
    getSystemInfo().then(setInfo).catch(() => {})
  }, [])

  return (
    <div className="flex h-full">
      {/* 左侧 Tab 导航 */}
      <div className="w-56 bg-[var(--color-surface-1)] border-r border-[var(--color-border-subtle)] flex flex-col pt-6 pb-4 max-md:hidden">
        <div className="px-6 mb-6">
          <h2 className="text-lg font-bold text-gradient-brand">系统设置</h2>
        </div>
        <nav className="flex-1 px-3 overflow-y-auto custom-scrollbar">
          <div className="space-y-0.5">
            {tabs.map((tab) => (
              <button
                key={tab.id}
                onClick={() => setActiveTab(tab.id)}
                className={cn(
                  'relative flex items-center gap-3 px-3 py-2.5 text-sm font-medium rounded-lg w-full text-left transition-colors',
                  'focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[color:var(--color-brand-500)]/55',
                  activeTab === tab.id
                    ? 'bg-[image:var(--gradient-brand-soft)] text-[color:var(--color-brand-700)] dark:text-[color:var(--color-brand-200)] before:absolute before:left-0 before:top-2 before:bottom-2 before:w-[3px] before:rounded-full before:bg-[image:var(--gradient-brand)]'
                    : 'text-[var(--color-text-secondary)] hover:bg-[var(--color-surface-2)]',
                )}
              >
                <Icon name={tab.icon} size="lg" />
                <span>{tab.label}</span>
              </button>
            ))}
          </div>
        </nav>
      </div>

      {/* 右侧内容区 */}
      <ScrollArea className="flex-1 p-8 max-md:p-6">
        {activeTab === 'general' && (
          <GeneralSection user={user} isAdmin={isAdmin} />
        )}
        {activeTab === 'appearance' && (
          <AppearanceSection theme={theme} onThemeChange={(m) => update({ theme: m })} />
        )}
        {activeTab === 'about' && (
          <AboutSection info={info} />
        )}
      </ScrollArea>
    </div>
  )
}

// ── 常规 ──

function GeneralSection({ user, isAdmin }: { user: { account?: string; nickname?: string } | null; isAdmin: boolean }) {
  return (
    <div>
      <SectionHeader icon="account_circle" label="当前用户" color="blue" />
      <div className="space-y-5">
        {/* 用户信息卡片 */}
        <div className="flex items-center gap-4 p-4 rounded-xl bg-[var(--color-surface-1)] border border-[var(--color-border-subtle)]">
          <div className="w-14 h-14 rounded-full bg-blue-100 dark:bg-blue-900/40 flex items-center justify-center flex-shrink-0">
            <Icon name="person" variant="filled" size="xl" className="text-blue-500 dark:text-blue-400" />
          </div>
          <div className="flex flex-col gap-0.5 min-w-0">
            <span className="text-base font-semibold text-[var(--color-text-primary)] truncate">
              {user?.nickname || user?.account || '—'}
            </span>
            {user?.nickname && user?.account && (
              <span className="text-sm text-[var(--color-text-tertiary)] truncate">@{user.account}</span>
            )}
            <span className="text-xs text-[var(--color-text-muted)]">
              {isAdmin ? '管理员' : '普通用户'}
            </span>
          </div>
        </div>
      </div>

      <div className="mt-8">
        <SectionHeader icon="settings" label="操作" color="brand" />
        <div className="space-y-3">
          {/* 后台管理 */}
          {isAdmin && (
            <SettingsRow
              label="后台管理"
              desc="进入 Cube 后台管理系统"
              action={
                <Button variant="secondary" size="sm" onClick={() => window.location.href = '/admin'}>
                  进入
                </Button>
              }
            />
          )}
          {/* 退出登录 */}
          <SettingsRow
            label="退出登录"
            desc="退出当前账号"
            action={
              <Button variant="danger" size="sm" onClick={logout}>
                退出
              </Button>
            }
          />
        </div>
      </div>
    </div>
  )
}

// ── 外观 ──

function AppearanceSection({ theme, onThemeChange }: { theme: ThemeMode; onThemeChange: (m: ThemeMode) => void }) {
  return (
    <div>
      <SectionHeader icon="palette" label="外观主题" color="violet" />

      <div className="mb-6">
        <div className="text-sm font-medium text-[var(--color-text-primary)] mb-3">主题模式</div>
        <div className="grid grid-cols-3 gap-4">
          <ThemeCard
            active={theme === 'light'}
            onClick={() => onThemeChange('light')}
            label="浅色"
          >
            <div className="absolute inset-x-2 top-2 bottom-0 bg-white rounded-t-lg shadow-sm">
              <div className="p-2 space-y-1">
                <div className="w-8 h-2 bg-gray-100 rounded" />
                <div className="w-12 h-2 bg-gray-100 rounded" />
              </div>
            </div>
          </ThemeCard>
          <ThemeCard
            active={theme === 'dark'}
            onClick={() => onThemeChange('dark')}
            label="深色"
          >
            <div className="absolute inset-x-2 top-2 bottom-0 bg-[#2b2b2e] rounded-t-lg shadow-sm">
              <div className="p-2 space-y-1">
                <div className="w-8 h-2 bg-gray-600 rounded" />
                <div className="w-12 h-2 bg-gray-600 rounded" />
              </div>
            </div>
          </ThemeCard>
          <ThemeCard
            active={theme === 'system'}
            onClick={() => onThemeChange('system')}
            label="跟随系统"
          >
            <div className="absolute inset-0 bg-gradient-to-br from-white via-gray-100 to-gray-800 opacity-50" />
            <div className="absolute inset-0 flex items-center justify-center">
              <Icon name="brightness_auto" variant="filled" className="text-gray-400 text-3xl" />
            </div>
          </ThemeCard>
        </div>
      </div>
    </div>
  )
}

// ── 关于 ──

function AboutSection({ info }: { info: SystemInfo | null }) {
  return (
    <div>
      <SectionHeader icon="info" label="系统信息" color="brand" />
      {info ? (
        <div className="space-y-4">
          <div className="rounded-xl border border-[var(--color-border-subtle)] divide-y divide-[var(--color-border-subtle)] overflow-hidden">
            <InfoItem icon="dns" label="主机名" value={info.hostName || '-'} />
            <InfoItem icon="computer" label="操作系统" value={info.osVersion || '-'} />
            <InfoItem icon="code" label=".NET 版本" value={info.dotNetVersion || '-'} />
            <InfoItem icon="language" label="平台" value={info.isLinux ? 'Linux' : 'Windows / macOS'} />
          </div>
        </div>
      ) : (
        <p className="text-sm text-[var(--color-text-tertiary)]">加载中…</p>
      )}
    </div>
  )
}

// ── 子组件 ──

function SectionHeader({ icon, label, color }: { icon: string; label: string; color: 'brand' | 'blue' | 'violet' }) {
  const colorMap = {
    brand: 'bg-[var(--color-brand-50)] text-[var(--color-brand-500)] dark:bg-[var(--color-brand-900)]/40 dark:text-[var(--color-brand-300)]',
    blue: 'bg-blue-100 text-blue-600 dark:bg-blue-900/40 dark:text-blue-400',
    violet: 'bg-violet-100 text-violet-600 dark:bg-violet-900/40 dark:text-violet-400',
  }

  return (
    <h3 className="text-lg font-bold text-[var(--color-text-primary)] mb-6 flex items-center">
      <span className={cn('p-1 rounded mr-3', colorMap[color])}>
        <Icon name={icon} variant="filled" size="lg" />
      </span>
      {label}
    </h3>
  )
}

function SettingsRow({ label, desc, action }: { label: string; desc?: string; action: React.ReactNode }) {
  return (
    <div className="flex items-center justify-between py-3">
      <div>
        <div className="text-sm font-medium text-[var(--color-text-primary)]">{label}</div>
        {desc && <div className="text-xs text-[var(--color-text-tertiary)] mt-0.5">{desc}</div>}
      </div>
      {action}
    </div>
  )
}

function ThemeCard({ active, onClick, children, label }: {
  active: boolean
  onClick: () => void
  children: React.ReactNode
  label: string
}) {
  return (
    <button onClick={onClick} className="cursor-pointer group relative text-left">
      <div
        className={cn(
          'h-24 rounded-xl border-2 overflow-hidden relative hover:shadow-md transition-all',
          active ? 'border-primary' : 'border-transparent bg-[var(--color-surface-2)]',
        )}
      >
        {children}
        {active && (
          <div className="absolute right-2 bottom-2 text-primary">
            <Icon name="check_circle" variant="filled" size="xl" />
          </div>
        )}
      </div>
      <span className={cn(
        'block text-center text-xs mt-2 font-medium',
        active ? 'text-primary' : 'text-[var(--color-text-secondary)]',
      )}>
        {label}
      </span>
    </button>
  )
}

function InfoItem({ icon, label, value }: { icon: string; label: string; value: string }) {
  return (
    <div className="flex items-start gap-3 px-4 py-3">
      <Icon name={icon} size="base" className="text-[var(--color-text-tertiary)] mt-0.5 shrink-0" />
      <span className="text-sm text-[var(--color-text-secondary)] w-24 shrink-0">{label}</span>
      <span className="text-sm text-[var(--color-text-primary)] break-all">
        {value || <span className="text-[var(--color-text-muted)]">—</span>}
      </span>
    </div>
  )
}
