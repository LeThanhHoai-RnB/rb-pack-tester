import pcbnew, sys
pcb, ses = sys.argv[1], sys.argv[2]
b = pcbnew.LoadBoard(pcb)
ok = None
for fn in ("ImportSpecctraSES",):
    try:
        ok = getattr(pcbnew, fn)(b, ses); break
    except Exception as e:
        try: ok = getattr(b, fn)(ses); break
        except Exception as e2: print("fail", fn, e2)
pcbnew.SaveBoard(pcb, b)
tr = b.GetTracks()
nseg = sum(1 for t in tr if t.Type()==pcbnew.PCB_TRACE_T)
nvia = sum(1 for t in tr if t.Type()==pcbnew.PCB_VIA_T)
print("import SES ok=%s | segments=%d vias=%d" % (ok, nseg, nvia))
