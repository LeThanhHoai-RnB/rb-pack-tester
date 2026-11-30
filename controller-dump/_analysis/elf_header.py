import struct, sys, os

DIR = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-dump"

def elf_info(path):
    with open(path, "rb") as f:
        data = f.read()
    if data[:4] != b"\x7fELF":
        return None
    ei_class = data[4]
    ei_data = data[5]
    endian = "<" if ei_data == 1 else ">"
    (e_type, e_machine, e_version, e_entry, e_phoff, e_shoff, e_flags,
     e_ehsize, e_phentsize, e_phnum, e_shentsize, e_shnum, e_shstrndx) = struct.unpack(
        endian + "HHIIIIIHHHHHH", data[16:52])
    machine_map = {0x28: "ARM", 0xB7: "AArch64", 0x03: "x86", 0x3E: "x86-64", 0xF3: "RISC-V"}
    type_map = {1: "REL", 2: "EXEC", 3: "DYN", 4: "CORE"}
    return {
        "file": os.path.basename(path),
        "size": len(data),
        "class": "32-bit" if ei_class == 1 else "64-bit",
        "endian": "little" if ei_data == 1 else "big",
        "type": type_map.get(e_type, e_type),
        "machine": machine_map.get(e_machine, hex(e_machine)),
        "entry": hex(e_entry),
        "phoff": e_phoff, "phnum": e_phnum,
        "shoff": e_shoff, "shnum": e_shnum,
    }

for name in ["battery_detect", "libcmlcom.so"]:
    p = os.path.join(DIR, name)
    info = elf_info(p)
    if info:
        for k, v in info.items():
            print(f"{k:10s}: {v}")
        print("-" * 40)
