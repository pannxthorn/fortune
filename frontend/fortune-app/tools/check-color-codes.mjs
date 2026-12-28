// Colours live only in src/styles/_theme.scss (and inside the SVG illustrations). This check fails when
// a component template or stylesheet under src/app writes a colour code itself.
import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';

const ROOT = 'src/app';
const CHECKED_EXTENSIONS = ['.scss', '.html'];
const COLOR_CODE =
  /#(?:[0-9a-f]{8}|[0-9a-f]{6}|[0-9a-f]{3,4})\b|\b(?:rgba?|hsla?|oklch|lab|lch)\(/gi;

function* filesUnder(dir) {
  for (const entry of readdirSync(dir, { withFileTypes: true })) {
    const path = join(dir, entry.name);
    if (entry.isDirectory()) {
      yield* filesUnder(path);
    } else if (CHECKED_EXTENSIONS.some((extension) => entry.name.endsWith(extension))) {
      yield path;
    }
  }
}

let problems = 0;
for (const file of filesUnder(ROOT)) {
  readFileSync(file, 'utf8')
    .split('\n')
    .forEach((line, index) => {
      for (const match of line.matchAll(COLOR_CODE)) {
        console.log(`${file}:${index + 1}: colour code ${match[0]}, use a theme variable instead`);
        problems++;
      }
    });
}

process.exit(problems === 0 ? 0 : 1);
