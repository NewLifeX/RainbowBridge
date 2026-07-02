import { useEffect, useState } from 'react'
import { Button, Badge } from '@/components/atoms'
import { DataTable, type DataColumn } from '@/components/common/DataTable'
import { getDevices, updateDeviceDetail, type Device } from '@/lib/api'
import { showToast } from '@/stores/toastStore'

export function Devices() {
  const [devices, setDevices] = useState<Device[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    getDevices().then(setDevices).catch(() => {}).finally(() => setLoading(false))
    const t = setInterval(() => getDevices().then(setDevices).catch(() => {}), 10000)
    return () => clearInterval(t)
  }, [])

  const columns: DataColumn<Device>[] = [
    {
      key: 'mac',
      label: 'MAC',
      sortable: true,
      className: 'font-mono text-xs',
      render: (d) => d.mac || '-',
    },
    {
      key: 'ip',
      label: 'IP',
      sortable: true,
      render: (d) => d.ip || '-',
    },
    {
      key: 'hostName',
      label: '主机名',
      sortable: true,
      render: (d) => d.hostName || '-',
    },
    {
      key: 'name',
      label: '别名',
      sortable: true,
      render: (d) => d.name || '-',
    },
    {
      key: 'staticIP',
      label: '静态IP',
      render: (d) => (
        <input
          type="checkbox"
          checked={d.staticIP}
          onChange={(e) => {
            updateDeviceDetail(d.id, { staticIp: e.target.checked })
              .then(() => getDevices().then(setDevices))
              .catch(() => showToast('error', '操作失败'))
          }}
          className="w-4 h-4 accent-[var(--color-brand-500)] cursor-pointer"
          title="锁定此设备IP"
        />
      ),
    },
    {
      key: 'online',
      label: '状态',
      sortable: true,
      render: (d) => (
        <div className="flex items-center gap-1.5">
          <Badge variant={d.online ? 'success' : 'default'}>
            {d.online ? '在线' : '离线'}
          </Badge>
          {!d.enable && <Badge variant="danger">已拉黑</Badge>}
        </div>
      ),
    },
  ]

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-4">
        <h1 className="text-lg font-bold text-[var(--color-text-primary)]">终端管理</h1>
        <Button variant="soft" size="sm" onClick={() => getDevices().then(setDevices)}>
          刷新
        </Button>
      </div>

      <DataTable
        data={devices}
        columns={columns}
        rowKey={(d) => d.id}
        searchFields={['mac', 'ip', 'hostName', 'name']}
        searchPlaceholder="搜索 MAC / IP / 主机名 / 别名…"
        loading={loading}
        emptyText="暂无设备数据（需在 Debian 环境运行）"
      />
    </div>
  )
}
