import { useEffect, useState } from 'react';
import { getWanInterfaces, type WanInterface } from '../lib/api';

export function WanPage() {
  const [wans, setWans] = useState<WanInterface[]>([]);

  useEffect(() => {
    getWanInterfaces().then(setWans).catch(() => {});
  }, []);

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6">🌐 多 WAN 管理</h1>
      {wans.length === 0 ? (
        <div className="text-center py-20 text-gray-400">暂无 WAN 口配置（需在 Debian 环境运行）</div>
      ) : (
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {wans.map(w => (
            <div key={w.id} className="glass-panel p-4">
              <div className="flex items-center justify-between mb-2">
                <h3 className="font-semibold">{w.name}</h3>
                <span className={`px-2 py-0.5 rounded text-xs ${w.enable ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                  {w.enable ? '启用' : '禁用'}
                </span>
              </div>
              <div className="text-sm text-gray-600 space-y-1">
                <div>类型：{wanKindLabel(w.kind)}</div>
                <div>IP：{w.ip || '-'}</div>
                <div>网关：{w.gateway || '-'}</div>
                <div>权重：{w.weight}</div>
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}

function wanKindLabel(kind: number): string {
  const map: Record<number, string> = { 0: 'DHCP', 1: 'PPPoE', 2: '静态IP' };
  return map[kind] || `类型${kind}`;
}
