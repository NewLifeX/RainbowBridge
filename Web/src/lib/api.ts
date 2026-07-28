import { showToast } from '@/stores/toastStore'

const BASE = '/api'

// ── 统一 API 响应类型（Cube WebAPI 规范） ──

/** 统一 API 响应结构 */
export interface ApiResponse<T = unknown> {
  code: number
  message?: string
  data: T
  page?: PageInfo
  stat?: Record<string, unknown>
}

/** 分页信息 */
export interface PageInfo {
  pageIndex: number
  pageSize: number
  totalCount: number
  pageCount: number
  sort?: string
  desc: boolean
}

/** 未登录时跳转到 Cube 登录页，登录完成后跳回当前地址 */
function redirectToLogin() {
  // sessionStorage 标记跨页面持久，防止 SSO 回跳后再次 401 导致无限循环
  if (sessionStorage.getItem('_rainbow_redirecting')) return
  sessionStorage.setItem('_rainbow_redirecting', 'true')
  // 如果当前是认证/SSO相关页面（如 SSO 回调），回跳首页避免编码这些路径造成循环
  const authPaths = ['/Sso/', '/sso/', '/Admin/User/Login', '/Admin/User/Logout']
  const isAuthPage = authPaths.some(p => window.location.pathname.startsWith(p))
  const targetUrl = isAuthPage ? window.location.origin + '/' : window.location.origin + window.location.pathname
  const returnUrl = encodeURIComponent(targetUrl)
  window.location.href = `/Admin/User/Login?r=${returnUrl}`
}

/** 退出登录 */
export function logout() {
  window.location.href = '/Admin/User/Logout'
}

// ── 通用 HTTP 请求 ──

interface RequestOptions extends RequestInit {
  silent?: boolean
}

async function request<T>(path: string, options?: RequestOptions): Promise<T> {
  const silent = options?.silent ?? false
  let res: Response
  try {
    const isFormData = options?.body instanceof FormData
    const { silent: _silent, ...fetchOptions } = options ?? {}
    res = await fetch(`${BASE}${path}`, {
      ...fetchOptions,
      credentials: 'include',
      headers: isFormData
        ? { ...(fetchOptions?.headers as Record<string, string>) }
        : { 'Content-Type': 'application/json', ...fetchOptions?.headers },
    })
  } catch {
    if (!silent) showToast('error', '无法连接到服务器，请检查网络连接或稍后重试')
    throw new Error('Network error: server unreachable')
  }

  if (!res.ok) {
    if (!silent) console.error(`[API] ${options?.method || 'GET'} ${path} → ${res.status}`, await res.clone().text())
    if (res.status === 401) {
      redirectToLogin()
      throw new Error('Unauthorized')
    }
    if (res.status === 403) {
      if (!silent) showToast('warning', '无权限访问该资源')
      throw new Error('Forbidden')
    }
    if (res.status === 404) {
      if (!silent) showToast('error', '请求的资源不存在')
      throw new Error('Not found')
    }
    if (res.status >= 500) {
      if (!silent) {
        try {
          const body = await res.clone().json()
          const serverMsg = body?.message || ''
          showToast('error', serverMsg || '服务器内部错误')
        } catch {
          showToast('error', '服务器内部错误，请稍后重试')
        }
      }
      throw new Error(`Server error (${res.status})`)
    }
    if (!silent) {
      try {
        const body = await res.clone().json()
        const msg = typeof body === 'string' ? body : (body?.message || body?.title || '')
        showToast('error', msg || '请求参数错误')
      } catch {
        showToast('error', '请求失败')
      }
    }
    throw new Error(res.statusText)
  }

  if (res.status === 204) return undefined as T

  const text = await res.text()
  if (!text) return undefined as T
  return JSON.parse(text) as T
}

async function get<T>(path: string, options?: RequestOptions): Promise<T> { return request<T>(path, options) }
async function post<T>(path: string, body?: unknown): Promise<T> { return request<T>(path, { method: 'POST', body: body ? JSON.stringify(body) : undefined }) }
async function put<T>(path: string, body: unknown): Promise<T> { return request<T>(path, { method: 'PUT', body: JSON.stringify(body) }) }
async function del<T = void>(path: string): Promise<T> { return request<T>(path, { method: 'DELETE' }) }

/**
 * 静默 GET 请求，遇到 404/网络错误时不弹出 Toast。
 * 用于可选端点（如旧版固件不支持的接口），由调用方自行处理空结果。
 */
