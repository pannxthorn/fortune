import assert from 'node:assert/strict';
import { rmSync } from 'node:fs';
import { join } from 'node:path';
import { afterEach, describe, test } from 'node:test';
import { countLines, ruleFor } from '../lib/line-count.mjs';
import { commitAll, createSampleRepo, linesOf, removeSampleRepo, runCheck } from './sample-repo.mjs';

const ceilings = [
  ['backend/src/Fortune.Domain/Reading.cs', 500],
  ['frontend/fortune-app/src/app/app.ts', 400],
  ['frontend/fortune-app/src/app/app.scss', 400],
  ['frontend/fortune-app/src/app/app.html', 300],
  ['src-tauri/src/main.rs', 600],
  ['backend/tests/Fortune.Domain.Tests/ReadingTests.cs', 800],
  ['frontend/fortune-app/src/app/app.spec.ts', 800],
  ['src-tauri/tests/notifications.rs', 800],
];

describe('countLines', () => {
  test('counts lines as an editor shows them', () => {
    assert.equal(countLines(''), 0);
    assert.equal(countLines('a'), 1);
    assert.equal(countLines('a\n'), 1);
    assert.equal(countLines('a\nb'), 2);
    assert.equal(countLines('a\r\nb\r\n'), 2);
    assert.equal(countLines('a\n\n'), 2);
  });
});

describe('ruleFor', () => {
  for (const [path, ceiling] of ceilings) {
    test(`${path} has a ceiling of ${ceiling}`, () => {
      assert.equal(ruleFor(path)?.ceiling, ceiling);
    });
  }

  const excluded = [
    'backend/src/Fortune.Infrastructure/Migrations/20261228_Initial.cs',
    'backend/src/Fortune.Api/obj/Debug/Mediator.g.cs',
    'backend/src/Fortune.Application/Mapping/ReadingMapper.g.cs',
    'frontend/fortune-app/src/assets/i18n/th.json',
    'backend/src/Fortune.Infrastructure/Seed/tarot-cards.json',
    'frontend/fortune-app/package-lock.json',
    'src-tauri/Cargo.lock',
    'docs/02-architecture.md',
  ];

  for (const path of excluded) {
    test(`${path} is not measured`, () => {
      assert.equal(ruleFor(path), null);
    });
  }
});

describe('check-line-count script', () => {
  let root;
  afterEach(() => removeSampleRepo(root));

  test('passes files exactly at their ceiling', () => {
    root = createSampleRepo(Object.fromEntries(ceilings.map(([path, max]) => [path, linesOf(max)])));

    const result = runCheck('check-line-count.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });

  for (const [path, ceiling] of ceilings) {
    test(`fails ${path} at ${ceiling + 1} lines and names the file`, () => {
      root = createSampleRepo({ [path]: linesOf(ceiling + 1) });

      const result = runCheck('check-line-count.mjs', root);

      assert.equal(result.exitCode, 1);
      assert.match(result.stderr, new RegExp(`${path}: ${ceiling + 1} lines, ceiling .* ${ceiling}`));
    });
  }

  test('ignores excluded files of any length', () => {
    root = createSampleRepo({
      'backend/src/Fortune.Infrastructure/Migrations/20261228_Initial.cs': linesOf(5000),
      'backend/src/Fortune.Api/Generated/Client.g.cs': linesOf(5000),
    });

    const result = runCheck('check-line-count.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });

  test('skips files that git ignores', () => {
    root = createSampleRepo({
      '.gitignore': 'node_modules/\n',
      'node_modules/big/index.ts': linesOf(5000),
    });

    const result = runCheck('check-line-count.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });

  test('skips tracked files that were deleted from disk', () => {
    root = createSampleRepo({ 'src/kept.cs': linesOf(10), 'src/deleted.cs': linesOf(10) });
    commitAll(root);
    rmSync(join(root, 'src/deleted.cs'));

    const result = runCheck('check-line-count.mjs', root);

    assert.equal(result.exitCode, 0, result.stderr);
  });
});
