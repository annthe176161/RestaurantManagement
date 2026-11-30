const runtimeEnv = (globalThis as { __env?: { apiUrl?: string } }).__env;

export const environment = {
  production: true,
  apiUrl: runtimeEnv?.apiUrl ?? ''
};