async function tryGet<T>(path: string, fallback?: T): Promise<T | undefined> {
  try {
    return await request<T>(path, { silent: true })
  } catch {
    return fallback
  }
}

// ── 系统 ──
export function getSystemStats() { return get<SystemStats>('/system/stats'); }
export function getSystemInfo() { return get<SystemInfo>('/system/info'); }
export function getTraffic(scope = 'auto') { return get<TrafficItem[]>(`/system/traffic?scope=${scope}`); }

// ── 设备 ──
export function getDevices(pageIndex = 1, pageSize = 20, sort?: string, desc?: boolean, groupId?: number, online?: boolean, search?: string) {
  const params = new URLSearchParams()
  params.set('pageIndex', pageIndex.toString())
  params.set('pageSize', pageSize.toString())
  if (sort) params.set('sort', sort)
  if (desc) params.set('desc', 'true')
  if (groupId != null) params.set('groupId', groupId.toString())
  if (online != null) params.set('online', online.toString())
  if (search) params.set('search', search)
  return get<ApiResponse<Device[]>>(`/devices?${params}`)
}
export function getOnlineDevices() { return get<ApiResponse<Device[]>>('/devices/online'); }
export function updateName(mac: string, name: string) { return put(`/devices/${mac}/name`, { name }); }
export function blockDevice(mac: string) { return post(`/devices/${mac}/block`); }
export function unblockDevice(mac: string) { return post(`/devices/${mac}/unblock`); }

// ── 家庭管控 ──
export function setFamilySchedule(mac: string, schedule: string, weekDays?: number) { return post<{ success: boolean; message: string }>('/family/schedule', { deviceMac: mac, schedule, weekDays: weekDays ?? 127 }); }
export function getFamilySchedule(mac: string) { return get<{ deviceMac: string; hasSchedule: boolean; start?: string; end?: string; weekDays?: number }>(`/family/schedule/${mac}`); }
export function removeFamilySchedule(mac: string) { return del(`/family/schedule/${mac}`); }
export function familyBlockDevice(mac: string) { return post<{ success: boolean; message: string }>('/family/block', { deviceMac: mac }); }
export function familyUnblockDevice(mac: string) { return post<{ success: boolean; message: string }>('/family/unblock', { deviceMac: mac }); }
export function familyReward(mac: string, minutes: number) { return post<{ success: boolean; message: string }>('/family/reward', { deviceMac: mac, minutes }); }
export function getDevice(id: number) { return get<Device>(`/devices/${id}`); }
export function getDeviceTraffic() { return get<Record<string, { rxBytes: number; txBytes: number; connCount: number; ip: string }>>('/devices/traffic'); }
export function updateDeviceDetail(id: number, detail: { name?: string; ip?: string; memberId?: number; kind?: number; icon?: string; groupId?: number; staticIp?: boolean; remark?: string; dailyQuotaMinutes?: number }) { return put(`/devices/${id}/detail`, detail); }

// ── 设备刷新 ──
/** 获取/刷新本机 Rainbow 服务器设备信息 */
export function getSelfDevice() { return get<Device>('/devices/self'); }
/** 触发全量终端刷新（ARP 采集 + 本机注册），返回设备分页列表 */
export function refreshDevices(pageIndex = 1, pageSize = 20, sort?: string, desc?: boolean, groupId?: number, online?: boolean, search?: string) {
  const params = new URLSearchParams()
  params.set('pageIndex', pageIndex.toString())
  params.set('pageSize', pageSize.toString())
  if (sort) params.set('sort', sort)
  if (desc) params.set('desc', 'true')
  if (groupId != null) params.set('groupId', groupId.toString())
  if (online != null) params.set('online', online.toString())
  if (search) params.set('search', search)
  return post<ApiResponse<Device[]>>(`/devices/refresh?${params}`)
}

/** 获取各分组设备统计明细（在线/离线/拉黑） */
export function getDeviceGroupStats() { return get<DeviceGroupStats>('/devices/group-stats'); }

// ── OUI 厂商库 ──
/** 触发 OUI 厂商数据库在线更新（IEEE 源） */
export function updateOuiDatabase() { return post<{ success: boolean; count: number; message: string }>('/devices/oui/update'); }
/** 触发 OUI 厂商数据库在线更新（NewLife 源） */
export function updateOuiDatabaseFromNewLife() { return post<{ success: boolean; count: number; message: string }>('/devices/oui/update-newlife'); }
/** 获取 OUI 厂商库统计信息 */
export function getOuiStats() { return get<{ totalCount: number; embeddedCount: number; dbCount: number; lastUpdateTime: string | null; lastUpdateMessage: string | null }>('/devices/oui/stats'); }

