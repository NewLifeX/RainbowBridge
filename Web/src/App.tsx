import { useState, useEffect, createContext, useContext } from 'react'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { AppLayout } from './components/layout/AppLayout'
import { AppSkeleton } from './components/common/AppSkeleton'
import { useSettingsStore } from './stores/settingsStore'
import { fetchUserProfile, logout, type UserProfile } from './lib/api'
import { Dashboard } from './pages/Dashboard'
import { Devices } from './pages/Devices'
import { WanPage } from './pages/WanPage'
import { NetworkPage } from './pages/NetworkPage'
import { FirewallPage } from './pages/FirewallPage'
import { FamilyPage } from './pages/FamilyPage'
import { PppoePage } from './pages/PppoePage'
import { DhcpPage } from './pages/DhcpPage'
import { DnsPage } from './pages/DnsPage'
import { SettingsPage } from './pages/SettingsPage'
import { MembersPage } from './pages/MembersPage'
import { StatsPage } from './pages/StatsPage'
import { DeviceStatsPage } from './pages/DeviceStatsPage'
import { InterfaceStatsPage } from './pages/InterfaceStatsPage'
import { MemberStatsPage } from './pages/MemberStatsPage'
import { LogPage } from './pages/LogPage'
import { DiagnosticPage } from './pages/DiagnosticPage'
import { IPv6Page } from './pages/IPv6Page'
import { VlanPage } from './pages/VlanPage'
import { StaticRoutePage } from './pages/StaticRoutePage'
import { WireGuardPage } from './pages/WireGuardPage'
import { OpenVpnPage } from './pages/OpenVpnPage'
import { QosPage } from './pages/QosPage'
import { Connections } from './pages/Connections'
import { DnsQueryLogPage } from './pages/DnsQueryLogPage'
import { DnsResolutionPage } from './pages/DnsResolutionPage'

// ── Auth Context ──

interface AuthState {
  user: UserProfile | null
  loading: boolean
  isAdmin: boolean
}

const AuthContext = createContext<AuthState>({ user: null, loading: true, isAdmin: false })
export const useAuth = () => useContext(AuthContext)

// ── App ──

export default function App() {
  const [user, setUser] = useState<UserProfile | null>(null)
  const [loading, setLoading] = useState(true)
  const loadSettings = useSettingsStore((s) => s.load)

  useEffect(() => {
    loadSettings()
  }, [loadSettings])

  useEffect(() => {
    // 刚从登录页回来，清除重定向标记避免循环
    sessionStorage.removeItem('_rainbow_redirecting')

    fetchUserProfile()
      .then((profile: UserProfile) => {
        if (profile.isGuest) {
          // 未登录，跳转到 Cube 登录页
          const returnUrl = encodeURIComponent(window.location.origin + '/')
          window.location.href = `/Admin/User/Login?r=${returnUrl}`
          return
        }
        setUser(profile)
        setLoading(false)
      })
      .catch(() => {
        setLoading(false)
      })
  }, [])

  const isAdmin = user?.roles?.some((r: { name: string; isSystem: boolean }) => r.isSystem) ?? false

  if (loading) return <AppSkeleton />

  return (
    <AuthContext.Provider value={{ user, loading, isAdmin }}>
      <BrowserRouter>
        <AppLayout userProfile={user} onLogout={logout}>
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/devices" element={<Devices />} />
            <Route path="/network" element={<NetworkPage />} />
            <Route path="/network/wan" element={<WanPage />} />
            <Route path="/network/pppoe" element={<PppoePage />} />
            <Route path="/network/dhcp" element={<DhcpPage />} />
            <Route path="/network/ipv6" element={<IPv6Page />} />
            <Route path="/network/vlan" element={<VlanPage />} />
            <Route path="/network/routes" element={<StaticRoutePage />} />
            <Route path="/network/wireguard" element={<WireGuardPage />} />
            <Route path="/network/openvpn" element={<OpenVpnPage />} />
            <Route path="/network/qos" element={<QosPage />} />
            <Route path="/network/connections" element={<Connections />} />
            <Route path="/firewall" element={<FirewallPage />} />
            <Route path="/firewall/family" element={<FamilyPage />} />
            <Route path="/firewall/dns" element={<DnsPage />} />
            <Route path="/dns/query-logs" element={<DnsQueryLogPage />} />
            <Route path="/dns/resolutions" element={<DnsResolutionPage />} />
            <Route path="/members" element={<MembersPage />} />
            <Route path="/stats" element={<StatsPage />} />
            <Route path="/stats/devices" element={<DeviceStatsPage />} />
            <Route path="/stats/interfaces" element={<InterfaceStatsPage />} />
            <Route path="/stats/members" element={<MemberStatsPage />} />
            <Route path="/settings" element={<SettingsPage />} />
            <Route path="/logs" element={<LogPage />} />
            <Route path="/diagnostics" element={<DiagnosticPage />} />
            {/* 旧路径重定向（兼容旧书签） */}
            <Route path="/wan" element={<Navigate to="/network/wan" replace />} />
            <Route path="/wan/network" element={<Navigate to="/network" replace />} />
            <Route path="/wan/pppoe" element={<Navigate to="/network/pppoe" replace />} />
            <Route path="/wan/dhcp" element={<Navigate to="/network/dhcp" replace />} />
            <Route path="/wan/ipv6" element={<Navigate to="/network/ipv6" replace />} />
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </AppLayout>
      </BrowserRouter>
    </AuthContext.Provider>
  )
}