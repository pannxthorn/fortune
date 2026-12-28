import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { translocoTesting } from '../../../testing/transloco-testing';
import { LanguageService } from '../../core/i18n/language.service';
import { TarotReading } from './tarot-api';
import { TarotPage } from './tarot-page';

const DRAW_URL = 'http://localhost:5299/api/divination/tarot/draws';

const THREE_CARDS: TarotReading = {
  spread: 'three_cards',
  cards: [
    { position: 'past', cardCode: 'the_star', isReversed: false, text: { th: 'ดาว', en: 'Star' } },
    {
      position: 'present',
      cardCode: 'the_moon',
      isReversed: true,
      text: { th: 'จันทร์', en: 'Moon' },
    },
    {
      position: 'future',
      cardCode: 'the_sun',
      isReversed: false,
      text: { th: 'อาทิตย์', en: 'Sun' },
    },
  ],
};

class Page {
  constructor(readonly fixture: ComponentFixture<TarotPage>) {}

  get root(): HTMLElement {
    return this.fixture.nativeElement as HTMLElement;
  }

  cards(): HTMLButtonElement[] {
    return Array.from(this.root.querySelectorAll<HTMLButtonElement>('app-card-deck button'));
  }

  marks(): (string | undefined)[] {
    return Array.from(this.root.querySelectorAll('.mark'), (mark) => mark.textContent?.trim());
  }

  count(): string {
    return this.root.querySelector('.count')?.textContent?.trim() ?? '';
  }

  button(label: string): HTMLButtonElement {
    const buttons = Array.from(this.root.querySelectorAll<HTMLButtonElement>('button'));
    const button = buttons.find((candidate) => candidate.textContent?.trim() === label);
    if (!button) {
      throw new Error(`No button labelled ${label}`);
    }
    return button;
  }

  texts(selector: string): (string | undefined)[] {
    return Array.from(this.root.querySelectorAll(selector), (element) =>
      element.textContent?.trim(),
    );
  }

  async click(element: HTMLElement): Promise<void> {
    element.click();
    await this.fixture.whenStable();
  }

  async pressCards(...indexes: number[]): Promise<void> {
    for (const index of indexes) {
      await this.click(this.cards()[index]);
    }
  }
}

async function renderPage(): Promise<Page> {
  TestBed.configureTestingModule({
    imports: [TarotPage, translocoTesting()],
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });
  const fixture = TestBed.createComponent(TarotPage);
  await fixture.whenStable();
  return new Page(fixture);
}

function http(): HttpTestingController {
  return TestBed.inject(HttpTestingController);
}

async function readThreeCards(page: Page): Promise<void> {
  await page.pressCards(7, 14, 2);
  await page.click(page.button('อ่านคำทำนาย'));
  http().expectOne(DRAW_URL).flush(THREE_CARDS);
  await page.fixture.whenStable();
}

