import { ComponentFixture, TestBed } from '@angular/core/testing';
import { translocoTesting } from '../../../testing/transloco-testing';
import { HomePage } from './home-page';

async function renderHomePage(): Promise<ComponentFixture<HomePage>> {
  TestBed.configureTestingModule({ imports: [HomePage, translocoTesting()] });
  const fixture = TestBed.createComponent(HomePage);
  await fixture.whenStable();
  return fixture;
}

function cardTitles(section: Element): (string | undefined)[] {
  return Array.from(section.querySelectorAll('h3'), (title) => title.textContent?.trim());
}

describe('HomePage', () => {
  it('lists the free systems and the members-only systems in separate sections', async () => {
    const fixture = await renderHomePage();

    const sections = (fixture.nativeElement as HTMLElement).querySelectorAll(
      'section[aria-labelledby]',
    );

    expect(cardTitles(sections[0])).toEqual(['ไพ่ทาโรต์', 'โอมิคุจิ']);
    expect(cardTitles(sections[1])).toEqual(['สีมงคล', 'มหาทักษา', 'ซาจู']);
  });

  it('marks only the members-only systems with a labelled lock icon', async () => {
    const fixture = await renderHomePage();

    const locks = (fixture.nativeElement as HTMLElement).querySelectorAll('svg.lock');

    expect(locks.length).toBe(3);
    expect(Array.from(locks, (lock) => lock.getAttribute('aria-label'))).toEqual([
      'สำหรับสมาชิก',
      'สำหรับสมาชิก',
      'สำหรับสมาชิก',
    ]);
  });

  it('shows every system as coming soon, with no link or button to open it', async () => {
    const fixture = await renderHomePage();

    const root = fixture.nativeElement as HTMLElement;
    const statuses = Array.from(root.querySelectorAll('.status'), (s) => s.textContent?.trim());

    expect(statuses).toEqual(Array(5).fill('เร็ว ๆ นี้'));
    expect(root.querySelectorAll('a, button').length).toBe(0);
  });
});
