import { fileURLToPath } from 'node:url'
import { mergeConfig, defineConfig, configDefaults } from 'vitest/config'
import viteConfig from './vite.config'

export default mergeConfig(
  viteConfig,
  defineConfig({
    test: {
      environment: 'jsdom',
      exclude: [...configDefaults.exclude, 'e2e/**'],
      root: fileURLToPath(new URL('./', import.meta.url)),
      coverage: {
        reporter: ['text', 'lcov'],
        include: ['src/**/*.{ts,vue}'],
        exclude: [
          'src/__tests__/**',
          '.../models/**',
          '**/*.test.ts',
          '**/*.spec.ts'
        ]
      }
    }
  }),
)
