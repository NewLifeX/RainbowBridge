const BASE = '/api';

async function get<T>(path: string): Promise<T> { const res = await fetch(BASE + path); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function post<T>(path: string, body?: unknown): Promise<T> { const res = await fetch(BASE + path, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: body ? JSON.stringify(body) : undefined }); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function put<T>(path: string, body: unknown): Promise<T> { const res = await fetch(BASE + path, { method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }); if (!res.ok) throw new Error(res.statusText); return res.json(); }
async function del(path: string): Promise<void> { const res = await fetch(BASE + path, { method: 'DELETE' }); if (!res.ok) throw new Error(res.statusText); }

// ── 系统 ──
export function getSystemStats() { return get<SystemStats>('/system/stats'); }
export function getSystemInfo() { return get<SystemInfo>('/system/info'); }
export function getTraffic() { return get<TrafficItem[]>('/system/traffic'); }

// ── 设备 ──
export function getDevices() { return get<Device[]>('/devices'); }
export function getOnlineDevices() { return get<Device[]>('/devices/online'); }
export function updateName(mac: string, name: string) { return put(`/devices/${mac}/name`, { name }); }
export function blockDevice(mac: string) { return post(`/devices/${mac}/block`); }
export function unblockDevice(mac: string) { return post(`/devices/${mac}/unblock`); }
export function updateDeviceDetail(id: number, detail: { memberId?: number; kind?: number; groupId?: number; staticIp?: boolean; remark?: string }) { return put(`/devices/${id}/detail`, detail); }

// ── 设备分组 ──
export function getDeviceGroups() { return get<DeviceGroup[]>('/device-groups'); }
export function addDeviceGroup(group: { name: string; parentId?: number }) { return post('/device-groups', group); }
export function deleteDeviceGroup(id: number) { return del(`/device-groups/${id}`); }

// ── 多 WAN ──
export function getWanInterfaces() { return get<WanInterface[]>('/wan'); }

// ── PPPoE ──
export function getPppoeStatus() { return get<PppoeStatus>('/pppoe/status'); }
export function connectPppoe() { return post('/pppoe/connect'); }
export function disconnectPppoe() { return post('/pppoe/disconnect'); }
export function getPppoeAccounts() { return get<PppoeAccount[]>('/pppoe/account'); }
export function addPppoeAccount(acc: { interfaceName: string; username: string; password: string }) { return post('/pppoe/account', acc); }
export function deletePppoeAccount(id: number) { return del(`/pppoe/account/${id}`); }

// ── DHCP ──
export function getDhcpPools() { return get<DhcpPool[]>('/dhcp'); }
export function getDhcpBindings() { return get<DhcpBinding[]>('/dhcp-bindings'); }
export function addDhcpBinding(binding: { mac: string; ip: string; hostName?: string }) { return post('/dhcp-bindings', binding); }
export function deleteDhcpBinding(id: number) { return del(`/dhcp-bindings/${id}`); }

// ── DNS ──
export function getDnsRules() { return get<DnsRule[]>('/dns/rules'); }
export function addDnsRule(rule: { domain: string; ip: string; kind?: number }) { return post('/dns/rules', rule); }
export function updateDnsRule(id: number, rule: { domain?: string; ip?: string; kind?: number }) { return put(`/dns/rules/${id}`, rule); }
export function deleteDnsRule(id: number) { return del(`/dns/rules/${id}`); }
export function getDnsBlacklist() { return get<DnsBlacklistItem[]>('/dns/blacklist'); }
export function getDnsBlockStats() { return get<DnsBlockCategory[]>('/dns/blacklist/categories'); }
export function addDnsBlacklist(item: { domain: string; category?: string }) { return post('/dns/blacklist', item); }
export function deleteDnsBlacklist(id: number) { return del(`/dns/blacklist/${id}`); }

// ── 防火墙 ──
export function getFirewallRules() { return get<FirewallRule[]>('/firewall/rules'); }
export function addFirewallRule(rule: FirewallRule) { return post('/firewall/rules', rule); }
export function deleteFirewallRule(id: number) { return del(`/firewall/rules/${id}`); }
export function saveFirewallRules() { return post('/firewall/save'); }

// ── 类型定义 ──
export interface SystemStats { cpuUsage: number; memoryUsage: number; diskUsage: number; uptimeSeconds: number; connectionCount: number; rxSpeed: number; txSpeed: number; }
export interface SystemInfo { os: string; hostName: string; kernelVersion: string; isLinux: boolean; }
export interface TrafficItem { name: string; rxSpeed: number; txSpeed: number; rxBytes: number; txBytes: number; }
export interface Device { id: number; mac: string; ip: string; hostName: string; name: string; online: boolean; enable: boolean; staticIP: boolean; lastOnline: string; vendor?: string; kind?: number; owner?: string; groupID?: number; }
export interface DeviceGroup { id: number; name: string; parentId: number; remark?: string; }
export interface WanInterface { id: number; name: string; kind: number; ip: string; gateway: string; weight: number; isDefault: boolean; enable: boolean; rxSpeed: number; txSpeed: number; }
export interface PppoeStatus { connected: boolean; interfaceName: string; ip: string; uptime: number; }
export interface PppoeAccount { id: number; interfaceName: string; username: string; enable: boolean; }
export interface DhcpPool { id: number; interfaceName: string; startIp: string; endIp: string; gateway: string; dns: string; enable: boolean; }
export interface DhcpBinding { id: number; mac: string; ip: string; hostName: string; enable: boolean; }
export interface DnsRule { id: number; domain: string; ip: string; kind: number; enable: boolean; }
export interface DnsBlacklistItem { id: number; domain: string; category: string; source: string; enable: boolean; }
export interface DnsBlockCategory { category: string; count: number; }
export interface FirewallRule { id: number; kind: number; protocol: string; extPort: number; intIP: string; intPort: number; enable: boolean; }