export interface DeviceGroupStats {
  groups: { groupId: number; name: string; online: number; offline: number; blocked: number; total: number }[]
  ungrouped: { online: number; offline: number; blocked: number; total: number }
  global: { online: number; offline: number; blocked: number; total: number }
}

// ── 设备分组 ──
export function getDeviceGroups() { return get<ApiResponse<DeviceGroup[]>>('/device-groups'); }
export function addDeviceGroup(group: { name: string; parentId?: number }) { return post('/device-groups', group); }
export function deleteDeviceGroup(id: number) { return del(`/device-groups/${id}`); }
export function updateDeviceGroup(id: number, group: { name?: string; parentId?: number }) { return put(`/device-groups/${id}`, group); }

// ── 多 WAN ──
export function getWanInterfaces() { return get<ApiResponse<WanInterface[]>>('/wan'); }
export function addWanInterface(data: { name: string; kind: number; ip?: string; gateway?: string; weight?: number; displayName?: string }) { return post<{ success: boolean; id: number }>('/wan', data); }
export function updateWanInterface(id: number, data: { name?: string; kind?: number; ip?: string; gateway?: string; weight?: number; enable?: boolean; displayName?: string }) { return put<{ success: boolean }>(`/wan/${id}`, data); }
export function deleteWanInterface(id: number) { return del<{ success: boolean }>(`/wan/${id}`); }

// ── PPPoE ──
export function getPppoeStatus() { return get<PppoeStatus>('/pppoe/status'); }
export function connectPppoe() { return post('/pppoe/connect'); }
export function disconnectPppoe() { return post('/pppoe/disconnect'); }
export function getPppoeAccounts() { return get<ApiResponse<PppoeAccount[]>>('/pppoe/account'); }
export function addPppoeAccount(acc: { name: string; password: string; interface_: string; enable?: boolean }) { return post('/pppoe/account', { ...acc, interface: acc.interface_ }); }
export function deletePppoeAccount(id: number) { return del(`/pppoe/account/${id}`); }
export function scanPppoeConfig() { return post<{ success: boolean; count: number }>('/pppoe/scan'); }

// ── DHCP ──
export function getDhcpPools() { return get<ApiResponse<DhcpPool[]>>('/dhcp'); }
export function getDhcpBindings() { return get<ApiResponse<DhcpBinding[]>>('/dhcp-bindings'); }
export function scanDhcpSystem() { return post<{ success: boolean; poolsAdded: number; poolsUpdated: number; bindingsAdded: number; bindingsUpdated: number }>('/dhcp/scan'); }
export function addDhcpBinding(binding: { mac: string; ip: string; hostName?: string }) { return post('/dhcp-bindings', binding); }
export function bulkImportDhcpBindings(bindings: Array<{ mac: string; ip: string; hostName?: string }>) { return post<{ success: boolean; added: number; skipped: number; total: number }>('/dhcp-bindings/bulk', bindings); }
export function updateDhcpBinding(id: number, data: { mac?: string; ip?: string; hostName?: string; authStatus?: number; enable?: boolean }) { return put<{ success: boolean }>(`/dhcp-bindings/${id}`, data); }
export function deleteDhcpBinding(id: number) { return del(`/dhcp-bindings/${id}`); }
export function applyDhcpConfig(poolIds?: number[], bindingIds?: number[]) { return post<{ success: boolean }>('/dhcp/apply', { poolIds, bindingIds }); }

// ── DNS ──
export function getDnsRules() { return get<ApiResponse<DnsRule[]>>('/dns/rules'); }
export function addDnsRule(rule: { domain: string; ip: string; kind?: number }) { return post('/dns/rules', rule); }
export function updateDnsRule(id: number, rule: { domain?: string; ip?: string; kind?: number }) { return put(`/dns/rules/${id}`, rule); }
export function deleteDnsRule(id: number) { return del(`/dns/rules/${id}`); }
export function applyDnsRules(ids?: number[]) { return post<{ success: boolean }>('/dns/apply', { ids }); }
export function getDnsBlacklist(pageIndex = 1, pageSize = 20) {
  return get<ApiResponse<DnsBlacklistItem[]>>(`/dns/blacklist?pageIndex=${pageIndex}&pageSize=${pageSize}`);
}
export function getDnsBlockStats() { return get<ApiResponse<DnsBlockCategory[]>>('/dns/blacklist/categories'); }
export function getDnsBlockDetailedStats(top?: number) { return get<DnsBlockDetailedStats>(`/dns/blacklist/stats${top ? `?top=${top}` : ''}`); }
export function addDnsBlacklist(item: { domain: string; category?: string }) { return post('/dns/blacklist', item); }
export function deleteDnsBlacklist(id: number) { return del(`/dns/blacklist/${id}`); }

