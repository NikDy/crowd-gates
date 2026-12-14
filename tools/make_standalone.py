"""Make the exported Playworks playground package start standalone.

The create-hub package waits for the Playworks hub handshake
(window.pi.ready -> permutation config/UI promises) and for the hub to
dispatch luna:start before starting the game. For static hosting
(GitHub Pages) and local preview we bypass the handshake and dispatch
luna:start on load, starting with the default permutation.

Run after extracting LunaTemp/stage4/create-hub/Demo_build.zip into docs/:
    python tools/make_standalone.py
"""

import pathlib
import sys

OLD = "window.pi?window.pi.ready(i):i()"
NEW = "i()"
MARKER = "standalone-auto-start"
INJECT = (
    "<script>/* " + MARKER + ": the Playworks hub normally dispatches luna:start */"
    "window.addEventListener('load',function(){window.dispatchEvent(new Event('luna:start'))});</script>"
)

root = pathlib.Path(__file__).resolve().parent.parent
targets = [root / "docs" / "index.html"]
if len(sys.argv) > 1:
    targets = [pathlib.Path(p) for p in sys.argv[1:]]

for target in targets:
    text = target.read_text(encoding="utf-8")
    changed = False
    if OLD in text:
        text = text.replace(OLD, NEW)
        changed = True
    if MARKER not in text:
        text = text.replace("</body>", INJECT + "</body>")
        changed = True
    if changed:
        target.write_text(text, encoding="utf-8")
        print("standalone loader patched:", target)
    else:
        print("already standalone:", target)