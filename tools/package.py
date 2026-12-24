#!/usr/bin/env python3
"""Validate the package, build the release zip and build the VPM listing.

  package.py validate
  package.py zip <out-dir>
  package.py listing <releases.json> <out-dir>
"""
import hashlib, html, io, json, re, sys, urllib.request, zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
ID = "com.m4xxx.open-vrsl"
PKG = ROOT / "Packages" / ID
LISTING_URL = "https://m4xxx.github.io/open-vrsl/index.json"
SEMVER = re.compile(r"^\d+\.\d+\.\d+(-[0-9A-Za-z.-]+)?$")


def manifest():
    return json.loads((PKG / "package.json").read_text(encoding="utf-8"))


# Shaders, materials and meshes used by the package's own assets.
REFERENCE = re.compile(r"(?:m_Shader:|m_Mesh:|^  -) \{fileID: (?:4800000|2100000|43\d+), guid: ([0-9a-f]{32})", re.M)
# Assets of other packages that may be used: guid -> name.
EXTERNAL = {"800ac19e081327c428ab1d841d74a192": "AudioLink: AudioLinkAmplify_4Band.shader"}


def validate():
    errors, guids = [], {}
    used = []
    m = manifest()
    if m["name"] != ID:
        errors.append(f"package.json name is {m['name']}, expected {ID}")
    if not SEMVER.match(m["version"]):
        errors.append(f"invalid version {m['version']}")
    if f"## {m['version']}" not in (PKG / "CHANGELOG.md").read_text(encoding="utf-8"):
        errors.append(f"CHANGELOG.md has no section for {m['version']}")
    if "AcChosen" not in (PKG / "LICENSE").read_text(encoding="utf-8"):
        errors.append("LICENSE lost the original copyright notice")
    for p in sorted(PKG.rglob("*")):
        rel = p.relative_to(PKG)
        if p.suffix == ".meta":
            if not p.with_suffix("").exists():
                errors.append(f"orphaned meta file: {rel}")
            g = re.search(r"^guid: ([0-9a-f]{32})", p.read_text(encoding="utf-8"), re.M)
            if not g:
                errors.append(f"no GUID in {rel}")
            elif g[1] in guids:
                errors.append(f"duplicate GUID: {rel} and {guids[g[1]]}")
            else:
                guids[g[1]] = rel
            continue
        if not Path(str(p) + ".meta").exists():
            errors.append(f"missing meta file: {rel}")
        if p.suffix in {".cs", ".shader", ".cginc", ".hlsl"}:
            text = p.read_text(encoding="utf-8-sig")
            if "com.acchosen.vr-stage-lighting" in text:
                errors.append(f"old package path in {rel}")
            for inc in re.findall(rf'^\s*#include "Packages/{re.escape(ID)}/([^"]+)"', text, re.M):
                if not (PKG / inc).exists():
                    errors.append(f"{rel} includes missing file {inc}")
        if p.suffix in {".mat", ".prefab", ".unity"}:
            used += [(rel, g) for g in REFERENCE.findall(p.read_text(encoding="utf-8"))]
    for rel, g in sorted(set(used), key=str):
        if g not in guids and g not in EXTERNAL and not g.startswith("0000000000000000"):
            errors.append(f"{rel} uses a missing shader, material or mesh: {g}")
    if errors:
        sys.exit("\n".join(errors))
    print(f"{ID} {m['version']}: {len(guids)} assets OK")


def build_zip(out):
    out.mkdir(parents=True, exist_ok=True)
    target = out / f"{ID}-{manifest()['version']}.zip"
    with zipfile.ZipFile(target, "w", zipfile.ZIP_DEFLATED) as z:
        for p in sorted(PKG.rglob("*")):
            if p.is_file():
                z.write(p, p.relative_to(PKG).as_posix())
    print(target)


def listing(releases, out):
    versions = {}
    for rel in releases:
        if rel["draft"]:
            continue
        for a in rel["assets"]:
            if not (a["name"].startswith(ID + "-") and a["name"].endswith(".zip")):
                continue
            data = urllib.request.urlopen(a["browser_download_url"]).read()
            m = json.loads(zipfile.ZipFile(io.BytesIO(data)).read("package.json"))
            m["url"] = a["browser_download_url"]
            m["zipSHA256"] = hashlib.sha256(data).hexdigest()
            versions[m["version"]] = m
    if not versions:
        sys.exit("no releases with a package zip found")
    out.mkdir(parents=True, exist_ok=True)
    index = {"name": "Open VRSL", "id": "com.m4xxx.open-vrsl.listing", "author": "M4XXX",
             "url": LISTING_URL, "packages": {ID: {"versions": versions}}}
    (out / "index.json").write_text(json.dumps(index, indent=2) + "\n", encoding="utf-8")
    rows = "".join(f'<li><a href="{html.escape(v["url"])}">{html.escape(k)}</a></li>' for k, v in versions.items())
    page = (ROOT / "website" / "index.html").read_text(encoding="utf-8")
    (out / "index.html").write_text(page.replace("{{VERSIONS}}", rows).replace("{{LISTING_URL}}", LISTING_URL), encoding="utf-8")
    print(f"listed {', '.join(versions)}")


if __name__ == "__main__":
    cmd = sys.argv[1:]
    if cmd == ["validate"]:
        validate()
    elif len(cmd) == 2 and cmd[0] == "zip":
        validate()
        build_zip(Path(cmd[1]))
    elif len(cmd) == 3 and cmd[0] == "listing":
        listing(json.loads(Path(cmd[1]).read_text()), Path(cmd[2]))
    else:
        sys.exit(__doc__)
