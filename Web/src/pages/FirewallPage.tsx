import { useEffect, useState } from 'react';
import { getFirewallRules, type FirewallRule } from '../lib/api';

export function FirewallPage() {
  const [rules, setRules] = useState<FirewallRule[]>([]);

  useEffect(() => {
    getFirewallRules().then(setRules).catch(() => {});
  }, []);

  return (
    <div>
      <h1 className="text-2xl font-bold mb-6">🛡️ 防火墙规则</h1>
      {rules.length === 0 ? (
        <div className="text-center py-20 text-gray-400">暂无规则（需在 Debian 环境运行）</div>
      ) : (
        <div className="glass-panel overflow-x-auto">
          <table className="w-full text-sm">
            <thead><tr className="border-b bg-gray-50"><th className="p-3 text-left">类型</th><th className="p-3 text-left">协议</th><th className="p-3 text-left">外部端口</th><th className="p-3 text-left">内网 IP:端口</th><th className="p-3 text-left">状态</th></tr></thead>
            <tbody>
              {rules.map(r => (
                <tr key={r.id} className="border-b hover:bg-gray-50">
                  <td className="p-3"><span className="px-2 py-0.5 rounded text-xs bg-blue-100 text-blue-700">{fwKindLabel(r.kind)}</span></td>
                  <td className="p-3">{r.protocol}</td>
                  <td className="p-3">{r.extPort}</td>
                  <td className="p-3">{r.intIP}:{r.intPort}</td>
                  <td className="p-3">
                    <span className={`px-2 py-0.5 rounded text-xs ${r.enable ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                      {r.enable ? '启用' : '禁用'}
                    </span>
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

function fwKindLabel(kind: number): string {
  const map: Record<number, string> = { 0: '端口转发', 1: 'DMZ', 2: '自定义' };
  return map[kind] || `规则${kind}`;
}
