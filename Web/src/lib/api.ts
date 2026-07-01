const BASE = '/api';

async function get<T>(path: string): Promise<T> {
  const res = await fetch(BASE + path);
  if (!res.ok) throw new Error(res.statusText);
  return res.json();
}

async function post<T>(path: string, body?: unknown): Promise<T> {
  const res = await fetch(BASE + path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: body ? JSON.stringify(body) : undefined,
  });
  if (!res.ok) throw new Error(res.statusText);
  return res.json();
}

async function put<T>(path: string, body: unknown): Promise<T> {
  const res = await fetch(BASE + path, {
    method: 'PUT',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  if (!res.ok) throw new Error(res.statusText);
  return res.json();
}

async function del(path: string): Promise<void> {
  const res = await fetch(BASE + path, { method: 'DELETE' });
  if (!res.ok) throw new Error(res.statusText);
}

// 系统
export function getSystemStats() { return get<SystemStats>('/system/stats'); }
export function getTraffic() { return get<TrafficItem[]>('/system/traffic'); }

// 设备
export function getDevices() { return get<Device[]>('/devices'); }
export function getOnlineDevices() { return get<Device[]>('/devices/online'); }
export function updateAlias(mac: string, alias: string) { return put(`/devices/${mac}/alias`, { alias }); }
export function blockDevice(mac: string) { return post(`/devices/${mac}/block`); }
export function unblockDevice(mac: string) { return post(`/devices/${mac}/unblock`); }

// WAN
export function getWanInterfaces() { return get<WanInterface[]>('/wan'); }

// DNS 黑名单统计
export function getDnsBlockStats() { return get<DnsBlockCategory[]>('/dns/blacklist/categories'); }

// 防火墙
export function getFirewallRules() { return get<FirewallRule[]>('/firewall/rules'); }
export function addFirewallRule(rule: FirewallRule) { return post('/firewall/rules', rule); }
export function deleteFirewallRule(id: number) { return del(`/firewall/rules/${id}`); }
export function saveFirewallRules() { return post('/firewall/save'); }

// 类型
export interface SystemStats {
  cpuUsage: number; memoryUsage: number; diskUsage: number;
  uptimeSeconds: number; connectionCount: number;
  memoryTotal: number; memoryUsed: number;
  rxSpeed: number; txSpeed: number;
}
export interface TrafficItem {
  name: string; rxSpeed: number; txSpeed: number;
  rxBytes: number; txBytes: number;
}
export interface Device {
  id: number; macAddress: string; ipAddress: string; hostName: string;
  alias: string; isOnline: boolean; isBlocked: boolean; lastSeen: string;
  vendor?: string; groupName?: string; ownerName?: string;
}
export interface WanInterface {
  id: number; name: string; type: string; ipv4: string; ipv6?: string;
  gateway: string; weight: number; isDefault: boolean; isEnabled: boolean;
  rxSpeed: number; txSpeed: number; totalRx: number; totalTx: number;
}
export interface DnsBlockCategory {
  category: string; count: number; totalHits: number;
}
export interface FirewallRule {
  id: number; ruleType: string; protocol: string;
  extPort: number; intIp: string; intPort: number; isEnabled: boolean;
}
