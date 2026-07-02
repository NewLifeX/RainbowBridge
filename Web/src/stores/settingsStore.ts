import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import i18n from '@/lib/i18n'

export type ThemeMode = 'light' | 'dark' | 'system'

export interface UserSettings {
  theme: ThemeMode
  language: string
}

interface SettingsState extends UserSettings {
  _loaded: boolean
  load: () => void
  update: (partial: Partial<UserSettings>) => void
}

function applyTheme(theme: ThemeMode) {
  const root = document.documentElement
  root.classList.add('theme-transitioning')
  if (theme === 'dark') {
    root.classList.add('dark')
  } else if (theme === 'light') {
    root.classList.remove('dark')
  } else {
    const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches
    root.classList.toggle('dark', prefersDark)
  }
  setTimeout(() => root.classList.remove('theme-transitioning'), 400)
}

const defaults: UserSettings = {
  theme: 'system',
  language: 'zh',
}

export const useSettingsStore = create<SettingsState>()(
  persist(
    (set, get) => ({
      ...defaults,
      _loaded: false,

      load: () => {
        if (get()._loaded) return
        applyTheme(get().theme)
        set({ _loaded: true })
      },

      update: (partial) => {
        if (partial.theme) {
          applyTheme(partial.theme)
        }
        if (partial.language) {
          i18n.changeLanguage(partial.language)
        }
        set((s) => ({ ...s, ...partial }))
      },
    }),
    {
      name: 'rainbow-settings',
      partialize: (state) => ({
        theme: state.theme,
        language: state.language,
      }),
      onRehydrateStorage: () => (state) => {
        applyTheme(state?.theme ?? defaults.theme)
      },
    },
  ),
)

// 监听系统主题变化
if (typeof window !== 'undefined') {
  window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
    if (useSettingsStore.getState().theme === 'system') applyTheme('system')
  })
}
