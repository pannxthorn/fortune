import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

// Asks git for tracked files plus new files that are not ignored, so bin/, obj/, node_modules/
// and other ignored output are skipped without a separate exclusion list. A tracked file that was
// deleted but not yet committed is still listed by git, so it is dropped here.
export function listRepoFiles(root) {
  const output = execFileSync(
    'git',
    ['ls-files', '--cached', '--others', '--exclude-standard', '-z'],
    { cwd: root, encoding: 'utf8', maxBuffer: 64 * 1024 * 1024 },
  );

  return output
    .split('\0')
    .filter((path) => path.length > 0 && existsSync(join(root, path)))
    .sort();
}

export function readText(root, path) {
  return readFileSync(join(root, path), 'utf8');
}

export function extensionOf(path) {
  const lastDot = path.lastIndexOf('.');
  const lastSlash = path.lastIndexOf('/');
  return lastDot > lastSlash ? path.slice(lastDot).toLowerCase() : '';
}

export function rootFromArgs(argv) {
  return argv[2] ?? process.cwd();
}
