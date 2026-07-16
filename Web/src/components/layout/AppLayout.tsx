import { useState, useEffect, type ReactNode } from 'react'
import { useLocation } from 'react-router-dom'
import { cn } from '@/lib/utils'
import { Sidebar } from './Sidebar'
import { ErrorBoundary } from '@/components/common/ErrorBoundary'
import { ToastContainer } from '@/components/common/Toast'
import { useUIStore } from '@/stores/uiStore'
import type { UserProfile } from '@/lib/api'

interface AppLayoutProps {
  children: ReactNode
  userProfile?: UserProfile | null
  onLogout?: () => void
}

export function AppLayout({ children, userProfile, onLogout }: AppLayoutProps) {
  const location = useLocation()
  const sidebarCollapsed = useUIStore((s) => s.sidebarCollapsed)
  const toggleSidebar = useUIStore((s) => s.toggleSidebar)
  const [mobileOpen, setMobileOpen] = useState(false)

  // 移动端关闭侧边栏
  useEffect(() => {
    const handleResize = () => {
      if (window.innerWidth >= 768) setMobileOpen(false)
    }
    window.addEventListener('resize', handleResize)
    return () => window.removeEventListener('resize', handleResize)
  }, [])

  const handleSettingsClick = () => {
    window.location.href = '/settings'
  }

  const handleAdminClick = () => {
    window.location.href = '/admin'
  }

  return (
    <div className="h-screen flex bg-[var(--color-surface-0)] overflow-hidden">
      {/* Mobile overlay */}
      {mobileOpen && (
        <div
          className="fixed inset-0 z-30 bg-black/40 md:hidden"
          onClick={() => setMobileOpen(false)}
        />
      )}

      {/* Sidebar: desktop always visible (unless collapsed), mobile drawer */}
      <div
        className={cn(
          'fixed md:relative z-40 h-full transition-transform duration-300',
          'md:translate-x-0',
          mobileOpen ? 'translate-x-0' : '-translate-x-full',
        )}
      >
        <Sidebar
          userName={userProfile?.nickname || userProfile?.account || '用户'}
          userAvatar={userProfile?.avatar}
          collapsed={sidebarCollapsed && !mobileOpen}
          onToggle={toggleSidebar}
          onSettingsClick={handleSettingsClick}
          onAdminClick={handleAdminClick}
          onLogout={onLogout}
        />
      </div>

      {/* Main content */}
      <div className="flex-1 flex flex-col min-w-0">
        {/* Mobile header */}
        <div className="md:hidden flex items-center gap-3 px-4 py-2 border-b border-[var(--color-border-subtle)] bg-[var(--color-surface-0)]">
          <button
            onClick={() => setMobileOpen(true)}
            className="p-1 text-[var(--color-text-secondary)] hover:text-[var(--color-text-primary)]"
          >
            <span className="material-icons-outlined text-lg">menu</span>
          </button>
          <span className="font-bold text-gradient-brand">🌈 彩虹桥</span>
        </div>

        {/* Page content - 路由变化时 key 变化触发重渲染入场动画 */}
        <main className="flex-1 overflow-y-auto custom-scrollbar px-6 py-6 max-md:px-4 max-md:py-4">
          <div key={location.pathname} className="animate-fade-in">
            <ErrorBoundary>
              {children}
            </ErrorBoundary>
          </div>
        </main>
      </div>

      <ToastContainer />
    </div>
  )
}
