import { toggleCard } from './tarot-selection';

describe('toggleCard', () => {
  it('adds a card at the end of the choices', () => {
    expect(toggleCard([7], 3, 3)).toEqual([7, 3]);
  });

  it('cancels a chosen card and moves the later choices up', () => {
    expect(toggleCard([7, 3, 12], 7, 3)).toEqual([3, 12]);
  });

  it('ignores another card once enough are chosen', () => {
    const chosen = [7, 3, 12];

    expect(toggleCard(chosen, 5, 3)).toBe(chosen);
  });

  it('still cancels a card when the choice is full', () => {
    expect(toggleCard([4], 4, 1)).toEqual([]);
  });
});
