import os, json, xml.etree.ElementTree as ET
base = r"C:\OpenCode\OperaMobileLauncher"
orig = r"C:\OpenCode\blocked-sources\originals\blocked_pkgs\opera_pkg"
bs = chr(92)
root = ET.parse(os.path.join(orig, "MediaPortalExtension.xml")).getroot()
seen = set(); files = []
for item in root.iter("FileItem"):
    zipname = item.findtext("ZipFileName"); dest = item.findtext("DestinationFilename")
    if not zipname or not dest: continue
    local = os.path.join(orig, zipname.replace("\\", os.sep))
    if not os.path.exists(local): continue
    if dest.lower().endswith("operamobilelauncher.dll"):
        continue
    if dest in seen: continue
    seen.add(dest); files.append({"local": local, "dest": dest})
files.append({"local": os.path.join(base, "bin", "Release", "OperaMobileLauncher.dll"), "dest": "%Plugins%\\Windows\\OperaMobileLauncher.dll"})
files.append({"local": os.path.join(base, "skin", "Titan", "OperaMobile.xml"), "dest": "%Skin%\\Titan\\OperaMobile.xml"})
cfg = {"name": "Opera Mobile Launcher", "id": "5894e835-41fc-4fbe-887e-87ac4740273b", "version": [0, 4, 0, 999],
       "author": "Dragy; 1.39 port by gheitmann", "homepage": "https://github.com/gheitmann/OperaMobileLauncher",
       "forum_page": "https://forum.team-mediaportal.com/threads/opera-mobile-launcher.105785/",
       "description": "Opera Mobile Launcher (bundled Opera Mobile Emulator) for MediaPortal 1.39",
       "release_date": "2026-12-21T00:00:00", "files": files}
os.makedirs(os.path.join(base, "packaging"), exist_ok=True)
open(os.path.join(base, "packaging", "mpe1.json"), "w", encoding="utf-8").write(json.dumps(cfg, indent=2, ensure_ascii=False) + "\n")
print("files", len(files))
