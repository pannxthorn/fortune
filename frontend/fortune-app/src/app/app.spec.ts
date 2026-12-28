import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { translocoTesting } from '../testing/transloco-testing';
import { App } from './app';
import { routes } from './app.routes';

async function renderApp(): Promise<ComponentFixture<App>> {
  TestBed.configureTestingModule({
    imports: [App, translocoTesting()],
    providers: [provideRouter(routes)],
  });
  const fixture = TestBed.createComponent(App);
  await TestBed.inject(Router).navigateByUrl('/');
  await fixture.whenStable();
  return fixture;
}

function heading(fixture: ComponentFixture<App>): string {
  const root = fixture.nativeElement as HTMLElement;
  return root.querySelector('h1')?.textContent?.trim() ?? '';
}

async function chooseLanguage(fixture: ComponentFixture<App>, label: string): Promise<void> {
  const root = fixture.nativeElement as HTMLElement;
  const buttons = Array.from(root.querySelectorAll<HTMLButtonElement>('mat-button-toggle button'));
  const button = buttons.find((candidate) => candidate.textContent?.trim() === label);
  if (!button) {
    throw new Error(`No language button labelled ${label}`);
  }
  button.click();
  await fixture.whenStable();
}

describe('App', () => {
  it('shows Thai text by default', async () => {
    const fixture = await renderApp();

    expect(heading(fixture)).toBe('ดูดวงจาก หลายศาสตร์ทั่วโลก');
  });

  it('switches the text on screen between Thai and English without a reload', async () => {
    const fixture = await renderApp();

    await chooseLanguage(fixture, 'English');
    const englishHeading = heading(fixture);
    const englishLang = document.documentElement.lang;
    await chooseLanguage(fixture, 'ไทย');

    expect(englishHeading).toBe('Fortune-telling from around the world');
    expect(englishLang).toBe('en');
    expect(heading(fixture)).toBe('ดูดวงจาก หลายศาสตร์ทั่วโลก');
    expect(document.documentElement.lang).toBe('th');
  });

  it('shows no navigation menu while the home page is the only page', async () => {
    const fixture = await renderApp();

    const root = fixture.nativeElement as HTMLElement;

    expect(root.querySelector('nav')).toBeNull();
  });
});
