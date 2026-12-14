#!/usr/bin/env python3
"""Generate a reviewed product migration only once; never apply it to a database."""
from pathlib import Path
import json
import re
import subprocess

root = Path.cwd()
plan_file = root / 'scripts/migration-plan.json'
if not plan_file.is_file():
    print('No migration generation plan: inspect checked-in migrations through CI.')
    raise SystemExit(0)
plan = json.loads(plan_file.read_text())
name = plan.get('name', 'Initial' + plan['module'])
for value in (name, plan['context'], plan['output']):
    if not re.fullmatch(r'[A-Za-z][A-Za-z0-9]*', value):
        raise SystemExit('Unexpected migration identifier.')
for key in ('project', 'host'):
    path = (root / plan[key]).resolve()
    if not path.is_relative_to(root.resolve()) or not path.is_dir():
        raise SystemExit('Migration project must be an existing folder inside this checkout.')
output = root / plan['project'] / plan['output']
def normalize_migration():
    # EF 11 may prefix the CLR type with a timestamp. Only rename the two
    # declarations. The attribute and filenames are the permanent database ID.
    files = list(output.glob('*_' + name + '.cs'))
    if len(files) != 1 or not re.fullmatch(r'[0-9]{14}_' + name, files[0].stem):
        raise SystemExit('Expected exactly one timestamped migration.')
    source = files[0]
    designer = source.with_suffix('.Designer.cs')
    if f'[Migration("{source.stem}")]' not in designer.read_text(encoding='utf-8'):
        raise SystemExit('Unexpected migration ID.')
    edits = {}
    for file in (source, designer):
        original = file.read_bytes()
        pattern = rb'(?m)^(?P<prefix>(?:[ \t]*)(?:public )?partial class )(?:_' + source.stem.encode() + rb'|' + name.encode() + rb')\b'
        updated, count = re.subn(pattern, lambda match: match['prefix'] + name.encode(), original)
        if count != 1:
            raise SystemExit(f'Unexpected migration declaration in {file}.')
        if updated != original:
            edits[file] = updated
    for file, data in edits.items():
        file.write_bytes(data)


if any(output.glob('*_' + name + '.cs')):
    normalize_migration()
    print(f'{name} already checked in; generation skipped.')
    raise SystemExit(0)
solution = root / 'src' / (json.loads((root / 'product.json').read_text())['project'] + '.slnx')
subprocess.run(['dotnet', 'restore', str(solution)], check=True)
subprocess.run(['dotnet', 'tool', 'restore'], check=True)
subprocess.run(['dotnet', 'ef', 'migrations', 'add', name, '--project', plan['project'], '--startup-project', plan['host'], '--context', plan['context'], '--output-dir', plan['output'], '--configuration', 'Release'], check=True)
if not any(output.glob('*_' + name + '.cs')):
    raise SystemExit('EF did not generate the expected migration.')
normalize_migration()
print('Migration and snapshot generated. No database migration was applied.')
