const BASE = '/api';

async function get<T>(path: string): Promise<T> { const res = await fetch(BASE + path); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function post<T>(path: string, body?: unknown): Promise<T> { const res = await fetch(BASE + path, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: body ? JSON.stringify(body) : undefined }); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function put<T>(path: string, body: unknown): Promise<T> { const res = await fetch(BASE + path, { method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function del(path: string): Promise<void> { const res = await fetch(BASE + path, { method: 'DELETE' }); if (!res.ok) throw new Error(res.statusText); }

export function getSystemStats() { return get<SystemStats>('/system/stats'); }
export function getTraffic() { return get<TrafficItem[]>('/system/traffic'); }
export function getDevices() { return get<Device[]>('/devices'); }
export function getOnlineDevices() { return get<Device[]>('/devices/online'); }
export function updateName(mac: string, name: string) { return put(`/devices/${mac}/name`, { name }); }
export function blockDevice(mac: string) { return post(`/devices/${mac}/block`); }
export function unblockDevice(mac: string) { return post(`/devices/${mac}/unblock`); }
export function getWanInterfaces() { return get<WanInterface[]>('/wan'); }
export function getFirewallRules() { return get<FirewallRule[]>('/firewall/rules'); }
export function addFirewallRule(rule: FirewallRule) { return post('/firewall/rules', rule); }
export function deleteFirewallRule(id: number) { return del(`/firewall/rules/${id}`); }
export function saveFirewallRules() { return post('/firewall/save'); }

export interface SystemStats { cpuUsage: number; memoryUsage: number; diskUsage: number; uptimeSeconds: number; connectionCount: number; rxSpeed: number; txSpeed: number; }
export interface TrafficItem { name: string; rxSpeed: number; txSpeed: number; rxBytes: number; txBytes: number; }
export interface Device { id: number; mac: string; ip: string; hostName: string; name: string; online: boolean; enable: boolean; lastOnline: string; vendor?: string; kind?: number; owner?: string; groupID?: number; }
export interface WanInterface { id: number; name: string; kind: number; ip: string; gateway: string; weight: number; isDefault: boolean; enable: boolean; rxSpeed: number; txSpeed: number; }
export interface FirewallRule { id: number; kind: number; protocol: string; extPort: number; intIP: string; intPort: number; enable: boolean; }
