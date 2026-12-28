export interface MenuItem {
  readonly path: string;
  readonly labelKey: string;
  readonly icon: 'home' | 'tarot';
}

/** Only pages that exist. Each new page adds its item in its own pull request (ADR 0014). */
export const MENU_ITEMS: readonly MenuItem[] = [
  { path: '/', labelKey: 'menu.home', icon: 'home' },
  { path: '/tarot', labelKey: 'menu.tarot', icon: 'tarot' },
];
