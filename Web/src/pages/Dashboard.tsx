import { useEffect, useState } from 'react';
import { getSystemStats, type SystemStats } from '../lib/api';

export function Dashboard() {
  const [stats, setStats] = useState<SystemStats | null>(null);

  useEffect(() => {
    getSystemStats().then(setStats).catch(() => {});
    const t = setInterval(() => getSystemStats().then(setStats).catch(() => {}), 5000);
    return () => clearInterval(t);
  }, []);

  if (!stats) return <div className="text-center py-20 text-gray-400">加载中...</div>;

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6">📊 系统仪表盘</h1>
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-6">
        <StatCard label="CPU" value={`${stats.cpuUsage.toFixed(1)}%`} color="#5470c6" />
        <StatCard label="内存" value={`${stats.memoryUsage.toFixed(1)}%`} color="#91cc75" />
        <StatCard label="磁盘" value={`${stats.diskUsage.toFixed(1)}%`} color="#fac858" />
        <StatCard label="连接数" value={`${stats.connectionCount}`} color="#ee6666" />
      </div>
      <div className="glass-panel p-4 text-sm text-gray-500">
        运行时间：{Math.floor(stats.uptimeSeconds / 3600)} 时 {Math.floor((stats.uptimeSeconds % 3600) / 60)} 分
      </div>
    </div>
  );
}

function StatCard({ label, value, color }: { label: string; value: string; color: string }) {
  return (
    <div className="glass-panel p-4 text-center">
      <div className="text-2xl font-bold" style={{ color }}>{value}</div>
      <div className="text-sm text-gray-500 mt-1">{label}</div>
    </div>
  );
}
