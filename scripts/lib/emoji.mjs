import { extensionOf } from './repo-files.mjs';

export const ScannedExtensions = new Set(['.cs', '.ts', '.html', '.scss', '.rs', '.md']);

const EmojiVariationSelector = 0xfe0f;
const CombiningKeycap = 0x20e3;

// These code points are Extended_Pictographic in Unicode but are shown as plain text unless
// followed by U+FE0F, and they are normal in technical writing (docs/ already uses the arrow).
const TextSymbols = new Set([
  0x00a9, 0x00ae, 0x2122, 0x203c, 0x2049,
  0x2194, 0x2195, 0x2196, 0x2197, 0x2198, 0x2199, 0x21a9, 0x21aa,
  0x2934, 0x2935, 0x2b05, 0x2b06, 0x2b07,
  0x25aa, 0x25ab, 0x25b6, 0x25c0,
]);

const EmojiPresentation = /\p{Emoji_Presentation}/u;
const Pictographic = /\p{Extended_Pictographic}/u;

export function isEmoji(char, nextChar) {
  const codePoint = char.codePointAt(0);
  if (codePoint === CombiningKeycap) return true;
  if (EmojiPresentation.test(char)) return true;
  if (!Pictographic.test(char)) return false;

  const hasEmojiStyle = nextChar?.codePointAt(0) === EmojiVariationSelector;
  return hasEmojiStyle || !TextSymbols.has(codePoint);
}

export function findEmojiInLine(line) {
  const chars = Array.from(line);
  const found = [];

  chars.forEach((char, index) => {
    if (isEmoji(char, chars[index + 1])) found.push({ column: index + 1, char });
  });

  return found;
}

export function findEmoji(paths, readText) {
  const violations = [];

  for (const path of paths) {
    if (!ScannedExtensions.has(extensionOf(path))) continue;

    readText(path)
      .split('\n')
      .forEach((line, index) => {
        for (const hit of findEmojiInLine(line)) violations.push({ path, line: index + 1, ...hit });
      });
  }

  return violations;
}

export function codePointLabel(char) {
  return `U+${char.codePointAt(0).toString(16).toUpperCase().padStart(4, '0')}`;
}
