import { fileURLToPath } from "node:url";
import { mergeConfig, defineConfig, configDefaults } from "vitest/config";
import viteConfig from "./vite.config";

export default mergeConfig(
  viteConfig,
  defineConfig({
    test: {
      environment: "jsdom",
      setupFiles: ['./src/__tests__/setup.ts'],
      root: fileURLToPath(new URL("./", import.meta.url)),
      exclude: [...configDefaults.exclude, "e2e/**"],
      coverage: {
        all: true,
        provider: 'v8', 
        reporter: ["text", "lcov"],

        include: ["src/**/*.{ts,vue}"],

        exclude: [
          "node_modules/",
          "src/__tests__/**",
          "**/*.test.ts",
          "**/*.spec.ts",

          "src/domain/models/**",

          "src/main.ts",
          "src/App.vue",
        ],
      },
    },
  }),
);