// ── DNS 儿童模式 ──
export function getChildrenMode() { return get<{ enabled: boolean; whitelistRuleCount: number }>('/dns/children-mode'); }
export function toggleChildrenMode(enable: boolean) { return post<{ success: boolean; enabled: boolean }>('/dns/children-mode', { enable }); }
export function getDnsWhitelist() { return get<ApiResponse<DnsRule[]>>('/dns/whitelist'); }
export function addDnsWhitelist(rule: { domain: string; ip: string }) { return post('/dns/whitelist', rule); }

// ── DNS 查询日志 ──
export interface DnsQueryLog {
  id: number
  queryTime: string
  clientIP: string
  domain: string
  queryType: string
  replyIP?: string
  replyCode?: string
}
export function getDnsQueryLogs(params: { pageIndex?: number; pageSize?: number; start?: string; end?: string; clientIp?: string; domain?: string }) {
  const qs = new URLSearchParams()
  if (params.pageIndex) qs.set('pageIndex', params.pageIndex.toString())
  if (params.pageSize) qs.set('pageSize', params.pageSize.toString())
  if (params.start) qs.set('start', params.start)
  if (params.end) qs.set('end', params.end)
  if (params.clientIp) qs.set('clientIp', params.clientIp)
  if (params.domain) qs.set('domain', params.domain)
  return get<ApiResponse<DnsQueryLog[]>>(`/dns/query-logs?${qs}`)
}

// ── DNS 解析表 ──
export interface DnsResolution {
  id: number
  domain: string
  ip: string
  queryType: string
  lastSeen: string
  hitCount: number
}
export function getDnsResolutions(params: { pageIndex?: number; pageSize?: number; domain?: string; ip?: string }) {
  const qs = new URLSearchParams()
  if (params.pageIndex) qs.set('pageIndex', params.pageIndex.toString())
  if (params.pageSize) qs.set('pageSize', params.pageSize.toString())
  if (params.domain) qs.set('domain', params.domain)
  if (params.ip) qs.set('ip', params.ip)
  return get<ApiResponse<DnsResolution[]>>(`/dns/resolutions?${qs}`)
}

// ── 防火墙 ──
export function getFirewallRules() { return get<ApiResponse<FirewallRule[]>>('/firewall/rules'); }
export function addFirewallRule(rule: FirewallRule) { return post('/firewall/rules', rule); }
export function deleteFirewallRule(id: number) { return del(`/firewall/rules/${id}`); }
export function saveFirewallRules() { return post('/firewall/save'); }
export function scanFirewallRules() { return post<FirewallScanResult>('/firewall/scan'); }
export function getFirewallScanStatus() { return get<FirewallScanResult>('/firewall/scan/status'); }

export interface FirewallScanResult {
  success: boolean
  scanTime: string
  totalFound: number
  inserted: number
  updated: number
  dbTotal: number
  errorMessage?: string
  summary?: string
}

// ── 用户认证 ──

export interface UserProfile {
  nickname: string
  account: string
  avatar?: string
  role?: string
  roles?: Array<{ name: string; isSystem: boolean }>
  isGuest?: boolean
}

export function fetchUserProfile() { return get<UserProfile>('/user/profile') }

// ── 在线升级 ──

export interface UpgradeStatus {
  currentVersion: string
  latestVersion: string | null
  server: string
  channel: string
  lastCheck: string
  status: string
}

export interface UpgradeCheckResult {
  hasUpdate: boolean
  currentVersion: string
  latestVersion: string | null
  updateTime: string
  fileName: string | null
  fileUrl: string | null
}

export interface UpgradeInstallResult {
  success: boolean
  message: string
  needRestart: boolean
}

export function getUpgradeStatus() { return get<UpgradeStatus>('/upgrade/status') }
export function checkUpgrade() { return post<UpgradeCheckResult>('/upgrade/check') }
export function installUpgrade() { return post<UpgradeInstallResult>('/upgrade/install') }

