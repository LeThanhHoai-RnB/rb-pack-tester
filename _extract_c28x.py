import tarfile, os

TAR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_c28x.tar.gz"
BASE = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\tools\ghidra\Ghidra\Processors\TI_C28x"
PREFIX = "ghidra-tms320c28x-main/"

needed = [
    "data/languages/tms320c28x.cspec",
    "data/languages/tms320c28x.ldefs",
    "data/languages/tms320c28x.opinion",
    "data/languages/tms320c28x.pspec",
    "data/languages/tms320c28x.sinc",
    "data/languages/tms320c28x.slaspec",
    "data/languages/tms320c28x_addr.sinc",
    "data/languages/tms320c28x_alu.sinc",
    "data/languages/tms320c28x_ext56.sinc",
    "data/languages/tms320c28x_flow.sinc",
    "data/languages/tms320c28x_fpu.sinc",
    "data/languages/tms320c28x_mac.sinc",
    "data/languages/tms320c28x_more.sinc",
    "data/languages/tms320c28x_mov.sinc",
    "data/languages/tms320c28x_rpt.sinc",
    "data/languages/tms320c28x_vcu.sinc",
    "data/device_profiles/f2837xd.json",
]

docs = [
    "README.md",
    "docs/C28X_IMAGE_SETUP.md",
]

t = tarfile.open(TAR)
for rel in needed:
    full = PREFIX + rel
    member = t.getmember(full)
    data = t.extractfile(member).read()
    dest = os.path.join(BASE, rel.replace("/", os.sep))
    os.makedirs(os.path.dirname(dest), exist_ok=True)
    with open(dest, "wb") as f:
        f.write(data)
    print("WROTE", dest, len(data))

# write docs to a scratch dir
scratch = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\_c28x_docs"
os.makedirs(scratch, exist_ok=True)
for rel in docs:
    full = PREFIX + rel
    member = t.getmember(full)
    data = t.extractfile(member).read()
    dest = os.path.join(scratch, os.path.basename(rel))
    with open(dest, "wb") as f:
        f.write(data)
    print("WROTE", dest, len(data))

# empty Module.manifest
with open(os.path.join(BASE, "Module.manifest"), "w") as f:
    f.write("")
print("WROTE Module.manifest")

t.close()
print("DONE")
