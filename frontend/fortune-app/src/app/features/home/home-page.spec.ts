import { TestBed } from '@angular/core/testing';
import { translocoTesting } from '../../../testing/transloco-testing';
import { HomePage } from './home-page';

describe('HomePage', () => {
  it('lists the five MVP divination systems', async () => {
    TestBed.configureTestingModule({ imports: [HomePage, translocoTesting()] });
    const fixture = TestBed.createComponent(HomePage);
    await fixture.whenStable();

    const titles = Array.from(
      (fixture.nativeElement as HTMLElement).querySelectorAll('mat-card-title'),
      (title) => title.textContent?.trim(),
    );

    expect(titles).toEqual(['ไพ่ทาโรต์', 'โอมิคุจิ', 'สีมงคล', 'มหาทักษา', 'ซาจู']);
  });
});