// ── 网络概览（Windows/Linux 通用） ──
export function getNetworkOverview(scope = 'auto') { return get<NetworkOverview>(`/network/overview?scope=${scope}`); }
export function getNetworkInterfaces(scope = 'auto') { return get<InterfaceDetail[]>(`/network/interfaces?scope=${scope}`); }
export function getNetworkRoutes() { return get<RouteInfo[]>('/network/routes'); }
export function getNetworkTraffic(scope = 'auto') { return get<NetworkStats[]>(`/network/traffic?scope=${scope}`); }

export interface NetworkStats {
  interfaceName: string
  rxBytes: number
  txBytes: number
  rxSpeed: number
  txSpeed: number
}

export interface InterfaceDetail {
  name: string
  displayName?: string
  mac: string
  status: string
  speedMbps: number
  isPhysical: boolean
  role: number  // 0=Unknown 1=WAN 2=LAN 3=Management
  /** JSON 字段名来自后端 PascalCase→camelCase 如 iPv4Addresses */
  iPv4Addresses: string[]
  iPv6Addresses: string[]
  gateway: string | null
  dnsServers: string[]
  dhcpEnabled: boolean
  dhcpServer: string | null
  dhcpLeaseObtained: string | null
  dhcpLeaseExpires: string | null
  rxBytes: number
  txBytes: number
  rxSpeed: number
  txSpeed: number
}

export interface NetworkOverview {
  interfaces: InterfaceDetail[]
  routes: RouteInfo[]
  hostName: string
  dnsResolvers: string[]
}

export interface RouteInfo {
  network: string
  gateway: string
  interfaceName: string
  metric: number
  isDefault: boolean
  source: string
}

// ── 用户管理 (Member) ──

export interface Member { id: number; name: string; displayName: string; mobile: string; role: string; monthlyQuota: number; enable: boolean; deviceCount?: number }
export interface MemberCompareItem { memberId: number; name: string; displayName: string; role: string; totalRxBytes: number; totalTxBytes: number; totalOnlineSeconds: number; totalBlockedCount: number; maxDeviceCount: number; deviceCount: number; monthlyQuota: number; }

export function getMembers() { return get<ApiResponse<Member[]>>('/members') }
export function getMemberCompare(days?: number) { return get<MemberCompareItem[]>(`/members/compare${days ? `?days=${days}` : ''}`) }
export function addMember(m: { name: string; displayName?: string; mobile?: string; role?: string }) { return post<Member>('/members', m) }
export function updateMember(id: number, m: { name?: string; displayName?: string; mobile?: string; role?: string; monthlyQuota?: number }) { return put<Member>(`/members/${id}`, m) }
export function deleteMember(id: number) { return del(`/members/${id}`) }

// ── 操作日志 ──

export interface NetworkLog {
  id: number
  action: string
  command: string
  arguments: string
  exitCode: number
  success: boolean
  elapsed: number
  createTime: string
  stdout?: string
  stderr?: string
}

export function getLogs(action?: string, pageIndex = 1, pageSize = 50, sort?: string, desc?: boolean) {
  const params = new URLSearchParams()
  if (action) params.set('action', action)
  params.set('pageIndex', pageIndex.toString())
  params.set('pageSize', pageSize.toString())
  if (sort) params.set('sort', sort)
  if (desc) params.set('desc', 'true')
  return get<ApiResponse<NetworkLog[]>>(`/logs?${params}`)
}

export function exportLogs(format: 'csv' | 'json' = 'csv', action?: string, days = 7) {
  const params = new URLSearchParams()
  if (action) params.set('action', action)
  params.set('days', days.toString())
  params.set('format', format)
  // 直接使用 fetch 获取 blob 下载
  const url = `${BASE}/logs/export?${params}`
  window.open(url, '_blank')
}

