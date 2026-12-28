import { InjectionToken } from '@angular/core';

/**
 * Where the Fortune API listens. Until the server is deployed, the API runs on the developer's machine
 * (backend/README.md). The same address is listed in connect-src in src-tauri/tauri.conf.json, or the
 * desktop app may not call it.
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:5299',
});
