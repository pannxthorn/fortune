// Fails when a source file is longer than its ceiling in docs/04-coding-standards.md section 14.
// Usage: node scripts/check-line-count.mjs [repository root]
import { findOversizedFiles } from './lib/line-count.mjs';
import { listRepoFiles, readText, rootFromArgs } from './lib/repo-files.mjs';

const root = rootFromArgs(process.argv);
const violations = findOversizedFiles(listRepoFiles(root), (path) => readText(root, path));

for (const { path, lines, ceiling, kind } of violations) {
  console.error(`${path}: ${lines} lines, ceiling for ${kind} files is ${ceiling}`);
}

if (violations.length > 0) {
  console.error(`Line count check failed: ${violations.length} file(s) over the ceiling.`);
  process.exit(1);
}

console.log('Line count check passed.');