// ── 类型定义 ──
export interface SystemStats { cpuUsage: number; memoryUsage: number; diskUsage: number; uptimeSeconds: number; connectionCount: number; rxSpeed: number; txSpeed: number; }
export interface SystemInfo { os: string; hostName: string; kernelVersion: string; isLinux: boolean; platform?: string; capabilities?: Record<string, boolean>; osVersion?: string; dotNetVersion?: string; }
export interface TrafficItem { name: string; rawName?: string; rxSpeed: number; txSpeed: number; rxBytes: number; txBytes: number; }
export interface Device { id: number; mac: string; ip: string; hostName: string; name: string; online: boolean; enable: boolean; staticIP: boolean; lastOnline: string; vendor?: string; kind?: number; owner?: string; groupId?: number; memberId?: number; memberName?: string; connections?: number; rxBytes?: number; txBytes?: number; interfaceName: string; icon?: string; remark?: string; onlineTime?: number; traffic?: number; logins?: number; createTime?: string; updateTime?: string; }
export interface DeviceGroup { id: number; name: string; parentId: number; remark?: string; }
export interface WanInterface { id: number; name: string; displayName?: string; kind: number; ip: string; gateway: string; weight: number; isDefault: boolean; enable: boolean; rxSpeed: number; txSpeed: number; }
export interface PppoeStatus { isConnected: boolean; publicIp: string; connectedSeconds: number; localIp: string; remoteIp: string; interfaceName: string; }
export interface PppoeAccount { id: number; name: string; password?: string; interface_: string; serviceName?: string; autoReconnect: boolean; reconnectDelay: number; enable: boolean; connected: boolean; publicIP?: string; connectTime?: string; uptime: number; }
export interface DhcpPool { id: number; interfaceName: string; startIp: string; endIp: string; netmask?: string; gateway: string; dns: string; enable: boolean; }
export interface DhcpBinding { id: number; mac: string; ip: string; hostName: string; enable: boolean; authStatus: number; lastSyncTime?: string; lastWriteTime?: string; }
export interface DnsRule { id: number; domain: string; ip: string; kind: number; enable: boolean; lastSyncTime?: string; lastWriteTime?: string; }
export interface DnsBlacklistItem { id: number; domain: string; category: string; source: string; enable: boolean; }
export interface DnsBlockCategory { category: string; count: number; totalHits?: number; }
export interface DnsBlockDetailedStats { totalHits: number; totalRules: number; categories: Array<{ category: string; ruleCount: number; hitCount: number }>; topDomains: Array<{ domain: string; category: string; hits: number }>; }
export interface FirewallRule { id: number; kind: number; protocol: string; extPort: number; intIp: string; intPort: number; enable: boolean; chain?: string; action?: string; source?: string; description?: string; lastSyncTime?: string; lastWriteTime?: string; }

// ── IPv6 ──
export interface IPv6Info { enabled: boolean; wanAddresses: string[]; lanPrefix: string; dhcpv6Enabled: boolean; raEnabled: boolean; }
export function getIPv6Info() { return get<IPv6Info>('/ipv6') }
export function toggleIPv6(enable: boolean) { return post('/ipv6/toggle', { enable }) }

// ── VLAN ──
export interface VlanInfo { id: number; vlanId: number; parentInterface: string; ip: string; netmask: string; enable: boolean; }
export function getVlans() { return get<ApiResponse<VlanInfo[]>>('/vlan') }
export function addVlan(v: { vlanId: number; parentInterface: string; ip: string; netmask: string }) { return post('/vlan', v) }
export function deleteVlan(id: number) { return del(`/vlan/${id}`) }

// ── 静态路由 ──
export interface StaticRoute { id: number; network: string; gateway: string; interface: string; metric: number; enable: boolean; }
export function getStaticRoutes() { return get<ApiResponse<StaticRoute[]>>('/routes') }
export function addStaticRoute(r: { network: string; gateway: string; interface: string; metric: number }) { return post('/routes', r) }
export function deleteStaticRoute(id: number) { return del(`/routes/${id}`) }

// ── WireGuard ──
export interface WireGuardPeer { publicKey: string; allowedIPs: string; endpoint: string; latestHandshake: string; transferRx: number; transferTx: number; }
export interface WireGuardStatus { enabled: boolean; interface: string; listenPort: number; publicKey: string; peers: WireGuardPeer[]; }
export function getWireGuardStatus() { return get<WireGuardStatus>('/wireguard') }
export function toggleWireGuard(enable: boolean) { return post('/wireguard/toggle', { enable }) }

// ── OpenVPN ──
export interface OpenVpnStatus { enabled: boolean; clients: number; port: number; protocol: string; }
export function getOpenVpnStatus() { return get<OpenVpnStatus>('/openvpn') }
export function toggleOpenVpn(enable: boolean) { return post('/openvpn/toggle', { enable }) }
export function exportOvnConfig() { window.open(`${BASE}/openvpn/export`, '_blank') }

