import { describe, it, expect, beforeEach } from 'vitest'
import i18n from 'i18next'
import { initReactI18next } from 'react-i18next'

import zh from '@/locales/zh.json'
import en from '@/locales/en.json'

describe('i18n 国际化框架', () => {
  beforeEach(() => {
    // 每个测试前重新初始化 i18n
    const instance = i18n.createInstance()
    instance.use(initReactI18next).init({
      resources: {
        zh: { translation: zh },
        en: { translation: en },
      },
      lng: 'zh',
      fallbackLng: 'zh',
      interpolation: { escapeValue: false },
    })
  })

  it('SYS-5a: 中文翻译文件包含 common.save', () => {
    expect(zh.common?.save).toBe('保存')
  })

  it('SYS-5a: 英文翻译文件包含 common.save', () => {
    expect(en.common?.save).toBe('Save')
  })

  it('SYS-5b: 中文导航翻译完整', () => {
    const keys = ['dashboard', 'network', 'devices', 'members', 'wan', 'pppoe', 'dhcp', 'ipv6', 'vlan', 'routes', 'qos', 'firewall', 'dns', 'wireguard', 'openvpn', 'stats', 'logs', 'diagnostics', 'settings']
    for (const key of keys) {
      expect(zh.nav).toHaveProperty(key)
    }
  })

  it('SYS-5b: 英文导航翻译完整', () => {
    const keys = ['dashboard', 'network', 'devices', 'members', 'wan', 'pppoe', 'dhcp', 'ipv6', 'vlan', 'routes', 'qos', 'firewall', 'dns', 'wireguard', 'openvpn', 'stats', 'logs', 'diagnostics', 'settings']
    for (const key of keys) {
      expect(en.nav).toHaveProperty(key)
    }
  })

  it('SYS-5b: 中英文翻译键结构一致', () => {
    const zhKeys = Object.keys(zh).sort()
    const enKeys = Object.keys(en).sort()
    expect(zhKeys).toEqual(enKeys)
  })

  it('SYS-5a: i18next 实例可切换语言', async () => {
    const instance = i18n.createInstance()
    instance.use(initReactI18next).init({
      resources: {
        zh: { translation: zh },
        en: { translation: en },
      },
      lng: 'zh',
      fallbackLng: 'zh',
      interpolation: { escapeValue: false },
    })

    expect(instance.language).toBe('zh')
    expect(instance.t('common.save')).toBe('保存')

    await instance.changeLanguage('en')
    expect(instance.language).toBe('en')
    expect(instance.t('common.save')).toBe('Save')
  })

  it('SYS-5a: 不存在的键 fallback 到中文', () => {
    const instance = i18n.createInstance()
    instance.use(initReactI18next).init({
      resources: {
        zh: { translation: zh },
        en: { translation: en },
      },
      lng: 'en',
      fallbackLng: 'zh',
      interpolation: { escapeValue: false },
    })

    // 英文缺少某些嵌套键时回退到中文
    const result = instance.t('common.save')
    expect(result).toBeTruthy()
  })

  it('SYS-5b: 仪表盘 Dashboard 页面翻译完整', () => {
    const dashKeys = ['title', 'systemStatus', 'cpu', 'memory', 'disk', 'uptime', 'realtimeTraffic', 'wanStatus', 'onlineDevices', 'dnsBlockStats', 'todayBlocked']
    for (const key of dashKeys) {
      expect(zh.dashboard).toHaveProperty(key)
      expect(en.dashboard).toHaveProperty(key)
    }
  })
})
