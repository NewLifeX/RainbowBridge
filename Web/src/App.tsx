import { BrowserRouter, Routes, Route, Link, useLocation } from 'react-router-dom';
import { Dashboard } from './pages/Dashboard';
import { Devices } from './pages/Devices';
import { WanPage } from './pages/WanPage';
import { FirewallPage } from './pages/FirewallPage';
import { PppoePage } from './pages/PppoePage';
import { DhcpPage } from './pages/DhcpPage';
import { DnsPage } from './pages/DnsPage';
import { SettingsPage } from './pages/SettingsPage';

function Nav() {
  const loc = useLocation();
  const isActive = (p: string) => loc.pathname === p || loc.pathname.startsWith(p + '/');
  const links = [
    { to: '/', label: '仪表盘', icon: '📊' },
    { to: '/devices', label: '设备', icon: '🖥️' },
    { to: '/wan', label: '多WAN', icon: '🌐' },
    { to: '/firewall', label: '防火墙', icon: '🛡️' },
    { to: '/pppoe', label: 'PPPoE', icon: '📡' },
    { to: '/dhcp', label: 'DHCP', icon: '🔗' },
    { to: '/dns', label: 'DNS', icon: '🌍' },
    { to: '/settings', label: '设置', icon: '⚙️' },
  ];
  return (
    <nav className="flex items-center gap-2 px-4 py-3 bg-white border-b flex-wrap">
      <span className="text-lg font-bold mr-4" style={{background:'var(--gradient-brand)',WebkitBackgroundClip:'text',WebkitTextFillColor:'transparent'}}>🌈 彩虹桥</span>
      {links.map(l => (
        <Link key={l.to} to={l.to} className={`px-3 py-1 rounded-full text-sm ${isActive(l.to) ? 'text-white' : 'text-gray-600 hover:bg-gray-100'}`} style={isActive(l.to) ? {background:'var(--gradient-brand)'} : {}}>
          {l.icon} {l.label}
        </Link>
      ))}
    </nav>
  );
}

export default function App() {
  return (
    <BrowserRouter>
      <div className="min-h-screen bg-gray-50">
        <Nav />
        <div className="p-4 max-w-7xl mx-auto">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/devices" element={<Devices />} />
            <Route path="/wan" element={<WanPage />} />
            <Route path="/firewall" element={<FirewallPage />} />
            <Route path="/pppoe" element={<PppoePage />} />
            <Route path="/dhcp" element={<DhcpPage />} />
            <Route path="/dns" element={<DnsPage />} />
            <Route path="/settings" element={<SettingsPage />} />
          </Routes>
        </div>
      </div>
    </BrowserRouter>
  );
}