// ── QoS ──
export interface QosRule { id: number; name: string; interface: string; direction: string; srcIP: string; dstIP: string; protocol: string; srcPort: number; dstPort: number; bandwidthUp: number; bandwidthDown: number; ceilUp: number; ceilDown: number; queueType: string; priority: number; enable: boolean; remark: string; }
export function getQosRules() { return get<ApiResponse<QosRule[]>>('/qos/rules') }
export function addQosRule(r: Partial<QosRule>) { return post('/qos/rules', r) }
export function updateQosRule(id: number, r: Partial<QosRule>) { return put(`/qos/rules/${id}`, r) }
export function deleteQosRule(id: number) { return del(`/qos/rules/${id}`) }

// ── 网络连接 ──
export interface NetworkConnection {
  id: number
  sourceIP: string
  sourcePort: number
  destIP: string
  destPort: number
  protocol: string
  status: string
  rxBytes: number
  txBytes: number
  rxPackets: number
  txPackets: number
  sourceDeviceId: number
  sourceDeviceName?: string
  destDeviceId: number
  destDeviceName?: string
  destDomain?: string
}

/** 连接列表查询响应（已包装在 ApiResponse 中） */
export interface ConnectionQueryData {
  data: NetworkConnection[]
  page: PageInfo
}

export function getConnections(params: {
  sourceIp?: string
  destIp?: string
  protocol?: string
  status?: string
  deviceId?: number
  pageIndex?: number
  pageSize?: number
  sort?: string
  desc?: boolean
}): Promise<ApiResponse<NetworkConnection[]>> {
  const sp = new URLSearchParams()
  if (params.sourceIp) sp.set('sourceIp', params.sourceIp)
  if (params.destIp) sp.set('destIp', params.destIp)
  if (params.protocol) sp.set('protocol', params.protocol)
  if (params.status) sp.set('status', params.status)
  if (params.deviceId) sp.set('deviceId', params.deviceId.toString())
  if (params.pageIndex) sp.set('pageIndex', params.pageIndex.toString())
  if (params.pageSize) sp.set('pageSize', params.pageSize.toString())
  if (params.sort) sp.set('sort', params.sort)
  if (params.desc) sp.set('desc', 'true')
  const qs = sp.toString()
  return get<ApiResponse<NetworkConnection[]>>(`/connections${qs ? `?${qs}` : ''}`)
}

// ── 负载均衡 ──
export function setLoadBalanceMode(mode: string) { return post(`/wan/balance?mode=${mode}`) }
export function triggerFailoverCheck() { return post('/wan/failover/check') }

// ── 流量统计 ──
export interface DeviceStatPoint {
  time: string
  rxBytes: number
  txBytes: number
  rxBytesMax: number
  txBytesMax: number
}

export interface DeviceStatSeries {
  deviceId: number
  deviceName: string
  data: DeviceStatPoint[]
}

export interface DeviceStatsQuery {
  deviceId?: number
  groupId?: number
  memberId?: number
  range?: 'today' | '7d' | '30d'
  granularity?: 'auto' | 'minute' | 'hour' | 'day'
}

export async function getDeviceStats(params: DeviceStatsQuery) {
  const sp = new URLSearchParams()
  if (params.deviceId) sp.set('deviceId', params.deviceId.toString())
  if (params.groupId) sp.set('groupId', params.groupId.toString())
  if (params.memberId) sp.set('memberId', params.memberId.toString())
  if (params.range) sp.set('range', params.range)
  if (params.granularity) sp.set('granularity', params.granularity)
  const qs = sp.toString()
  const res = await tryGet<ApiResponse<DeviceStatSeries[]>>(`/stats/devices${qs ? `?${qs}` : ''}`, undefined)
  return res?.data ?? []
}

// ── 设备流量明细（分页列表） ──
export interface DeviceStatDetailRecord {
  deviceId: number
  deviceName: string
  time: string
  rxBytes: number
  txBytes: number
  rxBytesMax?: number
  txBytesMax?: number
  rxPackets?: number
  txPackets?: number
  connCount?: number
  connCountMax?: number
  totalConns?: number
  ip?: string
}

export interface DeviceStatsDetailQuery extends DeviceStatsQuery {
  pageIndex?: number
  pageSize?: number
  sort?: string
  desc?: boolean
  search?: string
}

