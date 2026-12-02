import { fileURLToPath } from "node:url";
import { defineConfig, configDefaults } from "vitest/config";
import vue from "@vitejs/plugin-vue";

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      "@": fileURLToPath(new URL("./src", import.meta.url)),
    },
  },
  test: {
    environment: "jsdom",
    setupFiles: ['./src/__tests__/setup.ts'],

    root: fileURLToPath(new URL("./", import.meta.url)),

    exclude: [...configDefaults.exclude, "e2e/**"],

    coverage: {
      provider: "istanbul",
      clean: true,
      reporter: ["text", "lcov"],

      include: ["src/**/*.{ts,vue}"],

      exclude: [
        "node_modules/",
        "src/__tests__/**",
        "**/*.test.ts",
        "**/*.spec.ts",
        "src/domain/models/**",
        "src/main.ts",
        "src/App.vue"
      ]
    }
  }
});