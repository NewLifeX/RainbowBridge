import { useEffect, useState } from 'react';
import { getDevices, type Device } from '../lib/api';

export function Devices() {
  const [devices, setDevices] = useState<Device[]>([]);

  useEffect(() => {
    getDevices().then(setDevices).catch(() => {});
    const t = setInterval(() => getDevices().then(setDevices).catch(() => {}), 10000);
    return () => clearInterval(t);
  }, []);

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6">🖥️ 设备管理</h1>
      {devices.length === 0 ? (
        <div className="text-center py-20 text-gray-400">暂无设备数据（需在 Debian 环境运行）</div>
      ) : (
        <div className="glass-panel overflow-x-auto">
          <table className="w-full text-sm">
            <thead><tr className="border-b bg-gray-50"><th className="p-3 text-left">MAC</th><th className="p-3 text-left">IP</th><th className="p-3 text-left">主机名</th><th className="p-3 text-left">别名</th><th className="p-3 text-left">状态</th></tr></thead>
            <tbody>
              {devices.map(d => (
                <tr key={d.id} className="border-b hover:bg-gray-50">
                  <td className="p-3 font-mono text-xs">{d.macAddress}</td>
                  <td className="p-3">{d.ipAddress || '-'}</td>
                  <td className="p-3">{d.hostName || '-'}</td>
                  <td className="p-3">{d.alias || '-'}</td>
                  <td className="p-3">
                    <span className={`px-2 py-0.5 rounded text-xs ${d.isOnline ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                      {d.isOnline ? '在线' : '离线'}
                    </span>
                    {d.isBlocked && <span className="ml-1 px-2 py-0.5 rounded text-xs bg-red-100 text-red-700">已拉黑</span>}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}
