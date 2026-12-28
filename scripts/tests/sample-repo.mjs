import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const ScriptsFolder = join(dirname(fileURLToPath(import.meta.url)), '..');

// Sample files are written to a temporary git repository, never to this repository, so the
// samples that break the rules cannot make the real checks fail.
export function createSampleRepo(files) {
  const root = mkdtempSync(join(tmpdir(), 'fortune-checks-'));
  spawnSync('git', ['init', '--quiet'], { cwd: root });

  for (const [path, content] of Object.entries(files)) {
    const fullPath = join(root, path);
    mkdirSync(dirname(fullPath), { recursive: true });
    writeFileSync(fullPath, content, 'utf8');
  }

  return root;
}

export function commitAll(root) {
  const identity = ['-c', 'user.name=test', '-c', 'user.email=test@example.com'];
  spawnSync('git', ['add', '-A'], { cwd: root });
  spawnSync('git', [...identity, 'commit', '--quiet', '-m', 'sample'], { cwd: root });
}

export function removeSampleRepo(root) {
  rmSync(root, { recursive: true, force: true });
}

export function runCheck(scriptName, root) {
  const result = spawnSync(process.execPath, [join(ScriptsFolder, scriptName), root], {
    encoding: 'utf8',
  });

  return { exitCode: result.status, stdout: result.stdout, stderr: result.stderr };
}

export function linesOf(count) {
  return 'x\n'.repeat(count);
}
