import { ComponentFixture, TestBed } from '@angular/core/testing';
import { translocoTesting } from '../../../../testing/transloco-testing';
import { SpreadPosition } from '../tarot-api';
import { CardDeck } from './card-deck';

interface DeckInputs {
  size: number;
  chosen: readonly number[];
  positions?: readonly SpreadPosition[];
}

async function renderDeck(inputs: DeckInputs): Promise<ComponentFixture<CardDeck>> {
  TestBed.configureTestingModule({ imports: [CardDeck, translocoTesting()] });
  const fixture = TestBed.createComponent(CardDeck);
  fixture.componentRef.setInput('size', inputs.size);
  fixture.componentRef.setInput('chosen', inputs.chosen);
  fixture.componentRef.setInput('positions', inputs.positions ?? ['past', 'present', 'future']);
  await fixture.whenStable();
  return fixture;
}

function cards(fixture: ComponentFixture<CardDeck>): HTMLButtonElement[] {
  return Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'));
}

function press(card: HTMLElement, key: string): void {
  card.dispatchEvent(new KeyboardEvent('keydown', { key, bubbles: true, cancelable: true }));
}

describe('CardDeck', () => {
  it('shows every card face down as a button with its number', async () => {
    const fixture = await renderDeck({ size: 78, chosen: [] });

    const buttons = cards(fixture);

    expect(buttons.length).toBe(78);
    expect(buttons[0].getAttribute('aria-label')).toBe('ไพ่ใบที่ 1');
    expect(buttons[77].getAttribute('aria-pressed')).toBe('false');
    expect(fixture.nativeElement.classList).toContain('large');
  });

  it('names the position of each chosen card for screen readers', async () => {
    const fixture = await renderDeck({ size: 22, chosen: [8, 2] });

    const buttons = cards(fixture);

    expect(buttons[8].getAttribute('aria-label')).toBe('ไพ่ใบที่ 9, อดีต');
    expect(buttons[2].getAttribute('aria-label')).toBe('ไพ่ใบที่ 3, ปัจจุบัน');
    expect(buttons[2].getAttribute('aria-pressed')).toBe('true');
  });

  it('is a single tab stop and moves between cards with the arrow keys, Home and End', async () => {
    const fixture = await renderDeck({ size: 22, chosen: [] });
    const buttons = cards(fixture);

    press(buttons[0], 'ArrowRight');
    await fixture.whenStable();
    const afterRight = document.activeElement;
    press(buttons[1], 'End');
    await fixture.whenStable();
    const afterEnd = document.activeElement;
    press(buttons[21], 'ArrowLeft');
    await fixture.whenStable();

    expect(afterRight).toBe(buttons[1]);
    expect(afterEnd).toBe(buttons[21]);
    expect(document.activeElement).toBe(buttons[20]);
    expect(buttons.filter((button) => button.tabIndex === 0)).toEqual([buttons[20]]);
  });

  it('does not report a press on another card once enough are chosen', async () => {
    const fixture = await renderDeck({ size: 22, chosen: [4], positions: ['only'] });
    const pressed: number[] = [];
    fixture.componentInstance.cardPress.subscribe((index) => pressed.push(index));
    const buttons = cards(fixture);

    buttons[5].click();
    buttons[4].click();

    expect(buttons[5].getAttribute('aria-disabled')).toBe('true');
    expect(pressed).toEqual([4]);
  });
});
