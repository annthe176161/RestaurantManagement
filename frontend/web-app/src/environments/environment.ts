const runtimeEnv = (globalThis as { __env?: { apiUrl?: string } }).__env;

export const environment = {
  production: false,
  apiUrl: runtimeEnv?.apiUrl ?? 'http://localhost:5000'
};
