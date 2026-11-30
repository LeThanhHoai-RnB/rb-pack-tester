import re
ELF = r"C:\Users\h\Desktop\A9-KHAO-SAT-TONG-HOP\controller-full\lib\firmware\CH-D7_CM4.elf"
data = open(ELF, "rb").read()

# extract printable ASCII strings >= 4
strs = []
cur = b""
for b in data:
    if 0x20 <= b < 0x7f:
        cur += bytes([b])
    else:
        if len(cur) >= 4:
            strs.append(cur.decode('ascii', 'replace'))
        cur = b""
if len(cur) >= 4:
    strs.append(cur.decode('ascii','replace'))

# filter interesting
seen = set()
print("=== interesting strings in CH-D7_CM4.elf ===")
kw = ['rpmsg','tty','virtio','channel','VIRT','CAN','SPI','UART','OpenAMP','openamp','endpoint','rsc','vdev','vring','name','FDCan','FDCAN','Error','error','init','Init','STM32','Cortex','firmware','FW','fw','%s','%d','%x','rproc','metal','ipcc','mailbox','Buffer','buffer','count','Count','Tick','tick']
for s in strs:
    if len(s) < 4: continue
    low = s.lower()
    if any(k.lower() in low for k in kw):
        if s in seen: continue
        seen.add(s)
        print(repr(s))
