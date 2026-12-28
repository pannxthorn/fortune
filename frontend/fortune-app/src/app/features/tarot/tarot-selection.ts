/**
 * Presses a face-down card. Pressing a chosen card cancels it and the later choices move up, so the
 * second card becomes the first (past). When `capacity` cards are chosen, other cards are ignored.
 * Returns the deck indexes in the order they were chosen.
 */
export function toggleCard(
  chosen: readonly number[],
  index: number,
  capacity: number,
): readonly number[] {
  if (chosen.includes(index)) {
    return chosen.filter((chosenIndex) => chosenIndex !== index);
  }
  if (chosen.length >= capacity) {
    return chosen;
  }
  return [...chosen, index];
}