export async function getDeviceStatsDetail(params: DeviceStatsDetailQuery) {
  const sp = new URLSearchParams()
  if (params.deviceId) sp.set('deviceId', params.deviceId.toString())
  if (params.groupId) sp.set('groupId', params.groupId.toString())
  if (params.memberId) sp.set('memberId', params.memberId.toString())
  if (params.range) sp.set('range', params.range)
  if (params.granularity) sp.set('granularity', params.granularity)
  if (params.pageIndex) sp.set('pageIndex', params.pageIndex.toString())
  if (params.pageSize) sp.set('pageSize', params.pageSize.toString())
  if (params.sort) sp.set('sort', params.sort)
  if (params.desc) sp.set('desc', 'true')
  if (params.search) sp.set('search', params.search)
  const qs = sp.toString()
  return get<ApiResponse<DeviceStatDetailRecord[]>>(`/stats/devices/detail${qs ? `?${qs}` : ''}`)
}

// ── 网卡流量统计 ──
export interface InterfaceStatPoint {
  time: string
  rxBytes: number
  txBytes: number
  rxPackets: number
  txPackets: number
  rxBytesMax: number
  txBytesMax: number
  rxErrors: number
  rxDropped: number
  txErrors: number
  txDropped: number
  rxMulticast?: number
  offlineCount?: number
}

export interface InterfaceStatSeries {
  interfaceName: string
  data: InterfaceStatPoint[]
}

export interface InterfaceStatsQuery {
  interfaceName?: string
  range?: 'today' | '7d' | '30d'
  granularity?: 'auto' | 'minute' | 'hour' | 'day'
}

export async function getInterfaceStats(params: InterfaceStatsQuery) {
  const sp = new URLSearchParams()
  if (params.interfaceName) sp.set('interfaceName', params.interfaceName)
  if (params.range) sp.set('range', params.range)
  if (params.granularity) sp.set('granularity', params.granularity)
  const qs = sp.toString()
  const res = await tryGet<ApiResponse<InterfaceStatSeries[]>>(`/stats/interfaces${qs ? `?${qs}` : ''}`, undefined)
  return res?.data ?? []
}

// ── 用户流量统计 ──
export interface MemberStatPoint {
  time: string
  rxBytes: number
  txBytes: number
  rxBytesMax?: number
  txBytesMax?: number
  totalConns?: number
  dnsQueries?: number
  blockedCount?: number
  deviceCount?: number
}

export interface MemberStatSeries {
  memberId: number
  memberName: string
  data: MemberStatPoint[]
}

export interface MemberStatsQuery {
  memberId?: number
  range?: 'today' | '7d' | '30d'
  granularity?: 'auto' | 'minute' | 'hour' | 'day'
}

export async function getMemberStats(params: MemberStatsQuery) {
  const sp = new URLSearchParams()
  if (params.memberId) sp.set('memberId', params.memberId.toString())
  if (params.range) sp.set('range', params.range)
  if (params.granularity) sp.set('granularity', params.granularity)
  const qs = sp.toString()
  const res = await tryGet<ApiResponse<MemberStatSeries[]>>(`/stats/members${qs ? `?${qs}` : ''}`, undefined)
  return res?.data ?? []
}

export interface MemberStatDetailRecord {
  memberId: number
  memberName: string
  time: string
  rxBytes: number
  txBytes: number
  rxBytesMax?: number
  txBytesMax?: number
  totalConns?: number
  dnsQueries?: number
  blockedCount?: number
  deviceCount?: number
}

export interface MemberStatsDetailQuery extends MemberStatsQuery {
  pageIndex?: number
  pageSize?: number
  sort?: string
  desc?: boolean
  search?: string
}

export async function getMemberStatsDetail(params: MemberStatsDetailQuery) {
  const sp = new URLSearchParams()
  if (params.memberId) sp.set('memberId', params.memberId.toString())
  if (params.range) sp.set('range', params.range)
  if (params.granularity) sp.set('granularity', params.granularity)
  if (params.pageIndex) sp.set('pageIndex', params.pageIndex.toString())
  if (params.pageSize) sp.set('pageSize', params.pageSize.toString())
  if (params.sort) sp.set('sort', params.sort)
  if (params.desc) sp.set('desc', 'true')
  if (params.search) sp.set('search', params.search)
  const qs = sp.toString()
  return get<ApiResponse<MemberStatDetailRecord[]>>(`/stats/members/detail${qs ? `?${qs}` : ''}`)
}

// ── 仪表盘累计统计 ──
export interface StatsSummary {
  today: { rxBytes: number; txBytes: number; total: number; errors: number; dropped: number }
  yesterday: { rxBytes: number; txBytes: number; total: number }
  month: { rxBytes: number; txBytes: number; total: number }
  onlineDevices: number
}

export function getStatsSummary() {
  return tryGet<StatsSummary>('/stats/summary', undefined)
}
