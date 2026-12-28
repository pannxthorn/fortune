import { extensionOf } from './repo-files.mjs';

export const TestFileCeiling = 800;

const CeilingByExtension = new Map([
  ['.cs', { ceiling: 500, kind: 'C#' }],
  ['.ts', { ceiling: 400, kind: 'TypeScript' }],
  ['.scss', { ceiling: 400, kind: 'SCSS' }],
  ['.html', { ceiling: 300, kind: 'HTML template' }],
  ['.rs', { ceiling: 600, kind: 'Rust' }],
]);

// docs/04-coding-standards.md section 14 "Excluded". Seed JSON, i18n files and lock files are
// not listed here because .json and .lock files are never measured.
const ExcludedPatterns = [
  /(^|\/)Migrations\//,
  /\.g\.cs$/,
  /\.g\.i\.cs$/,
  /\.generated\.cs$/,
  /\.designer\.cs$/i,
  /\.d\.ts$/,
  /(^|\/)(bin|obj|generated|gen)\//,
];

const TestFilePatterns = [
  /(^|\/)tests?\//,
  /(^|\/)[^/]*\.(Tests|IntegrationTests)\//,
  /Tests\.cs$/,
  /\.(spec|test)\.ts$/,
  /_test\.rs$/,
];

export function isExcluded(path) {
  return ExcludedPatterns.some((pattern) => pattern.test(path));
}

export function isTestFile(path) {
  return TestFilePatterns.some((pattern) => pattern.test(path));
}

export function ruleFor(path) {
  const rule = CeilingByExtension.get(extensionOf(path));
  if (!rule || isExcluded(path)) return null;
  if (isTestFile(path)) return { ceiling: TestFileCeiling, kind: `${rule.kind} test` };

  return rule;
}

// Counts lines the way an editor shows them: a final newline does not start a new line.
export function countLines(text) {
  if (text.length === 0) return 0;

  const newlines = text.split('\n').length - 1;
  return text.endsWith('\n') ? newlines : newlines + 1;
}

export function findOversizedFiles(paths, readText) {
  const violations = [];

  for (const path of paths) {
    const rule = ruleFor(path);
    if (!rule) continue;

    const lines = countLines(readText(path));
    if (lines > rule.ceiling) violations.push({ path, lines, ...rule });
  }

  return violations;
}
