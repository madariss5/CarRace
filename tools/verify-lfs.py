#!/usr/bin/env python3
import hashlib
import pathlib
import re
import subprocess
import sys

root = pathlib.Path(subprocess.check_output(["git", "rev-parse", "--show-toplevel"], text=True).strip())
def git(*args):
    return subprocess.check_output(["git", "-C", str(root), *args])
paths = git("lfs", "ls-files", "-n").decode().splitlines()
errors = []
for name in paths:
    pointer = git("show", "HEAD:" + name)
    oid = re.search(rb"^oid sha256:([a-f0-9]{64})$", pointer, re.M)
    size = re.search(rb"^size (\d+)$", pointer, re.M)
    path = root / name
    if not oid or not size or not path.is_file() or path.stat().st_size != int(size.group(1)):
        errors.append(name + ": missing or incorrect size")
        continue
    with path.open("rb") as stream:
        digest = hashlib.sha256()
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    if digest.hexdigest() != oid.group(1).decode():
        errors.append(name + ": SHA256 mismatch")
print(f"Checked {len(paths)} assets; {len(errors)} failures")
for error in errors:
    print(error, file=sys.stderr)
sys.exit(1 if errors or not paths else 0)
