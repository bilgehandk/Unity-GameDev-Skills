#!/usr/bin/env python3
"""Check every external link in skills/, README*.md and docs/index.html.

Prints one line per broken link and exits 1 if any are broken. Hosts that refuse
automated requests (HTTP 403 or 429) are reported as warnings, not failures.
Standard library only.

Usage: python3 scripts/check_links.py [--report broken-links.md]
"""
import concurrent.futures
import re
import sys
import urllib.error
import urllib.request
from pathlib import Path

URL_RE = re.compile(r"https?://[^\s)\"'<>`]+")
SKIP = ("img.shields.io", "fonts.googleapis.com", "fonts.gstatic.com", "schema.org", "<VERSION")
HEADERS = {"User-Agent": "Mozilla/5.0 (link-check; +https://github.com/bilgehandk/Unity-GameDev-Skills)"}


def collect(root):
    files = list(root.glob("skills/**/*.md")) + list(root.glob("skills/**/*.cs")) + list(root.glob("README*.md"))
    files.append(root / "docs" / "index.html")
    urls = {}
    for f in files:
        for m in URL_RE.finditer(f.read_text(encoding="utf-8")):
            url = m.group(0).rstrip(".,;:")
            # Links into this repo point at main, so they 404 for skills a PR adds; the validator checks relative links.
            if any(s in url for s in SKIP) or url.endswith("://github.com/") or "bilgehandk/Unity-GameDev-Skills" in url:
                continue
            urls.setdefault(url, set()).add(str(f.relative_to(root)))
    return urls


def status(url):
    for method in ("HEAD", "GET"):
        try:
            req = urllib.request.Request(url, method=method, headers=HEADERS)
            with urllib.request.urlopen(req, timeout=20) as r:
                return r.status
        except urllib.error.HTTPError as e:
            if method == "HEAD" and e.code in (403, 404, 405, 501):
                continue
            return e.code
        except Exception as e:  # DNS, TLS, timeout
            return f"error: {type(e).__name__}"
    return "error"


def main():
    root = Path(__file__).resolve().parent.parent
    report = sys.argv[sys.argv.index("--report") + 1] if "--report" in sys.argv else None
    urls = collect(root)
    broken, warned = [], []
    with concurrent.futures.ThreadPoolExecutor(max_workers=8) as pool:
        for url, code in zip(urls, pool.map(status, urls)):
            if isinstance(code, int) and code < 400:
                continue
            line = f"- {code} {url} ({', '.join(sorted(urls[url]))})"
            (warned if code in (403, 429) else broken).append(line)
    print(f"{len(urls)} links, {len(broken)} broken, {len(warned)} refused automated checks")
    for line in broken + warned:
        print(line)
    if report and broken:
        Path(report).write_text("## Broken links\n\n" + "\n".join(broken) +
                                ("\n\n## Refused automated checks (check by hand)\n\n" + "\n".join(warned) if warned else "") + "\n",
                                encoding="utf-8")
    return 1 if broken else 0


if __name__ == "__main__":
    sys.exit(main())
