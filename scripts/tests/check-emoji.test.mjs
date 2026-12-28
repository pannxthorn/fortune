import assert from 'node:assert/strict';
import { rmSync } from 'node:fs';
import { join } from 'node:path';
import { afterEach, describe, test } from 'node:test';
import { findEmojiInLine } from '../lib/emoji.mjs';
import { commitAll, createSampleRepo, removeSampleRepo, runCheck } from './sample-repo.mjs';

// Emoji are written as escapes so this test file stays readable in any editor.
const emojiSamples = [
  ['check mark button', '\u{2705}'],
  ['grinning face', '\u{1F600}'],
  ['crystal ball', '\u{1F52E}'],
  ['warning sign with emoji style', '\u{26A0}\u{FE0F}'],
  ['warning sign in text style', '\u{26A0}'],
  ['heavy check mark', '\u{2714}'],
  ['left-right arrow with emoji style', '\u{2194}\u{FE0F}'],
  ['flag of Thailand', '\u{1F1F9}\u{1F1ED}'],
  ['keycap digit one', '1\u{FE0F}\u{20E3}'],
  ['family joined with zero width joiner', '\u{1F468}\u{200D}\u{1F469}\u{200D}\u{1F467}'],
  ['thumbs up with skin tone', '\u{1F44D}\u{1F3FD}'],
];

const allowedText = [
  ['Thai', 'ดวงวันนี้ สีมงคล'],
  ['Korean', '사주 팔자'],
  ['Japanese', 'おみくじ 大吉'],
  ['Chinese', '四柱推命'],
  ['arrows used in docs', 'Exception → handler ← client ↔ both'],
  ['box drawing used in docs', '├── src │ └── tests ─'],
  ['typography used in docs', '≤ 300 · § 14 — a – b … × © ® ™'],
];

describe('findEmojiInLine', () => {
  for (const [name, text] of emojiSamples) {
    test(`reports ${name}`, () => {
      assert.ok(findEmojiInLine(`before ${text} after`).length > 0);
    });
  }

  for (const [name, text] of allowedText) {
    test(`does not report ${name}`, () => {
      assert.deepEqual(findEmojiInLine(text), []);
    });
  }

  test('gives the column of the emoji', () => {
    assert.deepEqual(
      findEmojiInLine('ab\u{1F600}').map((hit) => hit.column),
      [3],
    );
  });
});

describe('check-emoji script', () => {
  let root;
  afterEach(() => removeSampleRepo(root));

  for (const extension of ['cs', 'ts', 'html', 'scss', 'rs', 'md']) {
    test(`fails a .${extension} file and gives the line number`, () => {
      root = createSampleRepo({ [`src/sample.${extension}`]: 'line one\nline two \u{2705}\n' });

      const result = runCheck('check-emoji.mjs', root);

      assert.equal(result.exitCode, 1);
      assert.match(result.stderr, /src\/sample\.\w+:2:10: emoji U\+2705/);
    });
  }

  test('passes multilingual text, arrows and box drawing', () => {
    const text = allowedText.map(([, line]) => line).join('\n');
    root = createSampleRepo({ 'docs/sample.md': text, 'src/sample.cs': `// ${text}\n` });

    const result = runCheck('check-emoji.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });

  test('does not scan file types outside the list', () => {
    root = createSampleRepo({ 'src/th.json': '{ "ok": "\u{2705}" }\n' });

    const result = runCheck('check-emoji.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });

  test('skips tracked files that were deleted from disk', () => {
    root = createSampleRepo({ 'src/kept.cs': 'plain text\\n', 'src/deleted.cs': 'plain text\\n' });
    commitAll(root);
    rmSync(join(root, 'src/deleted.cs'));

    const result = runCheck('check-emoji.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });
});