describe('TarotPage', () => {
  afterEach(() => http().verify());

  it('shows the whole deck face down and waits for three cards', async () => {
    const page = await renderPage();

    expect(page.cards().length).toBe(22);
    expect(page.count()).toBe('เลือกแล้ว 0 จาก 3 ใบ');
    expect(page.button('อ่านคำทำนาย').disabled).toBe(true);
  });

  it('labels the cards past, present and future in the order they are pressed', async () => {
    const page = await renderPage();

    await page.pressCards(7, 14);
    const afterTwo = { marks: page.marks(), count: page.count() };
    await page.pressCards(2);

    expect(afterTwo).toEqual({ marks: ['อดีต', 'ปัจจุบัน'], count: 'เลือกแล้ว 2 จาก 3 ใบ' });
    // Marks are listed in deck order: card 3 (future), card 8 (past), card 15 (present).
    expect(page.marks()).toEqual(['อนาคต', 'อดีต', 'ปัจจุบัน']);
    expect(page.button('อ่านคำทำนาย').disabled).toBe(false);
  });

  it('cancels a card when it is pressed again, and the later cards move up', async () => {
    const page = await renderPage();

    await page.pressCards(7, 14, 7);

    expect(page.cards()[14].getAttribute('aria-label')).toBe('ไพ่ใบที่ 15, อดีต');
    expect(page.count()).toBe('เลือกแล้ว 1 จาก 3 ใบ');
  });

  it('cannot choose more cards than the spread holds', async () => {
    const page = await renderPage();

    await page.pressCards(1, 2, 3, 4);

    expect(page.count()).toBe('เลือกแล้ว 3 จาก 3 ใบ');
    expect(page.cards()[4].getAttribute('aria-pressed')).toBe('false');
  });

  it('clears the chosen cards on Shuffle and when the spread changes', async () => {
    const page = await renderPage();

    await page.pressCards(1, 2);
    await page.click(page.button('สับไพ่'));
    const afterShuffle = page.count();
    await page.pressCards(5);
    await page.click(page.button('1 ใบ'));

    expect(afterShuffle).toBe('เลือกแล้ว 0 จาก 3 ใบ');
    expect(page.count()).toBe('เลือกแล้ว 0 จาก 1 ใบ');
  });

  it('opens the cards with one request and gives the first reading to the first card chosen', async () => {
    const page = await renderPage();

    await page.pressCards(7, 14, 2);
    await page.click(page.button('อ่านคำทำนาย'));
    const request = http().expectOne(DRAW_URL);
    const body: unknown = request.request.body;
    request.flush(THREE_CARDS);
    await page.fixture.whenStable();

    expect(body).toEqual({ spread: 'three_cards' });
    expect(page.texts('.text .position')).toEqual(['อดีต', 'ปัจจุบัน', 'อนาคต']);
    expect(page.texts('.name > span:first-child')).toEqual(['ดวงดาว', 'ดวงจันทร์', 'ดวงอาทิตย์']);
    expect(page.texts('.orientation')).toEqual(['หัวตั้ง', 'หัวกลับ', 'หัวตั้ง']);
    expect(page.root.querySelector('.title p')).toBeNull();
    expect(page.button('เลือกใหม่')).toBeTruthy();
  });

  it('moves focus to the result heading once the cards are open', async () => {
    const page = await renderPage();

    await readThreeCards(page);

    expect(document.activeElement?.textContent?.trim()).toBe('คำทำนายของคุณ');
  });

  it('keeps the chosen cards when the cards cannot be opened, and tries again', async () => {
    const page = await renderPage();
    await page.pressCards(7, 14, 2);

    await page.click(page.button('อ่านคำทำนาย'));
    http().expectOne(DRAW_URL).error(new ProgressEvent('error'), { status: 0 });
    await page.fixture.whenStable();
    const alert = page.root.querySelector('[role="alert"]')?.textContent;
    const marks = page.marks();
    await page.click(page.button('ลองอีกครั้ง'));
    http().expectOne(DRAW_URL).flush(THREE_CARDS);
    await page.fixture.whenStable();

    expect(alert).toContain('เชื่อมต่อเซิร์ฟเวอร์ไม่ได้ ไพ่ที่เลือกยังอยู่');
    expect(marks).toEqual(['อนาคต', 'อดีต', 'ปัจจุบัน']);
    expect(page.texts('.name > span:first-child')).toEqual(['ดวงดาว', 'ดวงจันทร์', 'ดวงอาทิตย์']);
  });

  it('says to wait when the server answers 429', async () => {
    const page = await renderPage();
    await page.pressCards(3, 4, 5);

    await page.click(page.button('อ่านคำทำนาย'));
    http().expectOne(DRAW_URL).flush(null, { status: 429, statusText: 'Too Many Requests' });
    await page.fixture.whenStable();

    expect(page.root.querySelector('[role="alert"]')?.textContent).toContain('เปิดถี่เกินไป');
    expect(page.count()).toBe('เลือกแล้ว 3 จาก 3 ใบ');
  });

  it('shows the same cards in English when the language changes on a result', async () => {
    const page = await renderPage();
    await readThreeCards(page);
    const thai = page.texts('.body');

    TestBed.inject(LanguageService).use('en');
    await page.fixture.whenStable();

    expect(thai).toEqual(['ดาว', 'จันทร์', 'อาทิตย์']);
    expect(page.texts('.name > span:first-child')).toEqual(['The Star', 'The Moon', 'The Sun']);
    expect(page.texts('.body')).toEqual(['Star', 'Moon', 'Sun']);
    TestBed.inject(LanguageService).use('th');
  });

  it('goes back to a fresh deck on Choose again', async () => {
    const page = await renderPage();
    await readThreeCards(page);

    await page.click(page.button('เลือกใหม่'));

    expect(page.cards().length).toBe(22);
    expect(page.count()).toBe('เลือกแล้ว 0 จาก 3 ใบ');
  });
});
