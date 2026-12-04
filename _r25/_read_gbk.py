import sys
sys.stdout.reconfigure(encoding="utf-8", errors="replace")
p = r"D:\A9 Charger - Khảo Sát\decompiled\haosen\SqliteDataServer.cs"
raw = open(p, "rb").read()
lines = raw.split(b"\n")
print("=== ProtectAction block (raw GBK) 51312-51352 ===")
for i in range(51311, 51352):
    print(f"{i+1}: " + lines[i].decode("gbk", errors="replace").rstrip())
print()
print("=== ADVANCEDPARAMETERS usage / LanguageHelper ===")
for i, l in enumerate(lines):
    d = l.decode("gbk", errors="replace")
    if "LanguageHelper" in d and ("GetString" in d):
        print(f"{i+1}: {d.strip()[:150]}")
