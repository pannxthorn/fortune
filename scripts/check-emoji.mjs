// Fails when a source or documentation file contains an emoji (docs/04-coding-standards.md section 4).
// Usage: node scripts/check-emoji.mjs [repository root]
import { codePointLabel, findEmoji } from './lib/emoji.mjs';
import { listRepoFiles, readText, rootFromArgs } from './lib/repo-files.mjs';

const root = rootFromArgs(process.argv);
const violations = findEmoji(listRepoFiles(root), (path) => readText(root, path));

for (const { path, line, column, char } of violations) {
  console.error(`${path}:${line}:${column}: emoji ${codePointLabel(char)}`);
}

if (violations.length > 0) {
  console.error(`Emoji check failed: ${violations.length} emoji found.`);
  process.exit(1);
}

console.log('Emoji check passed.');
