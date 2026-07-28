import { useState, type ReactNode } from 'react'
import { useLocation } from 'react-router-dom'
import { Sidebar } from './Sidebar'
import { MobileNav } from './MobileNav'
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
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false)

  const handleSettingsClick = () => {
    window.location.href = '/settings'
  }

  const handleAdminClick = () => {
    window.location.href = '/admin'
  }

  return (
    <div className="h-screen flex bg-[var(--color-surface-0)] overflow-hidden">
      {/* Mobile full-screen nav */}
      <MobileNav
        open={mobileMenuOpen}
        onClose={() => setMobileMenuOpen(false)}
        userName={userProfile?.nickname || userProfile?.account || '用户'}
        userAvatar={userProfile?.avatar}
        isAdmin={userProfile?.roles?.some((r: { name: string; isSystem: boolean }) => r.isSystem) ?? false}
        onSettingsClick={handleSettingsClick}
        onAdminClick={handleAdminClick}
        onLogout={onLogout}
      />

      {/* Sidebar: desktop only */}
      <div className="hidden md:block md:relative z-40 h-full">
        <Sidebar
          userName={userProfile?.nickname || userProfile?.account || '用户'}
          userAvatar={userProfile?.avatar}
          collapsed={sidebarCollapsed}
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
            onClick={() => setMobileMenuOpen(true)}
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
