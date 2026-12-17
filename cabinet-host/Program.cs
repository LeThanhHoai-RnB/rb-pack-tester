// Program.cs — P0 app thay Haosen: monitor CHỈ ĐỌC tủ Sinexcel. CLEAN-ROOM Red-Blue.
//   rb-cabinet-host --selftest            # kiểm codec (không cần tủ)
//   rb-cabinet-host --monitor <ip> [--secs N]   # đọc version + nghe realtime (mặc định ip 192.168.1.20)
using System.Text;
using RbCabinetHost;

static int SelfTest(bool verbose = false)
{
    int fails = 0;
    void CHK(bool ok, string m) { if (!ok) { Console.WriteLine("  FAIL: " + m); fails++; } else if (verbose) Console.WriteLine("  ok : " + m); }

    // 1. Khung yêu-cầu-đọc 0x3020 khớp mẫu đã xác minh trên tủ
    byte[] f = SxFrame.BuildRead((ushort)SxCmd.GdbVersion, 0x2A);
    byte[] want = { 0xEF,0xEF,0xEF,0xEF,0xEF,0xEF,0xEF,0xEF, 0x0A,0x00,
                    0x00,0x2A,0x01,0x01,0x20,0x30,0x00,0x00, 0xEE,0xEE };
    CHK(f.AsSpan().SequenceEqual(want), "BuildRead(0x3020,0x2A) khớp khung thật");

    // 2. Round-trip parse
    int used = SxFrame.TryParse(f, out var body, out var trl);
    CHK(used == f.Length && trl, "TryParse độ dài + trailer");
    CHK(SxFrame.CmdOf(body) == 0x3020, "CmdOf = 0x3020");
    CHK(body.Length == 8 && body[1] == 0x2A, "body đúng (sn=0x2A)");

    // 3. Chưa đủ byte -> 0 ; header sai -> -1
    CHK(SxFrame.TryParse(f.AsSpan(0, 12), out _, out _) == 0, "thiếu byte -> 0");
    CHK(SxFrame.TryParse(new byte[]{1,2,3,4,5,6,7,8,9,10,11,12}, out _, out _) == -1, "header sai -> -1");

    // 4. Lệnh GHI bị từ chối dựng khung
    bool threw = false;
    try { SxFrame.BuildRead((ushort)SxCmd.FileStart, 1); } catch { threw = true; }
    CHK(threw && SxReadable.IsWrite(0x0301), "từ chối dựng khung GHI 0x0301");

    // 5. Giải mã DC alarm (bit 51 E52 + bit 60 mất nguồn)
    long mask = (1L << 51) | (1L << 60);
    var names = DcAlarm.Decode(mask).ToList();
    CHK(names.Any(n => n.Contains("E52")) && names.Any(n => n.Contains("mất nguồn")), "DcAlarm decode bit51+bit60");
    {
        string and = Path.Combine(Path.GetTempPath(), "rb-alnames-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(and);
        File.WriteAllText(Path.Combine(and, DcAlarm.NamesFile), "{\"_note\":\"x\",\"dc\":{\"0\":\"TEN-0\",\"58\":\"KHAC\",\"99\":\"ngoai\",\"7\":5}}");
        int an = DcAlarm.LoadNames(and);
        CHK(an == 2 && DcAlarm.Name(0) == "TEN-0 (bit 0)" && DcAlarm.Name(58).Contains("DBC") && DcAlarm.Name(7).StartsWith("bit7") && DcAlarm.LoadNames(Path.Combine(and, "khong-co")) == 0 && DcAlarm.Name(0) == "TEN-0 (bit 0)",
            "DcAlarm: nạp thêm tên bit từ tệp của trạm; tên đã kiểm chéo được giữ; tệp thiếu không xoá tên đã nạp");
        File.WriteAllText(Path.Combine(and, DcAlarm.NamesFile), "{\"dc\":{}}"); DcAlarm.LoadNames(and); try { Directory.Delete(and, true); } catch { }
    }
    CHK(RigFlowSupervisor.StepUsable((int)ChannelStatus.Discharge) && RigFlowSupervisor.StepUsable((int)ChannelStatus.Charge) && RigFlowSupervisor.StepUsable((int)ChannelStatus.Shelve)
        && !RigFlowSupervisor.StepUsable((int)ChannelStatus.Complete) && !RigFlowSupervisor.StepUsable((int)ChannelStatus.Stop) && !RigFlowSupervisor.StepUsable((int)ChannelStatus.Disconnect) && !RigFlowSupervisor.StepUsable((int)ChannelStatus.Protect),
        "Quy trình nhiều bước: không xét số bước của tủ khi kênh chưa chạy bước (trạng thái cũ Complete/Stop của lần trước)");
    CHK(DcAlarm.Name(4).Contains("thấp áp") && DcAlarm.Name(58).Contains("DBC") && DcAlarm.Name(6).Contains("chưa nối"), "DcAlarm bit4/bit6/bit58 theo quy tắc bit i -> mục i+2");

    // 6. Ghép mảnh + dispatch (PORT parse-rt.ps1): frame = EF×8 | len | ver sn num idx | payload
    byte[] Frame(byte ver, byte sn, byte num, byte idx, byte[] pl) {
        var fr = new List<byte>(); for (int k = 0; k < 8; k++) fr.Add(0xEF);
        int ln = pl.Length + 6; fr.Add((byte)(ln & 0xFF)); fr.Add((byte)(ln >> 8));
        fr.Add(ver); fr.Add(sn); fr.Add(num); fr.Add(idx); fr.AddRange(pl); return fr.ToArray();
    }
    var m1 = SxRealtime.Scan(Frame(8, 0x2A, 1, 1, new byte[]{0x04,0x10, 1,2,3,4})).ToList();
    CHK(m1.Count == 1 && SxRealtime.KindOf(m1[0]) == RtKind.Bms, "scan 1 mảnh -> 0x1004");
    var two = Frame(8, 0x30, 2, 1, new byte[]{0x01,0x10, 0xAA,0xBB})
              .Concat(Frame(8, 0x30, 2, 2, new byte[]{0xCC,0xDD})).ToArray();
    var m2 = SxRealtime.Scan(two).ToList();
    CHK(m2.Count == 1 && m2[0].Cmd == 0x1001 && m2[0].Data.Length == 6
        && m2[0].Data[4] == 0xCC && m2[0].Data[5] == 0xDD, "ghép 2 mảnh SN=0x30 -> 0x1001");

    // 7. Bóc 0x3014 cửa sổ kênh (verify vs gdb-info.json: CH1=[390,320,53,-53,21000,-21000])
    var pay = new List<byte> { 0x14, 0x30, 0, 0, 0, 0, 0x01, 0x00 };   // cmd + ret + count=1
    pay.AddRange(new byte[] { 0x01, 0x00 });                          // Id = 1
    foreach (var v in new[] { 390.0, 320.0, 53.0, -53.0, 21000.0, -21000.0 })
        pay.AddRange(BitConverter.GetBytes(v));
    var win = SxGdb.DecodeChannelWindow(pay.ToArray());
    CHK(win.Count == 1 && win[0].Id == 1 && win[0].Vhigh == 390 && win[0].Vlow == 320
        && win[0].Imax == 53 && win[0].Imin == -53 && win[0].Pmax == 21000 && win[0].Pmin == -21000,
        "0x3014 DecodeChannelWindow CH1 khớp gdb-info.json");
    CHK(SxGdb.DecodeChannelWindow(pay.ToArray().AsSpan(0, 20).ToArray()).Count == 0, "0x3014 record ngắn -> rỗng");

    // 8. SafetyGuard FAIL-SAFE (P1)
    var es = new MockEstop(false);
    var g = new SafetyGuard(es);
    bool blk = false; try { g.RequireWrite("x"); } catch (SafetyBlockedException) { blk = true; }
    CHK(blk && g.State == SafetyState.Disarmed, "guard: disarmed -> RequireWrite ném");
    CHK(!g.Arm() && g.State == SafetyState.Tripped, "guard: Arm khi E-STOP mất -> TRIP");
    es.EstopOk = true;
    CHK(!g.Arm(), "guard: còn TRIP thì Arm fail tới khi Reset");
    CHK(g.Reset() && g.Arm() && g.WriteAllowed(), "guard: Reset+Arm (E-STOP ok) -> cho ghi");
    es.EstopOk = false;
    CHK(!g.WriteAllowed() && g.State == SafetyState.Tripped, "guard: mất E-STOP khi đang Armed -> TRIP chốt");

    // 9. Pci1734Do map DO + gating
    CHK(Pci1734Do.BitOf(1, ChLine.Contactor) == 0 && Pci1734Do.BitOf(3, ChLine.Contactor) == 16
        && Pci1734Do.BitOf(4, ChLine.Kl15) == 27 && (int)Signal.Buzzer == 7, "Pci1734 map DO khớp khảo sát");
    CHK(Pci1734Do.DescribeBit(2) == "BMS+ ch1" && Pci1734Do.DescribeBit(16) == "C1 contactor ch3"
        && Pci1734Do.DescribeBit(4) == "đèn ĐỎ" && Pci1734Do.DescribeBit(7) == "CÒI"
        && Pci1734Do.DescribeBit(12) == "B1 (relay B)" && Pci1734Do.DescribeBit(15) == "B4 (relay B)"
        && Pci1734Do.DescribeBit(20).StartsWith("(chưa thấy"), "DescribeBit nhãn DO-walk (R23 mục 1)");
    var es2 = new MockEstop(true); var g2 = new SafetyGuard(es2);
    var mdo = new MockDigitalOut(); var pci = new Pci1734Do(mdo, g2);
    bool blk2 = false; try { pci.SetLine(2, ChLine.Relay, true); } catch (SafetyBlockedException) { blk2 = true; }
    CHK(blk2 && !mdo.GetBit(9), "Pci1734: chưa ARM -> SetLine bị chặn, DO không đổi");
    g2.Arm(); pci.WakeBms(3);
    CHK(mdo.GetBit(18) && mdo.GetBit(19), "Pci1734: WakeBms ch3 bật BMS+(18)+KL15(19)");
    pci.DropChannel(3);
    CHK(!mdo.GetBit(16) && !mdo.GetBit(18) && !mdo.GetBit(19), "Pci1734: DropChannel hạ hết kênh");

    // 10. CanetPump nhịp + gating (đồng hồ ảo)
    var mcan = new MockCanPort(); var pump = new CanetPump(mcan, g2);
    pump.Add(0x1826F456, 50, () => new byte[8]);
    pump.Add(0x182756F4, 100, () => new byte[8]);
    g2.Disarm();
    CHK(pump.Tick(0) == 0 && mcan.Sent.Count == 0, "CanetPump: chưa ARM -> không bơm");
    g2.Arm();
    CHK(pump.Tick(0) == 2, "CanetPump: t=0 bơm cả 2 ID");
    CHK(pump.Tick(60) == 1 && mcan.CountId(0x1826F456) == 2, "CanetPump: t=60 chỉ ID 50ms tới hạn");

    // 11. Modbus RTU CRC (vector chuẩn "123456789" = 0x4B37) + round-trip khung
    CHK(ModbusRtu.Crc16(Encoding.ASCII.GetBytes("123456789")) == 0x4B37, "Modbus CRC16 vector chuẩn");
    var rh = ModbusRtu.ReadHolding(1, 0, 2);
    CHK(rh.Length == 8 && rh[0] == 1 && rh[1] == 3 && rh[5] == 2
        && (ushort)(rh[6] | (rh[7] << 8)) == ModbusRtu.Crc16(rh.AsSpan(0, 6)), "Modbus ReadHolding khung+CRC");
    var resp = new byte[] { 1, 3, 4, 0x00, 0xFA, 0x01, 0x2C, 0, 0 };
    ushort cc = ModbusRtu.Crc16(resp.AsSpan(0, 7)); resp[7] = (byte)cc; resp[8] = (byte)(cc >> 8);
    var regs = ModbusRtu.ParseHolding(resp);
    CHK(regs != null && regs[0] == 250 && regs[1] == 300, "Modbus ParseHolding bóc 2 reg");
    resp[8] ^= 0xFF; CHK(ModbusRtu.ParseHolding(resp) == null, "Modbus ParseHolding từ chối CRC sai");

    // 12. ZLG CANET-2E-U codec 14B (ID little-endian + channel) — XÁC MINH qua RE
    var enc = new ZlgCanet2EU().Encode(0x215, new byte[8] { 1, 2, 3, 4, 5, 6, 7, 8 }, false, 0);
    CHK(enc.Length == 14 && enc[0] == 0x08 && enc[1] == 0 && enc[2] == 0x15 && enc[3] == 0x02
        && enc[4] == 0 && enc[6] == 1 && enc[13] == 8, "ZLG CANET-2E-U encode 0x215 DLC8 (ID LE)");
    var encE = new ZlgCanet2EU().Encode(0x18FF50E5, new byte[] { 0xAA }, true, 1);
    CHK((encE[0] & 0x80) != 0 && (encE[0] & 0x0F) == 1 && encE[1] == 1 && encE[2] == 0xE5, "ZLG CANET EFF + channel + ID LE");

    // 13. DBC signal pack — Intel (@1) vector tự tính
    var si16 = new DbcSignal { StartBit = 0, Length = 16, LittleEndian = true };
    var d8 = new byte[8]; SignalCodec.PackRaw(si16, 0x1234, d8);
    CHK(d8[0] == 0x34 && d8[1] == 0x12 && SignalCodec.UnpackRaw(si16, d8) == 0x1234, "Intel pack 0x1234 LSB-first");
    var sHi = new DbcSignal { StartBit = 8, Length = 8, LittleEndian = true };
    SignalCodec.PackRaw(sHi, 0xAB, d8); CHK(d8[1] == 0xAB, "Intel pack @bit8");

    // 14. Motorola (@0) sawtooth + signed
    var sm = new DbcSignal { StartBit = 7, Length = 16, LittleEndian = false };
    var dm = new byte[8]; SignalCodec.PackRaw(sm, 0x1234, dm);
    CHK(dm[0] == 0x12 && dm[1] == 0x34 && SignalCodec.UnpackRaw(sm, dm) == 0x1234, "Motorola pack 0x1234 big-endian");
    var sms = new DbcSignal { StartBit = 7, Length = 8, LittleEndian = false, Signed = true };
    var dms = new byte[8]; SignalCodec.PackRaw(sms, -1, dms);
    CHK(dms[0] == 0xFF && SignalCodec.UnpackRaw(sms, dms) == -1, "Motorola signed -1 round-trip");

    // 15. Parse DBC tổng hợp + factor/offset + BmsSim bơm qua pump
    string dbcTxt = "BO_ 533 TestMsg: 8 ECU\n SG_ Current : 0|16@1- (0.1,-400) [-400|400] \"A\" T\n"
                  + " SG_ Flag : 16|8@1+ (1,0) [0|255] \"\" T\nBA_ \"GenMsgCycleTime\" BO_ 533 50 ;\n";
    var dbc = Dbc.Parse(dbcTxt);
    var msg = dbc.ById(0x215);
    CHK(msg != null && msg.Name == "TestMsg" && msg.CycleMs == 50 && msg.Sig("Current") != null, "DBC parse BO_/SG_/cycle");
    var enc2 = new MockCanPort(); var g3 = new SafetyGuard(new MockEstop(true)); g3.Arm();
    var pump2 = new CanetPump(enc2, g3); var sim = new BmsSim(dbc, pump2) { Vf3FrameGuard = false };
    sim.Set("TestMsg", "Current", 0.0); sim.Set("TestMsg", "Flag", 5);
    var pl = sim.Encode(msg!);
    CHK(Math.Abs(SignalCodec.UnpackPhys(msg!.Sig("Current")!, pl)) < 0.05 && pl[2] == 5, "BmsSim encode Current=0A(raw4000)+Flag=5");
    CHK(sim.Register(new[] { ("TestMsg", 0) }) == 1 && pump2.Tick(0) == 1 && enc2.CountId(0x215) == 1, "BmsSim -> pump bơm 0x215");

    // 16. Log 0x3101/3102 decode (dữ liệu tổng hợp)
    byte[] LogPayload(ushort cmd, string text)
    {
        var t = Encoding.ASCII.GetBytes(text); var p = new byte[12 + t.Length];
        p[0] = (byte)cmd; p[1] = (byte)(cmd >> 8); BitConverter.GetBytes((uint)t.Length).CopyTo(p, 6); t.CopyTo(p, 12); return p;
    }
    var hist = SxGdb.DecodeHistory(LogPayload(0x3101,
        "[NEXT]\n0003\n\n\n[SIZE]\n0002\n\n\n[RECORD]\n0000/A/B/0/2026-01-01 00:00:00/-------------------/0\n0001/C/D/0/2026-01-01 00:01:00/2026-01-01 00:02:00/1\n"));
    CHK(hist != null && hist.Next == 3 && hist.Size == 2 && hist.Records.Count == 2
        && hist.Records[0].CodeA == "A" && hist.Records[0].Open && !hist.Records[1].Open && hist.Records[1].Flag == "1",
        "0x3101 history decode (next/size/open/flag)");
    var op = SxGdb.DecodeOpLog(LogPayload(0x3102,
        "[NEXT]\n0001\n\n\n[SIZE]\n0001\n\n\n[RECORD]\n0000/2026-05-21 18:29:58/0060/MSG/065794/0000000000/0000000000\n"));
    CHK(op != null && op.Next == 1 && op.Records.Count == 1 && op.Records[0].OpType == "0060"
        && op.Records[0].OperateName == "MSG" && op.Records[0].ModuleNum == "065794"
        && op.Records[0].ModifiedValue == "0000000000", "0x3102 oplog decode (type/name/module/value)");
    CHK(SxGdb.DecodeHistory(LogPayload(0x3102, "[NEXT]\n0\n")) == null, "0x3101 từ chối payload sai cmd");

    // 17. CRC8 (FACT R06: CRC-8/SAE-J1850 có xorout, check 0x4B) + đối chiếu frame thật .asc + BmsSim frame-guard
    CHK(Crc8.J1850Xor(Encoding.ASCII.GetBytes("123456789")) == 0x4B, "CRC8 J1850-xorout check=0x4B (FACT R06)");
    // Frame thật từ trace .asc: Byte0 = CRC trên Byte1..7 (14/14 khớp). 0x215: 53 00 00 00 00 36 36 00
    CHK(Crc8.J1850Xor(new byte[] { 0x00,0x00,0x00,0x00,0x36,0x36,0x00 }) == 0x53, "CRC8 khớp frame thật 0x215 (Byte0=0x53)");
    CHK(Crc8.J1850Xor(new byte[] { 0xF0,0x00,0x00,0x00,0x00,0xFF,0xFF }) == 0x26, "CRC8 khớp frame thật 0x125 (Byte0=0x26)");
    var vdbc = Dbc.Parse("BO_ 374 Msg176: 8 BMS\n SG_ Checksum_x : 7|8@0+ (1,0) [0|255] \"\" T\n SG_ Rolling_Counter_x : 11|4@0+ (1,0) [0|15] \"\" T\n SG_ HVPackVol : 23|16@0+ (0.1,0) [0|1000] \"V\" T\n SG_ HVLinkVol : 39|16@0+ (0.1,0) [0|1000] \"V\" T\n");
    var ve = new MockCanPort(); var vg = new SafetyGuard(new MockEstop(true)); vg.Arm();
    var vsim = new BmsSim(vdbc, new CanetPump(ve, vg)) { Rolling = 5 };   // Vf3FrameGuard mặc định bật
    vsim.Set("Msg176", "HVPackVol", 345.0); vsim.Set("Msg176", "HVLinkVol", 345.0);
    var vp = vsim.Encode(vdbc.ById(0x176)!);
    CHK(BitConverter.ToString(vp) == "6C-05-0D-7A-0D-7A-00-00", "BmsSim frame-guard 0x176 rolling5 (RC nibble thấp + CRC xorout) == 6C 05 0D 7A 0D 7A 00 00");

    // 18. 0x3011 DC module decode + alarm bit (byte-map SPEC-offset DeepSeek)
    var dcp = new byte[8 + 224];
    dcp[0] = 0x11; dcp[1] = 0x30; dcp[6] = 1;                       // cmd 0x3011, count=1
    BitConverter.GetBytes((short)2).CopyTo(dcp, 8 + 0);            // module=2
    BitConverter.GetBytes(40.0).CopyTo(dcp, 8 + 40);              // TempC
    BitConverter.GetBytes(1094.0).CopyTo(dcp, 8 + 48);           // BusVolt
    BitConverter.GetBytes(53.0).CopyTo(dcp, 8 + 64);            // Current
    BitConverter.GetBytes((1L << 6) | (1L << 19)).CopyTo(dcp, 8 + 144);  // alarm: PIN CHƯA NỐI + E-STOP
    var dcm = SxGdb.DecodeDcModule(dcp);
    CHK(dcm.Count == 1 && dcm[0].Module == 2 && dcm[0].TempC == 40 && dcm[0].BusVolt == 1094 && dcm[0].Current == 53,
        "0x3011 DC module decode field @40/48/64");
    var dcal = ModuleAlarm.DecodeDc(dcm[0].Alarm).ToList();
    CHK(dcal.Any(s => s.Contains("PIN CHƯA NỐI")) && dcal.Any(s => s.Contains("E-STOP")), "DC module alarm bit6+bit19");
    CHK(SxGdb.DecodeDcModule(dcp.AsSpan(0, 20).ToArray()).Count == 0 || SxGdb.DecodeDcModule(dcp).Count == 1, "0x3011 record ngắn an toàn");

    // 19. SxWrite FileStart byte-exact (FACT) + BuildWrite khung + orchestrator chuỗi Start
    var fs = SxWrite.FileStart("abc", 5, "db", 1, 2);
    CHK(fs.Length == 86 + 4 && fs[0] == (byte)'a' && fs[40] == 5 && fs[44] == (byte)'d'
        && fs[84] == 2 && fs[86] == 1 && fs[88] == 2, "SxWrite.FileStart layout @0/40/44/84/86, dài 86+2N (khớp StartCmd.pack của Haosen)");
    var wf = SxWrite.BuildWrite((ushort)SxCmd.FileStart, fs, 0x11);
    CHK(wf[0] == 0xEF && wf[8 + 2 + 4] == 0x01 && wf[8 + 2 + 5] == 0x03 && wf[^1] == 0xEE, "BuildWrite khung 0x0301 (cmd @body+4)");
    bool wblk = false; var gw0 = new SafetyGuard(new MockEstop(false));
    try { new GuardedWriter(new MockWriter(), gw0).Send(0x0301, fs); } catch (SafetyBlockedException) { wblk = true; }
    CHK(wblk, "GuardedWriter chặn khi chưa an toàn");

    // Chạy orchestrator tới FileStart (mock devices + feedback sẵn sàng)
    var oes = new MockEstop(true); var og = new SafetyGuard(oes); og.Arm();
    var odo = new MockDigitalOut(); var opci = new Pci1734Do(odo, og);
    var ocan = new MockCanPort(); var opump = new CanetPump(ocan, og);
    var owr = new MockWriter(); var ogw = new GuardedWriter(owr, og);
    var orch = new StartOrchestrator(og, opci, odo, opump, ogw, new StartConfig { Channel = 1, StepGuid = "S", HistoryDb = "H", BmsPowerSettleMs = 1500 });
    var fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
    long t = 0; for (int k = 0; k < 20 && orch.Phase != StartPhase.Running; k++) { orch.Advance(fb, t); t += 1000; }
    CHK(orch.Phase == StartPhase.Running && owr.Count((ushort)SxCmd.FileStart) == 1 && owr.Count((ushort)SxCmd.MapDbcToCh) == 0,
        "orchestrator tới Running + phát FileStart, KHÔNG gửi 0x0106 khi hồ sơ không cho bảng CAN");
    CHK(odo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && odo.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)), "orchestrator bật BMS+/KL15");

    // Stop ÊM (0x0302): phát lệnh dừng qua guard + mở relay + phase Stopped
    orch.Stop("vận hành dừng");
    CHK(orch.Phase == StartPhase.Stopped && owr.Count((ushort)SxCmd.Stop) == 1, "orchestrator Stop êm -> phát 0x0302 + phase Stopped");
    CHK(!odo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && !odo.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)), "Stop êm -> mở relay BMS+/KL15");
    var fstop = SxWrite.FileStop(3);
    CHK(fstop.Length == 4 && fstop[0] == 1 && fstop[2] == 3, "SxWrite.FileStop(0x0302) layout [count=1][ch=3]");
    // Stop khi guard ĐÃ TRIP: không phát được 0x0302 nhưng VẪN mở relay (fail-safe)
    var seOk = new MockEstop(true); var sg = new SafetyGuard(seOk); sg.Arm();
    var sdo = new MockDigitalOut(); var spci = new Pci1734Do(sdo, sg); var swr = new MockWriter();
    var sorch = new StartOrchestrator(sg, spci, sdo, new CanetPump(new MockCanPort(), sg), new GuardedWriter(swr, sg), new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
    sorch.Advance(fb, 0); sorch.Advance(fb, 0); sorch.Advance(fb, 0);   // bật BMS+
    seOk.EstopOk = false;                                               // E-STOP mất -> guard chặn ghi
    sorch.Stop("dừng khi mất an toàn");
    CHK(sorch.Phase == StartPhase.Stopped && swr.Count((ushort)SxCmd.Stop) == 1 && !sdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)),
        "Stop khi guard trip (E-STOP) -> 0x0302 VẪN tới tủ (chỉ riêng Stop) và mở relay");

    // E-STOP trip giữa chừng -> ABORT: tắt DO
    var oes2 = new MockEstop(true); var og2 = new SafetyGuard(oes2); og2.Arm();
    var odo2 = new MockDigitalOut(); var opci2 = new Pci1734Do(odo2, og2);
    var orch2 = new StartOrchestrator(og2, opci2, odo2, new CanetPump(new MockCanPort(), og2), new GuardedWriter(new MockWriter(), og2), new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
    orch2.Advance(fb, 0); orch2.Advance(fb, 0); orch2.Advance(fb, 0);   // tiến vài bước (bật BMS+)
    oes2.EstopOk = false;                                               // nhấn E-STOP
    orch2.Advance(fb, 100);
    CHK(orch2.Phase == StartPhase.Aborted && !odo2.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)), "orchestrator E-STOP -> ABORT tắt DO");

    // WMS executor: /api/run/stop -> CabinetExecutor.Stop(ch) -> orchestrator.Stop() phát 0x0302
    var xe = new MockEstop(true); var xg = new SafetyGuard(xe); xg.Arm();
    var xdo = new MockDigitalOut(); var xpci = new Pci1734Do(xdo, xg); var xwr = new MockWriter();
    var xorch = new StartOrchestrator(xg, xpci, xdo, new CanetPump(new MockCanPort(), xg), new GuardedWriter(xwr, xg), new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
    for (int k = 0; k < 20 && xorch.Phase != StartPhase.Running; k++) xorch.Advance(fb, 0);
    var exec = new CabinetExecutor(); exec.Register(1, xorch);
    CHK(exec.IsRunning(1) && exec.Stop(1) && xorch.Phase == StartPhase.Stopped && xwr.Count((ushort)SxCmd.Stop) == 1,
        "WMS executor Stop(1) -> orchestrator.Stop phát 0x0302 + gỡ đăng ký");
    CHK(!exec.IsRunning(1) && !exec.Stop(1) && !exec.Stop(2), "WMS executor Stop kênh không chạy -> false");

    // === P0: lệnh điều khiển kênh 0x0303..0x0310 (ChannelControl) ===
    var p0g = new SafetyGuard(new MockEstop(true)); p0g.Arm();
    var p0wr = new MockWriter(); var p0cc = new ChannelControl(new GuardedWriter(p0wr, p0g), "guid-1", "his-1");
    p0cc.Pause(1); p0cc.Continue(1); p0cc.Jump(1, 5); bool p0rsBlocked = false; try { p0cc.Reset(1); } catch (SafetyBlockedException) { p0rsBlocked = true; } p0cc.MarkComplete(1); p0cc.ClearFault(1);
    CHK(p0wr.Count((ushort)SxCmd.Pause) == 1 && p0wr.Count((ushort)SxCmd.Continue) == 1 && p0wr.Count((ushort)SxCmd.Jump) == 1
        && p0rsBlocked && p0wr.Count((ushort)SxCmd.ResetStep) == 0 && p0wr.Count((ushort)SxCmd.MarkComplete) == 1 && p0wr.Count((ushort)SxCmd.ClearFault) == 1,
        "ChannelControl phát 0x0303..0x0310; 0x0306 Reset bị CẤM (không tới tủ)");
    {   // lệnh cấm + Stop khi E-STOP
        var fbE = new MockEstop(true); var fbG = new SafetyGuard(fbE); fbG.Arm(); var fbW = new MockWriter(); var fbGw = new GuardedWriter(fbW, fbG);
        bool b1 = false, b2 = false; try { fbGw.Send(0x0306, new byte[4]); } catch (SafetyBlockedException) { b1 = true; } try { fbGw.Send(0x0106, new byte[4]); } catch (SafetyBlockedException) { b2 = true; }
        CHK(b1 && b2 && fbW.Sent.Count == 0 && SxReadable.IsForbidden(0x0306) && SxReadable.IsForbidden(0x0106) && !SxReadable.IsForbidden(0x0302), "0x0306 và 0x0106 bị cấm ngay ở cổng ghi, guard đang ARM cũng không qua");
        fbE.EstopOk = false;
        bool b3 = false; try { fbGw.Send(0x0301, new byte[4]); } catch (SafetyBlockedException) { b3 = true; }
        CHK(b3 && fbGw.SendStopAlways(1) && fbW.Count(0x0302) == 1 && fbW.Sent.Count == 1, "E-STOP nhấn: Start bị chặn nhưng Stop 0x0302 vẫn tới tủ");
    }
    var p0op = SxWrite.ChannelList(2);
    CHK(p0op.Length == 4 && BitConverter.ToInt16(p0op, 0) == 1 && BitConverter.ToInt16(p0op, 2) == 2, "Pause/Continue/Complete/ClearFault layout [chNumber=1][ch=2] (như Haosen)");
    var p0go = SxWrite.Goto("G", 7, 2, 3);
    CHK(p0go.Length == 50 && p0go[0] == (byte)'G' && BitConverter.ToInt32(p0go, 40) == 7 && BitConverter.ToInt16(p0go, 44) == 2 && BitConverter.ToInt16(p0go, 48) == 3, "Jump(0x0305) layout [guid40][stepId][chNumber][chMap]");
    var p0gs = SxWrite.GotoByStepId(3, 7, 1, 2);
    CHK(p0gs.Length == 14 && BitConverter.ToInt32(p0gs, 0) == 3 && BitConverter.ToInt32(p0gs, 4) == 7 && BitConverter.ToInt16(p0gs, 8) == 2 && BitConverter.ToInt16(p0gs, 12) == 2, "0x030C nhảy theo stepId: 10 + 2N byte");
    CHK(SxWrite.ClearVoiceLight(1).Length == 4 && SxReadable.IsWrite(0x0307) && SxReadable.IsWrite(0x0309) && SxReadable.IsWrite(0x030A) && SxReadable.IsWrite(0x030C), "0x030A 4 byte; 0x0307/0309/030A/030C là lệnh GHI (qua guard)");
    {   // R27: mã phụ, tên 36–43, TimeSync, yêu cầu đọc có danh sách id
        var a12 = new SxAck(65548, Array.Empty<(short, short)>());
        CHK(a12.Code == 12 && a12.Sub == 1 && a12.ToString().Contains("mã 12-1"), "ret 65548 -> mã 12, mã phụ 1");
        CHK(SxRet.Name(43) != "chưa có tên" && SxRet.Name(36) != "chưa có tên" && SxRet.Name(44) == "chưa có tên", "tên mã trả về đủ 0..43");
        var ts = SxWrite.TimeSync(new DateTime(1970, 1, 2));
        CHK(ts.Length == 8 && BitConverter.ToDouble(ts, 0) == 86400000.0 && SxReadable.IsWrite(0x0001), "0x0001 TimeSync 8 byte = ms từ 1970 (giờ địa phương); là lệnh GHI");
        var rq = SxFrame.BuildRead(0x3011, 129, 1, 2, 3, 4);
        CHK(Convert.ToHexString(rq.AsSpan(14, 12)) == "113004000100020003000400", "0x3011 yêu cầu đọc kèm [count=4][1,2,3,4] (khớp khung đo 28/11)");
        CHK(SxFrame.BuildRead(0x3020, 1).Length == 8 + 2 + 8 + 2, "đọc không danh sách giữ nguyên khung cũ");
    }
    var p0ak = new SxAck(65546, Array.Empty<(short, short)>());
    CHK(p0ak.Code == 10 && p0ak.Meaning.Contains("DC") && new SxAck(27, Array.Empty<(short, short)>()).Meaning.Contains("mất điện") && SxRet.Name(999) == "chưa có tên", "mã trả về của tủ: 65546 -> mã 10, 27 -> mất điện (như gặp trên tủ 07/12)");
    var p0rs = SxWrite.ResetStep("G", 4, 9, "H", 1);
    CHK(p0rs.Length == 89 && BitConverter.ToInt32(p0rs, 40) == 4 && p0rs[44] == 9 && p0rs[45] == (byte)'H' && BitConverter.ToInt16(p0rs, 85) == 1 && BitConverter.ToInt16(p0rs, 87) == 1, "ResetStep(0x0306) layout [guid40][stepId][action][his40][chNumber][chMap]");
    { var ng = new ChannelControl(new GuardedWriter(new MockWriter(), p0g)); bool thr = false; try { ng.Jump(1, 2); } catch (InvalidOperationException) { thr = true; } CHK(thr, "Jump không có GUID quy trình -> từ chối, không gửi khung sai"); }
    var p0bc = SxWrite.SetBarcode(1, "VF3ABC");
    CHK(p0bc.Length == 132 && BitConverter.ToInt16(p0bc, 0) == 1 && BitConverter.ToInt16(p0bc, 2) == 1 && p0bc[4] == (byte)'V' && p0bc[10] == 0,
        "SetBarcode(0x0401) layout [chNumber i16][chId i16][barcode 128]");
    var p0dc = SxWrite.Drycontact(3, 7, true);
    CHK(p0dc.Length == 10 && BitConverter.ToInt16(p0dc, 0) == 1 && BitConverter.ToInt16(p0dc, 2) == 3 && BitConverter.ToInt16(p0dc, 4) == 7 && BitConverter.ToInt32(p0dc, 6) == 1,
        "Drycontact(0x050B) layout [chNumber][chMap][id i16][action i32] = 10 byte");
    var p0g2 = new SafetyGuard(new MockEstop(true));   // chưa Arm -> chặn
    var p0wr2 = new MockWriter(); var p0cc2 = new ChannelControl(new GuardedWriter(p0wr2, p0g2));
    bool p0blk = false; try { p0cc2.Pause(1); } catch (SafetyBlockedException) { p0blk = true; }
    CHK(p0blk && p0wr2.Count((ushort)SxCmd.Pause) == 0, "ChannelControl chặn khi chưa an toàn");

    // === P0: đèn tháp SetTower (DO4-7) ===
    var p0tg = new SafetyGuard(new MockEstop(true)); p0tg.Arm();
    var p0tdo = new MockDigitalOut(); var p0tpci = new Pci1734Do(p0tdo, p0tg);
    p0tpci.SetTower(true, false, true, true);
    CHK(p0tdo.GetBit((int)Signal.Red) && !p0tdo.GetBit((int)Signal.Yellow) && p0tdo.GetBit((int)Signal.Green) && p0tdo.GetBit((int)Signal.Buzzer),
        "SetTower set DO4-7 đúng");

    // === P0: cổng cách điện thật (ngưỡng ≥50kΩ) ===
    var p0ig = new SafetyGuard(new MockEstop(true)); p0ig.Arm();
    var p0ido = new MockDigitalOut(); var p0ipci = new Pci1734Do(p0ido, p0ig);
    var p0iorch = new StartOrchestrator(p0ig, p0ipci, p0ido, new CanetPump(new MockCanPort(), p0ig), new GuardedWriter(new MockWriter(), p0ig),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, InsulationMinKohm = 50 });
    var p0ifb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368, InsulationKohm = 30 };
    for (int k = 0; k < 20 && p0iorch.Phase != StartPhase.Error && p0iorch.Phase != StartPhase.Running; k++) p0iorch.Advance(p0ifb, 0);
    CHK(p0iorch.Phase == StartPhase.Error, "cách điện 30<50kΩ -> Error (không vào bước)");

    // === P0: barcode 0x0401 gửi trước FileStart ===
    var p0bg = new SafetyGuard(new MockEstop(true)); p0bg.Arm();
    var p0bdo = new MockDigitalOut(); var p0bpci = new Pci1734Do(p0bdo, p0bg); var p0bwr = new MockWriter();
    var p0borch = new StartOrchestrator(p0bg, p0bpci, p0bdo, new CanetPump(new MockCanPort(), p0bg), new GuardedWriter(p0bwr, p0bg),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, BarCode = "VF3-0001" });
    for (int k = 0; k < 20 && p0borch.Phase != StartPhase.Running; k++) p0borch.Advance(fb, 0);
    CHK(p0bwr.Count((ushort)SxCmd.SetBarcode) == 1 && p0bwr.Count((ushort)SxCmd.FileStart) == 1, "barcode 0x0401 gửi trước FileStart");

    // === P0: WMS executor Ctl (pause/continue/…) ===
    var p0wg = new SafetyGuard(new MockEstop(true)); p0wg.Arm();
    var p0wdo = new MockDigitalOut(); var p0wpci = new Pci1734Do(p0wdo, p0wg); var p0wwr = new MockWriter();
    var p0worch = new StartOrchestrator(p0wg, p0wpci, p0wdo, new CanetPump(new MockCanPort(), p0wg), new GuardedWriter(p0wwr, p0wg), new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
    for (int k = 0; k < 20 && p0worch.Phase != StartPhase.Running; k++) p0worch.Advance(fb, 0);
    var p0exec = new CabinetExecutor(); p0exec.Register(1, p0worch, new ChannelControl(new GuardedWriter(p0wwr, p0wg)));
    CHK(p0exec.Ctl("pause", 1, 0).ok && p0wwr.Count((ushort)SxCmd.Pause) == 1, "WMS Ctl pause -> 0x0303");
    CHK(!p0exec.Ctl("pause", 2, 0).ok, "WMS Ctl kênh không có phiên -> false");

    // === P1: cutoff mới (energy/power/−ΔV/DCIR) — logic engine ===
    CHK(new Cutoff { Type = CutoffType.Energy, Cmp = Cmp.Ge, Value = 40 }.Met(new StepMeas { EnergyWh = 50 }), "cutoff Energy ≥ ngưỡng");
    CHK(new Cutoff { Type = CutoffType.Power, Cmp = Cmp.Ge, Value = 20000 }.Met(new StepMeas { V = 400, I = 52 }), "cutoff Power |V*I| ≥");
    CHK(new Cutoff { Type = CutoffType.DeltaVNeg, Cmp = Cmp.Ge, Value = 0.03 }.Met(new StepMeas { DvNeg = 0.05 }), "cutoff −ΔV ≥");
    {   // bước TẮT không được nạp xuống tủ (LoadActive)
        string laf = Path.Combine(Path.GetTempPath(), "rb-la-" + Guid.NewGuid().ToString("N") + ".json");
        string J3(string en1, string en3, string extra = "") => "{\"Name\":\"t\",\"Steps\":[" +
            "{\"Name\":\"Xa\",\"Enabled\":" + en1 + ",\"Mode\":\"CC\",\"Current\":-52,\"Cutoffs\":[{\"Type\":\"Soc\",\"Cmp\":\"Le\",\"Value\":31,\"Action\":\"Next\"}]}," +
            "{\"Name\":\"Sac\",\"Mode\":\"CC\",\"Current\":52,\"Cutoffs\":[{\"Type\":\"Soc\",\"Cmp\":\"Ge\",\"Value\":31,\"Action\":\"Next\"" + extra + "},{\"Type\":\"Time\",\"Cmp\":\"Ge\",\"Value\":3000,\"Action\":\"Stop\"}]}," +
            "{\"Name\":\"Nghi\",\"Enabled\":" + en3 + ",\"Mode\":\"Rest\",\"Cutoffs\":[{\"Type\":\"Time\",\"Cmp\":\"Ge\",\"Value\":300,\"Action\":\"Stop\"}]}]}";
        try
        {
            File.WriteAllText(laf, J3("true", "true")); var la0 = TestFlow.LoadActive(laf);
            CHK(la0.Steps.Count == 3 && la0.ActiveNote == "" && la0.Steps[1].Cutoffs[0].Action == CutoffAction.Next, "LoadActive: không bước nào tắt -> giữ nguyên");
            File.WriteAllText(laf, J3("false", "true")); var la1 = TestFlow.LoadActive(laf);
            CHK(la1.Steps.Count == 2 && la1.Steps[0].Name == "Sac" && la1.Steps.All(s => s.Current >= 0) && la1.ActiveNote != "", "LoadActive: bước xả TẮT -> không còn trong danh sách nạp xuống tủ");
            CHK(SxWrite.AddStep(Guid.NewGuid().ToString(), 1, la1.Steps).Length < SxWrite.AddStep(Guid.NewGuid().ToString(), 1, TestFlow.Load(laf).Steps).Length, "LoadActive: gói nạp bước ngắn hơn khi bỏ bước tắt");
            File.WriteAllText(laf, J3("true", "false")); var la2 = TestFlow.LoadActive(laf);
            CHK(la2.Steps.Count == 2 && la2.Steps[^1].Name == "Sac" && la2.Steps[^1].Cutoffs.All(c => c.Action == CutoffAction.Stop), "LoadActive: bước cuối tắt -> 'Next' của bước cuối còn lại đổi thành 'Stop'");
            File.WriteAllText(laf, J3("false", "false").Replace("\"Mode\":\"CC\",\"Current\":52", "\"Enabled\":false,\"Mode\":\"CC\",\"Current\":52"));
            bool laAll = false; try { TestFlow.LoadActive(laf); } catch (InvalidDataException) { laAll = true; }
            CHK(laAll, "LoadActive: mọi bước tắt -> từ chối");
            File.WriteAllText(laf, J3("false", "true").Replace("\"Value\":31,\"Action\":\"Next\"},{\"Type\":\"Time\"", "\"Value\":31,\"Action\":\"JumpTo\"},{\"Type\":\"Time\""));
            bool laJ = false; try { TestFlow.LoadActive(laf); } catch (InvalidDataException) { laJ = true; }
            CHK(laJ, "LoadActive: có bước tắt + JumpTo -> từ chối");
        }
        finally { try { File.Delete(laf); } catch { } }
    }
    CHK(new Cutoff { Type = CutoffType.Dcir, Cmp = Cmp.Le, Value = 100 }.Met(new StepMeas { Dcir = 80 }), "cutoff DCIR ≤");
    var p1f = TestFlow.Parse("{\"steps\":[{\"name\":\"CC\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Energy\",\"cmp\":\"Ge\",\"value\":40,\"action\":\"Stop\"}]}]}");
    var p1r = new FlowRunner(p1f); p1r.Start(0); p1r.Tick(new StepMeas { EnergyWh = 50 }, 1000);
    CHK(p1r.State == FlowState.Complete, "FlowRunner cắt theo Energy -> Complete");

    // === P1: step mode mới encode 0x0202 (mã CHƯA CHỐT) ===
    var p1step = SxWrite.AddStep("G", 1, new List<TestStep> { new() { Name = "Pulse", Mode = StepMode.Pulse, Current = 52,
        Cutoffs = { new Cutoff { Type = CutoffType.Power, Cmp = Cmp.Ge, Value = 20000 } } } });
    CHK(p1step[60] == 10 && BitConverter.ToInt32(p1step, 65) == 0 && BitConverter.ToDouble(p1step, 69) == 1.0 && BitConverter.ToDouble(p1step, 77) == 52, "0x0202 Pulse -> stepname=10 + param type=0 radio=1 value=52");
    CHK(p1step[133] == 0, "0x0202 cutoff Power (PC-only) -> KHÔNG nạp tủ (cond.number=0, sau 4 param)");

    // === P1: thiết bị phụ (đo cách điện / buồng nhiệt) + LiveFeedback ===
    CHK(new MockInsulationMeter(75).ReadKohm() == 75, "MockInsulationMeter đọc kΩ");
    byte[] mbBody = { 1, 0x03, 0x02, 0x00, 0x4B };   // đáp Modbus: 1 reg = 0x004B = 75
    ushort mbCrc = ModbusRtu.Crc16(mbBody);
    byte[] mbResp = mbBody.Concat(new[] { (byte)(mbCrc & 0xFF), (byte)(mbCrc >> 8) }).ToArray();
    var insulMb = new InsulationMeterModbus(_ => mbResp, slave: 1, reg: 0, scaleKohmPerLsb: 1.0);
    CHK(insulMb.ReadKohm() == 75, "InsulationMeterModbus parse holding -> 75kΩ");
    var chamber = new MockThermalChamber(25); chamber.SetTempC(40);
    CHK(chamber.ReadTempC() == 40, "ThermalChamber set/đọc °C");
    // LiveFeedback nuôi cổng cách điện: 30kΩ < 50 -> orchestrator Error
    var lfg = new SafetyGuard(new MockEstop(true)); lfg.Arm();
    var lfdo = new MockDigitalOut(); var lfpci = new Pci1734Do(lfdo, lfg);
    var lf = new LiveFeedback(new MockInsulationMeter(30)) { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
    var lforch = new StartOrchestrator(lfg, lfpci, lfdo, new CanetPump(new MockCanPort(), lfg), new GuardedWriter(new MockWriter(), lfg),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, InsulationMinKohm = 50 });
    for (int k = 0; k < 20 && lforch.Phase != StartPhase.Error && lforch.Phase != StartPhase.Running; k++) lforch.Advance(lf, 0);
    CHK(lforch.Phase == StartPhase.Error, "LiveFeedback cách điện 30kΩ -> orchestrator Error");

    // === P1: song song kênh (Parallel) ===
    var pgr = new ParallelGroup(1, 2, 3);
    CHK(pgr.Count == 3 && Math.Abs(pgr.PerChannelCurrent(150) - 50) < 1e-9, "ParallelGroup gộp 3 kênh, chia dòng 150->50/kênh");
    var pmg = new ParallelManager(); pmg.Parallel(1, 2);
    CHK(pmg.InUse(1) && pmg.InUse(2) && pmg.GroupOf(2)?.Master == 1, "ParallelManager tạo nhóm + tra kênh");
    bool pxThrow = false; try { pmg.Parallel(2, 3); } catch (InvalidOperationException) { pxThrow = true; }
    CHK(pxThrow, "ParallelManager chặn kênh đã thuộc nhóm khác");
    CHK(pmg.UnParallel(1) && !pmg.InUse(2), "ParallelManager UnParallel gỡ nhóm");
    bool pvThrow = false; try { _ = new ParallelGroup(1, 1); } catch (ArgumentException) { pvThrow = true; }
    CHK(pvThrow, "ParallelGroup chặn master nằm trong slave");
    var pwire = ParallelWire.Cmd(new ParallelGroup(1, 2, 3), true);
    CHK(pwire.Length == 9 && pwire[0] == 1 && pwire[2] == 2 && pwire[^1] == 1, "ParallelWire.Cmd layout [master][count][slaves][on]");

    // === E-STOP đấu TX-RX: echo đúng nonce = NHẢ (an toàn); khác/mất = NHẤN/đứt (fail-safe) ===
    CHK(EstopLogic.IsSafe(0x5A, 0x5A), "E-STOP echo đúng nonce -> NHẢ = an toàn");
    CHK(!EstopLogic.IsSafe(0x5A, -1), "E-STOP không echo (nhấn/đứt) -> KHÔNG an toàn [fail-safe]");
    CHK(!EstopLogic.IsSafe(0x5A, 0x33), "E-STOP echo lệch nonce -> KHÔNG an toàn");
    CHK(EstopLogic.IsSafe(0xA7, 0xA7) && !EstopLogic.IsSafe(0xA7, 0x00), "E-STOP nonce khác: echo đúng=an toàn, khác=không");

    // === H1: timeout phase CHỜ -> ABORT (không giữ relay đóng mãi khi BMS không online) ===
    var h1g = new SafetyGuard(new MockEstop(true)); h1g.Arm();
    var h1do = new MockDigitalOut(); var h1pci = new Pci1734Do(h1do, h1g);
    var h1orch = new StartOrchestrator(h1g, h1pci, h1do, new CanetPump(new MockCanPort(), h1g), new GuardedWriter(new MockWriter(), h1g),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, PhaseTimeoutMs = 100 });
    var h1fb = new MockFeedback { BmsOnline = false, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };   // BMS KHÔNG online
    long h1t = 0; for (int k = 0; k < 40 && h1orch.Phase != StartPhase.Aborted; k++) { h1orch.Advance(h1fb, h1t); h1t += 50; }
    CHK(h1orch.Phase == StartPhase.Aborted && h1orch.Note.Contains("timeout") && !h1do.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)),
        "H1: phase chờ BMS quá hạn -> ABORT tắt DO");

    // === M1: Rolling Counter tăng mỗi khung (BMS thật loại khung nếu RC đứng) ===
    var m1dbc = Dbc.Parse("BO_ 374 M176: 8 B\n SG_ Checksum_x : 7|8@0+ (1,0) [0|255] \"\" T\n SG_ Rolling_Counter_x : 11|4@0+ (1,0) [0|15] \"\" T\n SG_ V : 23|16@0+ (0.1,0) [0|1000] \"V\" T\n");
    var m1g = new SafetyGuard(new MockEstop(true)); m1g.Arm();
    var m1sim = new BmsSim(m1dbc, new CanetPump(new MockCanPort(), m1g)) { Rolling = 0 };
    var m1a = m1sim.Encode(m1dbc.ById(0x176)!); var m1b = m1sim.Encode(m1dbc.ById(0x176)!); var m1c = m1sim.Encode(m1dbc.ById(0x176)!);
    CHK((m1a[1] & 0x0F) == 0 && (m1b[1] & 0x0F) == 1 && (m1c[1] & 0x0F) == 2, "M1: Rolling Counter tăng 0→1→2 giữa các khung");

    // === M1b (đo trên log CAN thật 03/12/2026): RC RIÊNG từng ID, đếm 0..15; khung không khai checksum/counter thì KHÔNG bị ghi đè; rest-bus không gồm ID của BMS ===
    var rbDbc = Dbc.Parse("BO_ 133 A: 8 XGW\n SG_ Checksum_x : 7|8@0+ (1,0) [0|255] \"\" T\n SG_ Rolling_Counter_x : 11|4@0+ (1,0) [0|15] \"\" T\n SG_ S : 18|2@0+ (1,0) [0|3] \"\" T\n"
        + "BO_ 409 B: 8 VCU\n SG_ Checksum_x : 7|8@0+ (1,0) [0|255] \"\" T\n SG_ Rolling_Counter_x : 11|4@0+ (1,0) [0|15] \"\" T\n SG_ Hv : 19|2@0+ (1,0) [0|3] \"\" T\n"
        + "BO_ 425 C: 8 VCU\n SG_ X : 15|8@0+ (1,0) [0|255] \"\" T\n"
        + "BO_ 533 D: 8 BMS\n SG_ Checksum_x : 7|8@0+ (1,0) [0|255] \"\" T\n SG_ Rolling_Counter_x : 11|4@0+ (1,0) [0|15] \"\" T\n"
        + "BA_ \"GenMsgCycleTime\" BO_ 133 20;\nBA_ \"GenMsgCycleTime\" BO_ 409 50;\nBA_ \"GenMsgCycleTime\" BO_ 425 20;\nBA_ \"GenMsgCycleTime\" BO_ 533 50;\n");
    var rbCan = new MockCanPort(); var rbSim = new BmsSim(rbDbc, new CanetPump(rbCan, m1g));
    var rA0 = rbSim.Encode(rbDbc.ById(133)!); var rB0 = rbSim.Encode(rbDbc.ById(409)!); var rA1 = rbSim.Encode(rbDbc.ById(133)!); var rB1 = rbSim.Encode(rbDbc.ById(409)!);
    CHK((rA0[1] & 15) == 0 && (rB0[1] & 15) == 0 && (rA1[1] & 15) == 1 && (rB1[1] & 15) == 1, "M1b: RC riêng từng ID (hai ID cùng đếm 0,1 — không dùng chung)");
    CHK(BitConverter.ToString(rA0) == "0A-00-00-00-00-00-00-00" && BitConverter.ToString(rA1) == "57-01-00-00-00-00-00-00", "M1b: khung 0x085 RC 0,1 khớp log thật (0A 00… / 57 01…)");
    for (int k = 2; k < 16; k++) rbSim.Encode(rbDbc.ById(133)!);
    CHK((rbSim.Encode(rbDbc.ById(133)!)[1] & 15) == 0, "M1b: RC đếm đủ 0..15 rồi quay về 0");
    { var pk = new BmsSim(rbDbc, new CanetPump(new MockCanPort(), new SafetyGuard(new MockEstop(true)))) { RcModulo = 15 }; byte lastRc = 0; for (int k = 0; k < 16; k++) lastRc = (byte)(pk.Encode(rbDbc.ById(133)!)[1] & 15); CHK(lastRc == 0, "M1b: giả pack RcModulo=15 -> RC đếm 0..14 rồi quay về 0 (như BMS thật)"); }
    rbSim.SetTemplate(425, new byte[] { 0xF8, 0x01, 0xFF, 0x0C, 0x1E, 0xFC, 0x58, 0x31 });
    CHK(BitConverter.ToString(rbSim.Encode(rbDbc.ById(425)!)) == "F8-01-FF-0C-1E-FC-58-31" && !BmsSim.HasGuard(rbDbc.ById(425)!), "M1b: khung không khai checksum/counter giữ nguyên khuôn (không CRC/RC)");
    rbSim.SetTemplate(409, new byte[8]); rbSim.Set("B", "Hv", 1);
    CHK(rbSim.Encode(rbDbc.ById(409)!)[2] == 0x04, "M1b: tín hiệu đã Set ghi đè lên khuôn (HvReq -> Byte2 = 0x04)");
    CHK(rbDbc.ById(133)!.Transmitter == "XGW" && rbSim.RegisterRestBus() == 3, "M1b: rest-bus = 3 khung, KHÔNG phát ID do BMS phát");
    var mg2 = Dbc.Parse("BO_ 535 E: 8 VCU_BA\n SG_ Q : 14|1@0+ (1,0) [0|1] \"\" T\nBO_ 133 Dup: 8 X\n");
    CHK(rbDbc.Merge(mg2) == 1 && rbDbc.ById(535) != null && rbDbc.ById(133)!.Name == "A", "M1b: gộp DBC chỉ thêm ID chưa có");

    // === Khung TCP CANET 13 byte: vector vàng lấy từ CANET_TCP.dll của hãng phát vào máy chủ giả trên localhost (03/12/2026) ===
    var zc = new ZlgCanet13();
    string Hx(byte[] b) => BitConverter.ToString(b).Replace("-", " ");
    {   // crash-PWM: chuỗi SCPI đúng như scheme VF3 của trạm (MongoDB TestDB.Scheme, bước 3)
        using var vs = new VictorScpi("127.0.0.1", 1); var cs2 = new VictorCrashSignal(vs, 2);
        CHK(string.Join("|", cs2.SetupCommands()) == "SOURce2:FUNCtion:SQUare:DCYCle 83|SOURce2:VOLTage 9.99|SOURce2:VOLTage:OFFSet 2.5|SOURce2:FREQuency 4.17|SOURce2:FUNCtion:ARBitrary CMOS", "crash-PWM: SCPI khớp scheme VF3 (83%/9,99V/2,5V/4,17Hz/CMOS, theo ngõ ra)");
        CHK(VictorCrashSignal.ForChannel(1) == ("10.227.234.3", 1) && VictorCrashSignal.ForChannel(2) == ("10.227.234.3", 2) && VictorCrashSignal.ForChannel(3) == ("10.227.234.4", 1) && VictorCrashSignal.ForChannel(4) == ("10.227.234.4", 2), "crash-PWM: kênh -> Victor A/B + SOURce1/2");
    }
    {   // 09/12/2026: HAI luồng kênh dùng chung MỘT kết nối Victor -> hỏi/đáp phải nguyên khối, không lẫn sang nhau; trả lời muộn không bị câu hỏi sau nhận nhầm
        var vl = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0); vl.Start(); int vport = ((System.Net.IPEndPoint)vl.LocalEndpoint).Port;
        var vsrv = Task.Run(() =>
        {
            try
            {
                using var c = vl.AcceptTcpClient(); using var ns = c.GetStream(); var sb = new System.Text.StringBuilder(); var b1 = new byte[1];
                while (ns.Read(b1, 0, 1) == 1)
                {
                    if (b1[0] != '\n') { sb.Append((char)b1[0]); continue; }
                    string q = sb.ToString(); sb.Clear();
                    if (q == "SLOW?") { Thread.Sleep(350); var late = System.Text.Encoding.ASCII.GetBytes("LATE\n"); ns.Write(late, 0, late.Length); continue; }
                    var r = System.Text.Encoding.ASCII.GetBytes(q == "OUTPut1?" ? "ON\n" : "OFF\n"); ns.Write(r, 0, 1); ns.Flush(); Thread.Sleep(1); ns.Write(r, 1, r.Length - 1);
                }
            }
            catch { }
        });
        using var v2 = new VictorScpi("127.0.0.1", vport); bool vcon = v2.Connect(); int vbad = 0;
        var vt1 = new Thread(() => { for (int k = 0; k < 120; k++) if (v2.Query("OUTPut1?") != "ON") Interlocked.Increment(ref vbad); });
        var vt2 = new Thread(() => { for (int k = 0; k < 120; k++) if (v2.Query("OUTPut2?") != "OFF") Interlocked.Increment(ref vbad); });
        vt1.Start(); vt2.Start(); vt1.Join(); vt2.Join();
        CHK(vcon && vbad == 0, $"Victor dùng chung 2 luồng: 240 câu hỏi xen kẽ, không trả lời nào lẫn/sai ({vbad} sai)");
        string vslow = "?", vnext = "?";
        try { vslow = v2.Query("SLOW?", 100); Thread.Sleep(500); vnext = v2.Query("OUTPut1?"); } catch (Exception ex) { vnext = "LỖI " + ex.GetType().Name; }
        CHK(vslow == "" && vnext == "ON", $"Victor: trả lời muộn của câu hỏi hết giờ bị bỏ, câu hỏi sau vẫn nhận đúng (sau hết giờ: '{vnext}')");
        vl.Stop();
    }
    {   // 09/12/2026: bộ đệm realtime của giao diện phải LẤY RỒI XOÁ — tủ ngừng gửi thì không còn "số đo mới" giả
        var capT = new List<byte> { 1, 2, 3 }; var c1 = Dashboard.TakeCap(capT); var c2 = Dashboard.TakeCap(capT);
        CHK(c1.Length == 3 && c2.Length == 0 && capT.Count == 0, "Dashboard.TakeCap: lấy dữ liệu mới một lần rồi xoá; không có gì mới -> rỗng");
        var simDo = new SimChannelDo(); simDo.SetBit(2, true); simDo.SetBit(10, true); simDo.ZeroChannel(1);
        CHK(!simDo.GetBit(2) && simDo.GetBit(10) && simDo.Log.Count == 3, "SimChannelDo: dọn theo kênh không đụng kênh khác, có ghi nhật ký đổi bit");
    }
    CHK(Hx(zc.Encode(0x085, new byte[] { 0x0A, 0, 0, 0, 0, 0, 0, 0 }, false, 0)) == "08 00 00 00 85 0A 00 00 00 00 00 00 00", "CANET13: 0x085 khớp byte DLL hãng");
    CHK(Hx(zc.Encode(0x217, new byte[] { 0xD4, 0x40, 0, 0, 0, 0, 0, 0 }, false, 0)) == "08 00 00 02 17 D4 40 00 00 00 00 00 00", "CANET13: 0x217 khớp byte DLL hãng");
    CHK(Hx(zc.Encode(0x123, new byte[] { 0x11, 0x22, 0x33 }, false, 0)) == "03 00 00 01 23 11 22 33 00 00 00 00 00", "CANET13: DLC 3 khớp byte DLL hãng");
    CHK(Hx(zc.Encode(0x18FF50E5, new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 }, true, 0)) == "88 18 FF 50 E5 01 02 03 04 05 06 07 08", "CANET13: ID 29 bit khớp byte DLL hãng");

    // 20. PackProfile parse + limits -> StartConfig + Apply(dbc,sim)
    var pj = "{\"model\":\"Example\",\"frameGuard\":\"none\",\"limits\":{\"ocvBefore\":{\"min\":356,\"max\":380},\"chargeCurrentA\":52,\"status\":\"pending\"},"
           + "\"signals\":[{\"msg\":\"TestMsg\",\"sig\":\"Current\",\"value\":0}],\"pump\":[{\"msg\":\"TestMsg\",\"cycleMs\":50}]}";
    var prof = PackProfile.Parse(pj);
    CHK(prof.Model == "Example" && prof.Limits?.OcvBefore?.Min == 356 && prof.Limits?.ChargeCurrentA == 52, "PackProfile.Parse model+limits");
    var psc = new StartConfig();
    CHK(prof.ApplyLimits(psc) && psc.OcvLow == 356 && psc.OcvHigh == 380, "ApplyLimits OCV -> StartConfig");
    var pdbc = Dbc.Parse("BO_ 533 TestMsg: 8 ECU\n SG_ Current : 0|16@1- (0.1,-400) [-400|400] \"A\" T\n");
    var pg = new SafetyGuard(new MockEstop(true)); pg.Arm();
    var psim = new BmsSim(pdbc, new CanetPump(new MockCanPort(), pg));
    var pres = prof.Apply(pdbc, psim);
    CHK(pres.PumpOk == 1 && pres.SignalOk == 1 && !psim.Vf3FrameGuard, "PackProfile.Apply pump+signal+frameGuard=none");

    // 21. FlowRunner: CC→Rest→CC + LOOP ×1 (2 chu kỳ), cutoff SOC/Time, chạy tới Complete
    var flowJson = "{\"name\":\"t\",\"steps\":["
        + "{\"name\":\"Charge\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":40,\"action\":\"Next\"}]},"
        + "{\"name\":\"Rest\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":5,\"action\":\"Next\"}]},"
        + "{\"name\":\"Discharge\",\"mode\":\"CC\",\"current\":-52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Le\",\"value\":38,\"action\":\"Next\"}]},"
        + "{\"name\":\"Loop\",\"mode\":\"Loop\",\"loopStart\":1,\"loopCount\":1}]}";
    var flow = TestFlow.Parse(flowJson);
    CHK(flow.Steps.Count == 4 && flow.Steps[0].Mode == StepMode.CC && flow.Steps[0].Cutoffs[0].Type == CutoffType.Soc, "TestFlow.Parse bước+cutoff");
    var fr = new FlowRunner(flow); long ft = 0; fr.Start(ft);
    double soc = 35; int charges = 0, prev = -1;
    for (int k = 0; k < 3000 && fr.State == FlowState.Running; k++)
    {
        if (fr.StepIndex != prev) { if (fr.StepIndex == 0) charges++; prev = fr.StepIndex; }
        var sp = fr.Setpoint();
        if (sp.mode is StepMode.CC or StepMode.CCCV) soc += sp.value > 0 ? 1.0 : -1.0;
        ft += 1000; fr.Tick(new StepMeas { Soc = soc, V = 350, I = sp.value, T = 25 }, ft);
    }
    CHK(fr.State == FlowState.Complete, "FlowRunner chạy tới Complete");
    CHK(charges == 2, $"FlowRunner LOOP = 2 chu kỳ (đếm {charges})");
    // cutoff Stop + JumpTo
    var f2 = TestFlow.Parse("{\"steps\":[{\"name\":\"a\",\"mode\":\"CC\",\"current\":1,\"cutoffs\":[{\"type\":\"Time\",\"value\":1,\"action\":\"Stop\"}]}]}");
    var r2 = new FlowRunner(f2); r2.Start(0); r2.Tick(new StepMeas(), 2000);
    CHK(r2.State == FlowState.Complete, "cutoff Action=Stop -> Complete");

    // 23. FileHisStore: ghi run/sample/alarm + đọc lại + export CSV
    var htmp = Path.Combine(Path.GetTempPath(), "rbhis-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var hs = new FileHisStore(htmp);
        var hid = hs.StartRun(new RunRecord { Model = "VF3 CKD", Flow = "t", Channel = 1 });
        hs.AddSample(hid, new SampleRecord { TimeIso = "t0", StepIndex = 0, StepName = "Charge", V = 350, I = 52, Soc = 20 });
        hs.AddSample(hid, new SampleRecord { TimeIso = "t1", StepIndex = 0, StepName = "Charge", V = 351, I = 52, Soc = 21 });
        hs.AddAlarm(hid, new AlarmRecord { TimeIso = "t1", Code = "E52", Name = "step overtime", Channel = 1 });
        hs.EndRun(hid, "Pass", "t2");
        var runs = hs.ListRuns();
        CHK(runs.Count == 1 && runs[0].Result == "Pass" && runs[0].Model == "VF3 CKD" && hs.SampleCount(hid) == 2, "FileHisStore ghi+đọc run");
        var csv = File.ReadAllText(hs.SamplesCsvPath(hid));
        CHK(csv.StartsWith("time,stepIndex") && csv.Contains("Charge") && csv.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length == 3, "samples.csv export (header+2 dòng)");
    }
    finally { try { Directory.Delete(htmp, true); } catch { } }

    // 22. SxWrite.SetStepInfo (0x0201, 384B POD) byte layout + FromStep
    var si = new StepInfo { Guid = "S", VoltageLower = 187, VoltageUpper = 473, CurrentLower = -52, CurrentUpper = 52, BatTempLower = 16, BatTempUpper = 36 };
    var sip = SxWrite.SetStepInfo(si);
    double RD(byte[] b, int o) => BitConverter.ToDouble(b, o);
    CHK(sip.Length == 384 && sip[0] == (byte)'S' && RD(sip, 112) == 187 && RD(sip, 120) == 473
        && RD(sip, 128) == -52 && RD(sip, 136) == 52 && RD(sip, 216) == 16 && RD(sip, 224) == 36, "0x0201 SetStepInfo layout @112/120/128/136/216/224");
    var fstep = new TestStep { Name = "Charge", Mode = StepMode.CC, Current = 52 };
    var flim = new PackLimits { PackV = new NumRange { Min = 187, Max = 473 }, ChargeCurrentA = 52, TempC = new NumRange { Min = 16, Max = 36 } };
    var fsi = StepInfo.FromStep(fstep, flim);
    CHK(fsi.VoltageUpper == 473 && fsi.CurrentUpper == 52 && fsi.CurrentLower == -52 && fsi.BatTempUpper == 36, "StepInfo.FromStep map giới hạn");

    // 28. License ký số RSA: genkey -> sign -> verify; tamper/expired/wrong-machine -> fail
    var (lpriv, lpub) = License.GenKey();
    var li = new LicenseInfo { Licensee = "Red-Blue", MachineId = "*", Features = { "wms", "multipack" } };
    var ljson = License.Sign(li, lpriv);
    CHK(License.Verify(ljson, lpub).ok, "License ký+kiểm hợp lệ");
    CHK(License.HasFeature(License.Verify(ljson, lpub).info, "wms") && !License.HasFeature(License.Verify(ljson, lpub).info, "x"), "License feature gating");
    CHK(!License.Verify(ljson.Replace("Red-Blue", "Hacker"), lpub).ok, "License sửa nội dung -> chữ ký sai");
    var (lpriv2, _) = License.GenKey();
    CHK(!License.Verify(License.Sign(li, lpriv2), lpub).ok, "License ký bằng khoá khác -> từ chối");
    var exp = License.Sign(new LicenseInfo { Licensee = "X", ExpiryIso = DateTime.Now.AddDays(-1).ToString("o") }, lpriv);
    CHK(!License.Verify(exp, lpub).ok, "License hết hạn -> từ chối");
    CHK(!License.Verify(License.Sign(new LicenseInfo { MachineId = "OTHER-MACHINE" }, lpriv), lpub).ok, "License sai máy -> từ chối");

    // 29. AuditLog ghi + đếm
    var autmp = Path.Combine(Path.GetTempPath(), "rbaud-" + Guid.NewGuid().ToString("N")[..8] + ".csv");
    try
    {
        var al = new AuditLog(autmp);
        al.Record("op", "start", "VF3 CKD ch1"); al.Record("admin", "login");
        CHK(al.Count() == 2 && al.Tail(1).First().Contains("login"), "AuditLog ghi+tail");
    }
    finally { try { File.Delete(autmp); } catch { } }

    // 27. Auth: PBKDF2 hash + AuthService login/role/token (mật khẩu test = giá trị test)
    var (asalt, ahash) = PassHash.Create("p@ss1");
    CHK(PassHash.Verify("p@ss1", asalt, ahash) && !PassHash.Verify("wrong", asalt, ahash), "PassHash verify đúng + từ chối sai");
    var (osalt, ohash) = PassHash.Create("op1");
    var auth = new AuthService(new[] {
        new AuthUser { Name = "admin", Role = Role.Admin, Salt = asalt, Hash = ahash },
        new AuthUser { Name = "op", Role = Role.Operator, Salt = osalt, Hash = ohash } });
    CHK(auth.Login("admin", "wrong") == null, "Login sai mật khẩu -> null");
    var tok = auth.Login("op", "op1");
    CHK(tok != null && auth.Validate(tok)?.Name == "op", "Login đúng -> token hợp lệ");
    CHK(auth.Require(tok, Role.Operator) && !auth.Require(tok, Role.Admin), "Require vai trò (Operator ok, Admin chặn)");
    CHK(!auth.Require("badtoken", Role.Viewer) && !auth.Require(null, Role.Viewer), "token sai/null -> chặn");
    // WmsApi gate quyền
    var gtmp = Path.Combine(Path.GetTempPath(), "rbauth-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var ghs = new FileHisStore(gtmp);
        var gapi = new WmsApi(ghs, req => (true, ghs.StartRun(new RunRecord { Model = req.Model })), ch => true, null, auth);
        CHK(gapi.Handle("POST", "/api/run/start", "{\"model\":\"X\"}", null, null).status == 403, "WMS start KHÔNG token -> 403");
        CHK(gapi.Handle("POST", "/api/run/start", "{\"model\":\"X\"}", null, tok).status == 200, "WMS start có token Operator -> 200");
        CHK(gapi.Handle("POST", "/api/login", "{\"user\":\"op\",\"pass\":\"op1\"}", null, null).json.Contains("token"), "WMS /api/login trả token");
    }
    finally { try { Directory.Delete(gtmp, true); } catch { } }

    // 26. FlowEditor backend: validate(dry-run) + save + load + serve HTML
    var etmp = Path.Combine(Path.GetTempPath(), "rbed-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var ed = new FlowEditor(etmp);
        string ef = "{\"name\":\"t\",\"steps\":[{\"name\":\"C\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Stop\"}]}]}";
        CHK(ed.Handle("POST", "/api/validate", null, ef).body.Contains("Complete"), "FlowEditor validate dry-run Complete");
        CHK(ed.Handle("POST", "/api/flow", "?name=t", ef).body.Contains("\"ok\":true"), "FlowEditor save");
        CHK(ed.Handle("GET", "/api/flows", null, "").body.Contains("t"), "FlowEditor list");
        CHK(ed.Handle("GET", "/api/flow", "?name=t", "").status == 200, "FlowEditor load");
        CHK(ed.Handle("GET", "/editor", null, "").status == 200, "FlowEditor serve HTML");
    }
    finally { try { Directory.Delete(etmp, true); } catch { } }

    // 25. WmsApi routing + API-key (Handle thuần)
    var wtmp = Path.Combine(Path.GetTempPath(), "rbwms-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var whs = new FileHisStore(wtmp);
        var wapi = new WmsApi(whs, req => { var id = whs.StartRun(new RunRecord { Model = req.Model, Channel = req.Channel }); return (true, id); }, ch => true, "secret");
        CHK(wapi.Handle("GET", "/api/status", "", null).status == 401, "WMS 401 khi thiếu key");
        var (ws, wj) = wapi.Handle("GET", "/api/status", "", "secret");
        CHK(ws == 200 && wj.Contains("rb-cabinet-host"), "WMS status 200");
        CHK(wapi.Handle("POST", "/api/run/start", "{}", "secret").status == 400, "WMS start 400 thiếu model");
        var (ss, sj) = wapi.Handle("POST", "/api/run/start", "{\"model\":\"VF3 CKD\",\"channel\":1}", "secret");
        CHK(ss == 200 && sj.Contains("started"), "WMS start 200");
        CHK(wapi.Handle("GET", "/api/runs", "", "secret").json.Contains("VF3 CKD"), "WMS runs list");
        CHK(wapi.Handle("GET", "/api/run/nope", "", "secret").status == 404, "WMS run 404");
        CHK(wapi.Handle("POST", "/api/run/stop", "{\"channel\":1}", "secret").status == 200, "WMS stop 200");
        // Hợp đồng e09 của RB-WMS: /jobs (số liệu GIẢ)
        wapi.BinMap["bin-9"] = 2;
        string jb = "{\"schema_version\":\"R01\",\"job_id\":\"J-1\",\"correlation_id\":\"J-1\",\"pack\":{\"sn\":\"SN0001\",\"pn\":\"PN00000000001\",\"model\":\"Example\",\"source\":\"WMS\"},\"tray_code\":\"T1\",\"bin\":\"bin-9\"}";
        CHK(wapi.Handle("GET", "/jobs/J-1", "", "secret").status == 404, "e09: job chưa tạo -> 404");
        var (j1s, j1j) = wapi.Handle("POST", "/jobs", jb, "secret");
        CHK(j1s == 200 && j1j.Contains("\"job_id\":\"J-1\"") && j1j.Contains("\"status\":\"STARTED\"") && j1j.Contains("\"channel\":2"), "e09: POST /jobs -> STARTED, bin tra ra kênh 2");
        int runsBefore = whs.ListRuns().Count;
        CHK(wapi.Handle("POST", "/jobs", jb, "secret").json == j1j && whs.ListRuns().Count == runsBefore, "e09: trùng job_id -> trả job cũ, KHÔNG start lần hai");
        CHK(wapi.Handle("GET", "/jobs/J-1/result", "", "secret").json == "{\"result\":null}", "e09: chưa xong -> result null");
        var j1run = whs.ListRuns().First(r => r.BarCode == "SN0001" || r.Channel == 2);
        whs.EndRun(j1run.Id, "Pass", DateTime.Now.ToString("o"));
        CHK(wapi.Handle("GET", "/jobs/J-1/result", "", "secret").json.Contains("\"process_result\":\"PASS\"") && wapi.Handle("GET", "/jobs/J-1", "", "secret").json.Contains("COMPLETED"), "e09: xong -> process_result PASS, status COMPLETED");
        CHK(wapi.Handle("POST", "/jobs", jb.Replace("J-1", "J-2").Replace("bin-9", "bin-x"), "secret").json.Contains("REJECTED_BIN_UNKNOWN"), "e09: bin lạ -> REJECTED_BIN_UNKNOWN");
        CHK(wapi.Handle("POST", "/jobs", "{\"job_id\":\"J-3\",\"bin\":\"bin-9\"}", "secret").json.Contains("REJECTED_IDENTITY"), "e09: thiếu pack.pn/sn -> REJECTED_IDENTITY");
        CHK(wapi.Handle("POST", "/jobs", jb, null).status == 401, "e09: sai khoá -> 401");
        // transfer-grant + lưu job xuống đĩa + số đo trong kết quả (số liệu GIẢ)
        string jf = Path.Combine(wtmp, "wms-jobs.json");
        var hs2 = new FileHisStore(Path.Combine(wtmp, "his2"));
        int stop2 = 0;
        var api2 = new WmsApi(hs2, req => (true, hs2.StartRun(new RunRecord { Model = req.Model, Channel = req.Channel, BarCode = req.BarCode })), ch => { stop2++; return true; }, null, jobsFile: jf);
        api2.BinMap["bin-9"] = 2; bool busy2 = false; api2.ChannelBusy = ch => busy2;
        CHK(api2.Handle("POST", "/jobs/K-1/transfer-grant", "{}", null).status == 404, "e09: transfer-grant job lạ -> 404");
        CHK(api2.Handle("POST", "/jobs", jb.Replace("J-1", "K-1"), null).json.Contains("STARTED") && File.Exists(jf), "e09: job mới được ghi xuống đĩa");
        CHK(api2.Handle("POST", "/jobs/K-1/transfer-grant", "{\"job_id\":\"K-1\",\"route\":\"out\",\"reservation_version\":3}", null).status == 423, "e09: transfer-grant khi đang chạy -> 423 (không cho lấy pack)");
        CHK(api2.Handle("POST", "/jobs/K-1/transfer-grant", "{\"job_id\":\"K-1\",\"route\":\"out\",\"reason\":\"RETURN_UNCHARGED\"}", null).status == 423 && stop2 == 0 && hs2.ListRuns().First().Result == "running", "e09: RETURN_UNCHARGED khi đang chạy -> 423, A9 KHÔNG tự dừng tủ");
        var k1 = hs2.ListRuns().First();
        var ts0 = DateTimeOffset.Now.AddMinutes(-10);
        for (int wsi = 0; wsi <= 360; wsi++)   // 360 s xả 10 A rồi 360 s sạc 10 A ở 100 V -> 1 Ah / 100 Wh mỗi chiều
            hs2.AddSample(k1.Id, new SampleRecord { TimeIso = ts0.AddSeconds(wsi).ToString("o"), StepName = "x", V = 100, I = -10, T = 25 + wsi / 100.0, Soc = 50 - wsi / 360.0 });
        for (int wsi = 361; wsi <= 720; wsi++)
            hs2.AddSample(k1.Id, new SampleRecord { TimeIso = ts0.AddSeconds(wsi).ToString("o"), StepName = "x", V = 100, I = 10, T = 28, Soc = 49 + (wsi - 360) / 360.0 });
        hs2.EndRun(k1.Id, "Pass", DateTime.Now.ToString("o"));
        // khởi động lại: đối tượng mới đọc lại file
        var api3 = new WmsApi(hs2, req => (true, hs2.StartRun(new RunRecord { Model = req.Model })), ch => true, null, jobsFile: jf);
        api3.BinMap["bin-9"] = 2; api3.ChannelBusy = ch => busy2; int runs3 = hs2.ListRuns().Count;
        CHK(api3.Handle("GET", "/jobs/K-1", "", null).json.Contains("COMPLETED"), "e09: khởi động lại vẫn còn job (không 404)");
        CHK(api3.Handle("POST", "/jobs", jb.Replace("J-1", "K-1"), null).status == 200 && hs2.ListRuns().Count == runs3, "e09: khởi động lại, WMS gửi lại cùng job_id -> KHÔNG start lần hai");
        var k1res = api3.Handle("GET", "/jobs/K-1/result", "", null).json;
        using (var kd = System.Text.Json.JsonDocument.Parse(k1res))
        {
            var me = kd.RootElement.GetProperty("result").GetProperty("measured");
            double D(string k) => me.GetProperty(k).GetDouble();
            // 360 s xả 10 A + ~1 s chuyển chiều (trung bình 0 A) + 359 s sạc 10 A
            CHK(Math.Abs(D("ah_discharge") - 1.0) < 0.01 && Math.Abs(D("ah_charge") - 0.997) < 0.01 && Math.Abs(D("wh_discharge") - 100) < 1 && Math.Abs(D("wh_charge") - 99.7) < 1,
                $"e09: measured Ah/Wh đúng theo mẫu (xả {D("ah_discharge")} Ah, sạc {D("ah_charge")} Ah)");
            CHK(D("soc_start") == 50 && D("soc_end") == 50 && D("temp_max") == 28.6 && me.GetProperty("started_at").GetString() != "" && me.GetProperty("ended_at").GetString() != "", "e09: measured SOC đầu/cuối, nhiệt lớn nhất, thời điểm");
        }
        File.WriteAllText(Path.Combine(Path.GetDirectoryName(hs2.SamplesCsvPath(k1.Id))!, "tele.csv"), string.Join('\n', "t,phase,AhChg,AhDis", "1,x,0.1,0.2", "9,x,1.234,2.345", ""));
        var mt = WmsApi.Measure(hs2.GetRun(k1.Id)!, hs2.SamplesCsvPath(k1.Id));
        CHK((double)mt["ah_charge"]! == 1.234 && (double)mt["ah_discharge"]! == 2.345 && (string)mt["ah_source"]! == "tele", "e09: có tele.csv -> Ah lấy theo số cộng dồn của lần chạy");
        busy2 = true;
        CHK(api3.Handle("POST", "/jobs/K-1/transfer-grant", "{\"route\":\"out\"}", null).status == 423, "e09: lần chạy xong nhưng kênh còn dừng dở -> 423 (WMS treo job, không hạ kệ)");
        CHK(api3.Handle("GET", "/jobs/K-1", "", null).json.Contains("\"status\":\"COMPLETED\"") && !File.ReadAllText(jf).Contains("GrantedAt\": \"2"), "e09: bị từ chối thì chưa ghi nhận cho lấy pack");
        busy2 = false;
        var (gs, gj) = api3.Handle("POST", "/jobs/K-1/transfer-grant", "{\"job_id\":\"K-1\",\"route\":\"out\",\"reservation_version\":3}", null);
        CHK(gs == 200 && gj.Contains("\"granted\":true") && gj.Contains("\"route\":\"out\"") && gj.Contains("\"reservation_version\":3"), "e09: kênh rảnh -> transfer-grant 200");
        string GAt(string js) { using var gd = System.Text.Json.JsonDocument.Parse(js); return gd.RootElement.GetProperty("granted_at").GetString() ?? ""; }
        var (gs2, gj2) = api3.Handle("POST", "/jobs/K-1/transfer-grant", "{}", null);
        CHK(gs2 == 200 && GAt(gj) != "" && GAt(gj2) == GAt(gj), "e09: transfer-grant gọi lại -> vẫn 200, giữ thời điểm cũ");
        CHK(api3.Handle("GET", "/api/status", "", null).json.Contains("\"channels\":[{\"channel\":2,\"bin\":\"bin-9\",\"busy\":false}]"), "e09: /api/status có danh sách kênh");
        CHK(api3.Handle("POST", "/jobs/K-1/transfer-grant", "khong phai json", null).status == 400, "e09: transfer-grant body hỏng -> 400");
    }
    finally { try { Directory.Delete(wtmp, true); } catch { } }

    // 24. Ghép mảnh gdb LỚN (0x3101) qua SxRealtime.Scan — đường ReadLargeGdb dựa vào
    var bigPl = LogPayload(0x3101, "[NEXT]\n0003\n\n\n[SIZE]\n0002\n\n\n[RECORD]\n0000/A/B/0/t0/-------------------/0\n0001/C/D/0/t1/t2/1\n");
    int half = bigPl.Length / 2;
    var buf24 = Frame(8, 0x40, 2, 1, bigPl[..half]).Concat(Frame(8, 0x40, 2, 2, bigPl[half..])).ToArray();
    var msg24 = SxRealtime.Scan(buf24).FirstOrDefault(m => m.Cmd == 0x3101);
    CHK(msg24 != null && msg24.Data.Length == bigPl.Length, "ghép 2 mảnh TCP -> payload 0x3101 đầy đủ");
    var hg24 = msg24 != null ? SxGdb.DecodeHistory(msg24.Data) : null;
    CHK(hg24 != null && hg24.Next == 3 && hg24.Records.Count == 2, "DecodeHistory sau ghép mảnh");

    // 30. PackRouter (B1) PN -> model / từ chối
    var router = new PackRouter(new[] {
        new PnRule { Pattern = "BAT69011000AA", Model = "VF3 CKD (cũ)", Reject = true },
        new PnRule { Pattern = "BAT7000*", Model = "VF6", Profile = "vf6.json" },
        new PnRule { Pattern = "BAT6901*", Model = "VF3 CKD", Profile = "vf3-ckd.json" } });
    CHK(!router.Resolve("BAT69011000AA").ok, "router từ chối PN cũ (exact trước prefix)");
    CHK(router.Resolve("BAT70004000TB") is { ok: true, model: "VF6" }, "router VF6 theo prefix");
    CHK(router.Resolve("BAT69011111XX") is { ok: true, model: "VF3 CKD" }, "router VF3 CKD prefix");
    CHK(!router.Resolve("UNKNOWN").ok, "router từ chối PN lạ");

    // 31. PassFail (B4) theo giới hạn model
    var pflim = new PackLimits { SocAfter = new NumRange { Min = 30, Max = 32 }, CellV = new NumRange { Min = 3.0, Max = 3.6 }, TempC = new NumRange { Min = 16, Max = 36 }, InsulationMinKohm = 50 };
    CHK(PassFail.Evaluate("Complete", 31, 3.4, 3.2, 30, 100, false, pflim).Pass, "PassFail đạt");
    CHK(!PassFail.Evaluate("Complete", 25, 3.4, 3.2, 30, 100, false, pflim).Pass, "PassFail SOC ngoài -> FAIL");
    CHK(!PassFail.Evaluate("Aborted", 31, 3.4, 3.2, 30, 100, false, pflim).Pass, "PassFail aborted -> FAIL");
    CHK(!PassFail.Evaluate("Complete", 31, 3.4, 3.2, 30, 40, false, pflim).Pass, "PassFail cách điện thấp -> FAIL");
    CHK(!PassFail.Evaluate("Complete", 31, 3.4, 3.2, 30, 100, true, pflim).Pass, "PassFail có alarm -> FAIL");

    // 32. DynamicPack (B5) coulomb
    var dp = new DynamicPack(20, 52, 112, 300, 400); double dpv0 = dp.PackV;
    dp.Tick(52, 3_600_000);
    CHK(dp.Soc == 100 && dp.PackV > dpv0, "DynamicPack sạc -> SOC+áp tăng");
    var dp2 = new DynamicPack(50, 52, 112); dp2.Tick(-52, 1_800_000);
    CHK(Math.Abs(dp2.Soc) < 0.01, "DynamicPack xả -> SOC giảm về 0");
    CHK(Math.Abs(dp.CellV - dp.PackV / 112) < 1e-9, "DynamicPack cellV = packV/cells");

    // 47. Gb2312 (F3) — default identity, flagged decode
    CHK(Gb2312.Decode("ABC") == "ABC", "Gb2312 identity (ASCII, không đổi)");

    // 46. Wizard (A2) backend self-test + save/load
    var wztmp = Path.Combine(Path.GetTempPath(), "rbwz-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var wz = new Wizard(wztmp);
        CHK(wz.Handle("POST", "/api/selftest", null, "").body.Contains("allOk"), "Wizard self-test endpoint");
        CHK(wz.Handle("GET", "/wizard", null, "").status == 200, "Wizard serve HTML");
        wz.Handle("POST", "/api/wizard-save", "?name=rig1", "{\"0\":{\"done\":true}}");
        CHK(wz.Handle("GET", "/api/wizard-load", "?name=rig1", "").body.Contains("done"), "Wizard save+load state");
    }
    finally { try { Directory.Delete(wztmp, true); } catch { } }

    // 45. SxWrite.AddStep (0x0202) encode từ flow — mã R04 (stepname/cutoff/StepParam)
    var astep = SxWrite.AddStep("G", 1, new List<TestStep> {
        new() { Name = "Charge", Mode = StepMode.CC, Current = 52,
                Cutoffs = { new Cutoff { Type = CutoffType.Voltage, Cmp = Cmp.Ge, Value = 390 } } } });
    CHK(astep[0] == (byte)'G' && BitConverter.ToInt32(astep, 40) == 1 && BitConverter.ToInt32(astep, 44) == 1 && BitConverter.ToInt32(astep, 48) == 1,
        "0x0202 header StepCount/startId/StepLen=1");
    CHK(BitConverter.ToInt32(astep, 52) == 1 && BitConverter.ToInt32(astep, 56) == 117,
        "0x0202 step: stepId=1 + bodyLen=117 (4 param)");
    CHK(astep[60] == 1 && BitConverter.ToInt32(astep, 61) == 1 && BitConverter.ToInt32(astep, 65) == 0 && BitConverter.ToDouble(astep, 69) == 1.0 && BitConverter.ToDouble(astep, 77) == 52,
        "0x0202 step: stepname=1(CC) + StepParam len=1 type=0 radio=1.0 value=52 (khớp file quy trình thật)");
    // Khoá tín hiệu DBC tính ĐỘNG từ canaddr/ver/id (không hard-code) — VF3 SocActual_EST = 135173 (0x21005)
    CHK(SxWrite.DbcSignalKey(0x10001, 0, 5) == 135173 && SxWrite.DbcSignalKey(0x10001, 0, 5) == 0x21005, "DbcSignalKey(canaddr,ver,id) -> 135173 (công thức WorkBuildEdit.cs:9646)");
    int vf3SocKey = SxWrite.DbcSignalKey(0x10001, 0, 5);
    // Cắt SOC theo tín hiệu BMS: đúng giá trị của file quy trình thật (khoá tính động, ">= 40", "hoặc", bước kế)
    var socStep = SxWrite.AddStep("G", 1, new List<TestStep> {
        new() { Name = "Charge", Mode = StepMode.CC, Current = 52,
                Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Ge, Value = 40, SignalKey = vf3SocKey } } } });
    CHK(socStep[133] == 1 && BitConverter.ToInt32(socStep, 134) == 0x21005 && socStep[138] == 0x13 && socStep[139] == 0 && BitConverter.ToInt32(socStep, 140) == 0
        && BitConverter.ToInt32(socStep, 144) == 1 && BitConverter.ToInt32(socStep, 148) == 0 && BitConverter.ToDouble(socStep, 152) == 1.0 && BitConverter.ToDouble(socStep, 160) == 40,
        "0x0202 cắt SOC: cutType=khoá tín hiệu 0x21005, optType=0x13, value{1,0,1.0,40}");
    var socLe = SxWrite.AddStep("G", 1, new List<TestStep> { new() { Name = "Dis", Mode = StepMode.CC, Current = -52,
                Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Le, Value = 38, SignalKey = vf3SocKey } } } });
    CHK(socLe[138] == 0x14, "0x0202 cắt SOC '<=' -> optType=0x14");
    var socNoKey = SxWrite.AddStep("G", 1, new List<TestStep> { new() { Name = "C", Mode = StepMode.CC, Current = 52,
                Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Ge, Value = 31 } } } });
    CHK(socNoKey[133] == 0, "0x0202 cắt SOC chưa có khoá tín hiệu -> KHÔNG nạp tủ (RB tự cắt PC-side)");
    CHK(astep[133] == 1 && BitConverter.ToInt32(astep, 134) == 2 && astep[138] == 0 && BitConverter.ToDouble(astep, 160) == 390,
        "0x0202 cutoff: type=2(Voltage) cmp=0(≥) value=390 (sau 4 param)");

    // 46. A1: orchestrator BƠM khung BMS qua pump.Tick (register + guard ARM -> MockCanPort nhận khung thật)
    var a1dbc = Dbc.Parse("BO_ 256 Wake: 8 BMS\n SG_ x : 0|8@1+ (1,0) [0|255] \"\" V\n");
    var a1can = new MockCanPort();
    var a1g = new SafetyGuard(new MockEstop(true)); a1g.Arm();
    var a1pump = new CanetPump(a1can, a1g);
    var a1sim = new BmsSim(a1dbc, a1pump) { Vf3FrameGuard = false };
    int a1n = a1sim.Register(new[] { ("Wake", 10) });              // 1 ID chu kỳ 10ms
    var a1do = new MockDigitalOut(); var a1pci = new Pci1734Do(a1do, a1g);
    var a1orch = new StartOrchestrator(a1g, a1pci, a1do, a1pump, new GuardedWriter(new MockWriter(), a1g),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
    var a1fb = new MockFeedback { BmsOnline = false };            // kẹt ở BmsWaking để bơm nhiều nhịp
    for (int ti = 0; ti < 12; ti++) a1orch.Advance(a1fb, ti * 20);    // Idle..Kl15On rồi BmsWaking -> Tick bơm
    CHK(a1n == 1 && a1can.CountId(256) > 0, "A1: orchestrator pump.Tick phát khung BMS 0x100 qua CANET (trước chỉ Reset, 0 khung)");

    // 47. A2: SxTcpWriter là ISxWriter THẬT (TCP 10001) — frame đã test qua BuildWrite; kiểm kiểu+cổng
    ISxWriter a2w = new SxTcpWriter("10.227.234.1", 10001);
    CHK(a2w is SxTcpWriter && a2w.Name.Contains("10001"), "A2: SxTcpWriter hiện thực ISxWriter (cổng 10001)");

    // 48. Victor crash-PWM (H19): CHẶN HV nếu crash-PWM không xác nhận; đọc lại liên tục; mất tín hiệu -> Abort
    var cg = new SafetyGuard(new MockEstop(true)); cg.Arm();
    var cdo = new MockDigitalOut(); var cpci = new Pci1734Do(cdo, cg);
    var cfbReady = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 368 };
    // (a) crash-PWM KHÔNG lên (đọc lại=OFF) -> tới PrechargeC1 thì Error, KHÔNG cấp HV
    var crashBad = new MockCrashSignal(canTurnOn: false);
    var corchA = new StartOrchestrator(cg, cpci, cdo, new CanetPump(new MockCanPort(), cg), new GuardedWriter(new MockWriter(), cg),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 }, crashBad);
    for (int k = 0; k < 20 && corchA.Phase is not (StartPhase.Error or StartPhase.Running); k++) corchA.Advance(cfbReady, 0);
    CHK(corchA.Phase == StartPhase.Error && !crashBad.IsOn, "Victor H19: crash-PWM không xác nhận -> CHẶN HV (Error)");
    // (b) crash-PWM lên -> qua PrechargeC1; mất tín hiệu khi chờ HV -> Abort + tắt
    var crashOk = new MockCrashSignal(canTurnOn: true);
    var corchB = new StartOrchestrator(cg, cpci, cdo, new CanetPump(new MockCanPort(), cg), new GuardedWriter(new MockWriter(), cg),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 }, crashOk);
    for (int k = 0; k < 20 && corchB.Phase is not (StartPhase.HvRequested or StartPhase.Error); k++) corchB.Advance(cfbReady, 0);
    bool reachedHv = corchB.Phase == StartPhase.HvRequested && crashOk.IsOn;
    crashOk.Off();                                   // mô phỏng MẤT tín hiệu crash
    var cfbNoHv = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 0 };
    corchB.Advance(cfbNoHv, 0); corchB.Advance(cfbNoHv, 0);   // HvRequested->HvOn->(mất crash)->Abort
    CHK(reachedHv && corchB.Phase == StartPhase.Aborted, "Victor H19: mất crash-PWM khi chờ HV -> Abort");

    // 48b. Trình tự theo scheme VF3 thật: crash TRƯỚC cấp nguồn · 0x217 On/Off quanh đo cách điện · R1 đóng/mở · C1 mở lại sau HV On
    var s3vdbc = Dbc.Parse("BO_ 535 Insu: 8 VCU\n SG_ InsuReq : 0|8@1+ (1,0) [0|1] \"\" BMS\n");
    var s3vg = new SafetyGuard(new MockEstop(true)); s3vg.Arm();
    var s3vdo = new MockDigitalOut(); var s3vpci = new Pci1734Do(s3vdo, s3vg);
    var s3vcan = new MockCanPort(); var s3vpump = new CanetPump(s3vcan, s3vg);
    var s3vsim = new BmsSim(s3vdbc, s3vpump) { Vf3FrameGuard = false }; s3vsim.Register(new[] { ("Insu", 10) });
    var s3vcrash = new MockCrashSignal(true);
    var s3vorch = new StartOrchestrator(s3vg, s3vpci, s3vdo, s3vpump, new GuardedWriter(new MockWriter(), s3vg),
        new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 1000, InsulationReqSignals = { ("Insu", "InsuReq", 1) } }, s3vcrash, s3vsim);
    var s3vfbWait = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = -1, HvSts = 0, PackVolt = 368 };
    s3vorch.Advance(s3vfbWait, 0);
    CHK(s3vcrash.IsOn && !s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)), "scheme VF3: crash-PWM bật TRƯỚC khi cấp BMS+");
    long s3vt = 0; for (int k = 0; k < 12 && s3vorch.Phase != StartPhase.Insulation; k++) s3vorch.Advance(s3vfbWait, s3vt += 20);
    s3vorch.Advance(s3vfbWait, s3vt += 20); s3vorch.Advance(s3vfbWait, s3vt += 20);          // ở Insulation, chưa có số đo -> 0x217 On đang bơm
    bool insuOn = s3vcan.Sent.Any(f => f.Id == 535 && f.Data[0] == 1);
    var s3vfbOk = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 0, PackVolt = 368 };
    s3vorch.Advance(s3vfbOk, s3vt += 20);                                              // đo đạt -> 0x217 Off -> ResistorDischarge
    s3vorch.Advance(s3vfbOk, s3vt += 20);                                              // R1 đóng
    bool r1Closed = s3vorch.Phase == StartPhase.ResistorDischarge && s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.Relay));
    bool insuOff = s3vcan.Sent.Last(f => f.Id == 535).Data[0] == 0;
    s3vorch.Advance(s3vfbOk, s3vt += 500);                                             // chưa đủ 1000 ms -> R1 vẫn đóng
    bool r1Held = s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.Relay));
    s3vorch.Advance(s3vfbOk, s3vt += 600);                                             // đủ -> R1 mở -> PrechargeC1
    CHK(insuOn && insuOff && r1Closed && r1Held && !s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.Relay)) && s3vorch.Phase == StartPhase.PrechargeC1,
        "scheme VF3: 0x217 On khi đo cách điện, Off khi đạt; R1 đóng 1 s rồi mở");
    s3vorch.Advance(s3vfbOk, s3vt += 20); s3vorch.Advance(s3vfbOk, s3vt += 20);              // C1 đóng -> HvRequested -> HvOn
    bool c1Closed = s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.Contactor));
    var s3vfbHv = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 368 };
    s3vorch.Advance(s3vfbHv, s3vt += 20);
    CHK(c1Closed && !s3vdo.GetBit(Pci1734Do.BitOf(1, ChLine.Contactor)) && s3vorch.Phase == StartPhase.OcvChecked, "scheme VF3: C1 đóng lúc precharge, MỞ LẠI sau HV On");

    // 49. C2: FlowRunner trần an toàn — bước THIẾU cutoff vượt max -> Error (không sạc vô hạn)
    var c2flow = TestFlow.Parse("{\"steps\":[{\"name\":\"CC vô hạn\",\"mode\":\"CC\",\"current\":52}]}");   // KHÔNG cutoff
    var c2r = new FlowRunner(c2flow, maxStepSeconds: 10); c2r.Start(0);
    c2r.Tick(new StepMeas(), 5000); CHK(c2r.State == FlowState.Running, "C2: bước trong hạn -> vẫn chạy");
    c2r.Tick(new StepMeas(), 11000); CHK(c2r.State == FlowState.Error, "C2: bước thiếu cutoff vượt 10s -> Error (DỪNG an toàn)");

    // 49b. Trả lời của tủ cho lệnh ghi: bóc khung, chờ từng lệnh, từ chối / im lặng -> cắt có trình tự rồi Error
    {
        CHK(SxAck.TryParse(SxAck.BuildBody(0x0211, 7, 0), out var kc, out var ks, out var ka) && kc == 0x0211 && ks == 7 && ka.Ok, "ack: bóc cmd/sn/retValue=0");
        CHK(SxAck.TryParse(SxAck.BuildBody(0x0301, 9, 1003, (1, 5)), out _, out _, out var kb) && !kb.Ok && kb.Ret == 1003 && kb.Errors.Count == 1 && kb.Errors[0] == ((short)1, (short)5), "ack: retValue khác 0 kèm danh sách kênh lỗi");
        CHK(!SxAck.TryParse(new byte[9], out _, out _, out _), "ack: thân ngắn hơn 10 byte -> không bóc");
        var tw = new SxTcpWriter("127.0.0.1"); var kfr = SxWrite.BuildWrite(0x0202, SxAck.BuildBody(0x0202, 3, 0).AsSpan(6), 3);
        tw.Feed(kfr.AsSpan(0, 11).ToArray()); tw.Feed(kfr.AsSpan(11).ToArray());   // khung về làm 2 mảnh TCP
        CHK(tw.Poll(0x0202, 3) is { Ok: true } && tw.Poll(0x0202, 3) == null && tw.Poll(0x0202, 4) == null, "SxTcpWriter: ghép khung trả lời theo cmd+sn, lấy 1 lần");
        // Sự cố 08/12 15:04: bảng trả lời đầy (256 trả lời nhịp sống sau ~13 phút rảnh) -> khung đến NGAY SAU trả lời của lệnh ghi xoá cả bảng
        var tw2 = new SxTcpWriter("127.0.0.1");
        byte[] Fr(ushort c, byte n) => SxWrite.BuildWrite(c, SxAck.BuildBody(c, n, 0).AsSpan(6), n);
        for (int n = 0; n < 256; n++) tw2.Feed(Fr(0x0000, (byte)n));
        tw2.Expect(0x0211, 19);
        tw2.Feed(Fr(0x0211, 19).Concat(Fr(0x0000, 20)).ToArray());              // trả lời lệnh ghi + trả lời nhịp sống về cùng một lần đọc
        CHK(tw2.Poll(0x0211, 19) is { Ok: true }, "SxTcpWriter: bảng trả lời đầy không làm mất trả lời của lệnh đang chờ");
        for (int n = 0; n < 600; n++) tw2.Feed(Fr(0x1001, (byte)n));
        CHK(tw2.AckCount <= 257, "SxTcpWriter: bảng trả lời không phình vô hạn");

        (StartOrchestrator o, MockWriter w, MockDigitalOut d, StartConfig c) Mk(Action<MockWriter> setup, Action<StartConfig>? cfg = null)
        {
            var g = new SafetyGuard(new MockEstop(true)); g.Arm(); var d = new MockDigitalOut(); var w = new MockWriter(); setup(w);
            var c = new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, StepGuid = "G", StopStepTimeoutMs = 100,
                Steps = { new TestStep { Name = "CC", Mode = StepMode.CC, Current = 10, Cutoffs = { new Cutoff { Type = CutoffType.Voltage, Value = 390 } } } } };
            cfg?.Invoke(c);
            return (new StartOrchestrator(g, new Pci1734Do(d, g), d, new CanetPump(new MockCanPort(), g), new GuardedWriter(w, g), c), w, d, c);
        }
        var kfb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 368 };
        var kdown = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 6, InsulationKohm = 100, HvSts = 0, PackVolt = 368 };
        void Run(StartOrchestrator o, long from = 0, long step = 0, int n = 30) { long t = from; for (int k = 0; k < n && o.Phase is not (StartPhase.Error or StartPhase.Started or StartPhase.Stopped or StartPhase.StopHvOff); k++) { o.Advance(kfb, t); t += step; } }

        var (o1, w1, d1, c1) = Mk(w => w.AckRet[0x0211] = 1003); Run(o1);
        CHK(o1.Phase == StartPhase.StopHvOff && w1.Count(0x0202) == 0 && w1.Count(0x0301) == 0 && w1.Count(0x0302) == 0, "tủ từ chối 0x0211 -> KHÔNG gửi 0x0202/0x0301, không gửi 0x0302, vào cắt có trình tự");
        for (int k = 0; k < 5; k++) o1.Advance(kdown, 1000 + k);
        CHK(o1.Phase == StartPhase.Error && o1.Note.Contains("0x0211") && !d1.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && !d1.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)), "tủ từ chối 0x0211 -> kết thúc Error, BMS+/KL15 đã cắt");
        CHK(c1.HistoryDb.Length == 36, "0x0301: đường dẫn lịch sử rỗng -> tự sinh GUID mới cho phiên");

        var (o2, w2, _, _) = Mk(w => w.AckRet[0x0301] = 1); Run(o2);
        CHK(o2.Phase == StartPhase.StopHvOff && w2.Count(0x0211) == 1 && w2.Count(0x0202) == 1 && w2.Count(0x0301) == 1 && w2.Count(0x0302) == 1, "tủ từ chối 0x0301 -> gửi 0x0302 rồi cắt có trình tự");

        var (o3, w3, _, _) = Mk(w => w.Silent.Add(0x0202)); Run(o3, 0, 0, 20);
        CHK(o3.Phase == StartPhase.OcvChecked && o3.Note.Contains("0x0202") && w3.Count(0x0202) == 1 && w3.Count(0x0301) == 0, "tủ chưa trả lời 0x0202 -> đứng chờ, không gửi lại, không gửi 0x0301");
        o3.Advance(kfb, 60001);
        CHK(o3.Phase == StartPhase.StopHvOff && o3.Note.Contains("KHÔNG trả lời 0x0202") && w3.Count(0x0301) == 0 && w3.Count(0x0302) == 0, "0x0202 im lặng quá 60 s -> bỏ Start, cắt có trình tự");

        var (o4, w4, _, _) = Mk(w => w.Silent.Add(0x0301)); Run(o4, 0, 0, 20); o4.Advance(kfb, 29000);
        CHK(o4.Phase == StartPhase.OcvChecked, "0x0301 chưa trả lời ở 29 s -> còn chờ (hạn 30 s)");
        o4.Advance(kfb, 30001);
        CHK(o4.Phase == StartPhase.StopHvOff && w4.Count(0x0302) == 1, "0x0301 im lặng quá 30 s -> gửi 0x0302 (tủ có thể đã chạy) rồi cắt");

        var (o5, w5, _, _) = Mk(_ => { }, c => { c.CanMap = new byte[] { 1 }; c.BarCode = "SN1"; }); Run(o5);
        CHK(o5.Phase == StartPhase.Started && w5.Count(0x0106) == 0 && w5.Sent.FindIndex(x => x.Cmd == 0x0401) < w5.Sent.FindIndex(x => x.Cmd == 0x0211)
            && o5.CmdLog.Count(l => l.Contains("<-")) == 4, "có bảng CAN -> vẫn KHÔNG gửi 0x0106 (lệnh cấm); mã vạch 0x0401 trước 0x0211; nhật ký đủ 4 trả lời");
        int n302 = w5.Count(0x0302); o5.Abort("thử E-STOP");
        CHK(o5.Phase == StartPhase.Aborted && o5.AbortStopSent && w5.Count(0x0302) == n302 + 1, "Abort (E-STOP) sau khi đã Start: gửi 0x0302 Stop tới tủ rồi mới hạ DO");
        var (o6, w6, _, _) = Mk(_ => { }, c => { c.NoFileStart = true; }); Run(o6); o6.Abort("thử E-STOP nấc hv");
        var (o7, w7, _, _) = Mk(_ => { }, c => { c.NoFileStart = true; }); Run(o7); o7.Stop("thử dừng nấc hv");
        CHK(w6.Sent.Count == 0 && w7.Sent.Count == 0 && o6.Phase == StartPhase.Aborted && o7.Phase == StartPhase.Stopped, "nấc hv (không gửi lệnh xuống tủ): Abort và Stop cũng KHÔNG gửi 0x0302");
    }

    // 49c. Điều kiện tự dừng khi chạy rig (thuần tính) + nấc hv không gửi lệnh xuống tủ
    {
        var ml = new RigLimits { Amps = 10, MaxSecs = 600, SocTarget = 31, VMin = 320, VMax = 390 };
        RigFeedback Ok() => new() { BmsOnline = true, HvilOk = true, SysSts = 2, HvSts = 2, Soc = 20, PackCur = 10, AllowChg = 52 };
        ChannelRt Rt(int st = 1, double v = 365, double i = 10, long dc = 0) => new() { Ch = 1, Status = st, V = v, I = i, DcAlarm = dc };
        bool sc = false;
        (string why, bool done)? C(ChannelRt? r, RigFeedback f, long run = 30000, long rtAge = 500, long bmsAge = 100, long bdc = 0, bool started = true) => RigMonitor.Check(r, rtAge, f, bmsAge, ml, run, bdc, 0, started, ref sc);
        CHK(C(Rt(), Ok()) == null, "rig: mọi thứ bình thường -> đi tiếp");
        CHK(RigMonitor.HoldHvAfterStop(100, 0, 0) && RigMonitor.HoldHvAfterStop(1000, 4.8, 0) && RigMonitor.HoldHvAfterStop(1000, double.NaN, 5) && !RigMonitor.HoldHvAfterStop(1000, 0.3, 5) && !RigMonitor.HoldHvAfterStop(3000, 5, 5) && !RigMonitor.HoldHvAfterStop(1000, double.NaN, double.NaN) && RigMonitor.HoldHvAfterStop(1000, -4, 0),
            "rig: dừng có trình tự giữ HV ≥0,5 s và tới khi dòng BMS < 1 A, tối đa 3 s (xả cũng tính)");
        {   // trạng thái lỗi CŨ của tủ ngay sau Start
            int er = (int)ChannelStatus.ErrRestart, pr = (int)ChannelStatus.Protect; bool s2 = false;
            var l2 = new RigLimits { Amps = 10, MaxSecs = 600, SocTarget = 31, VMin = 320, VMax = 390, PreStatus = er };
            (string why, bool done)? C2(int st, long run) => RigMonitor.Check(Rt(st, 365, 0), 500, Ok(), 100, l2, run, 0, 0, true, ref s2);
            CHK(C2(er, 100) == null && C2(er, 4900) == null, "rig: tủ đang ErrRestart từ TRƯỚC Start, vài giây đầu vẫn báo y vậy -> chưa coi là lỗi");
            CHK(C2(er, 5100) is { done: false }, "rig: quá 5 s sau Start tủ vẫn ErrRestart -> dừng bảo vệ");
            CHK(C2(pr, 100) is { done: false }, "rig: tủ chuyển sang Protect (khác trạng thái trước Start) -> dừng ngay");
            l2.PreStatus = -1; CHK(C2(er, 100) is { done: false }, "rig: không rõ trạng thái trước Start mà tủ báo ErrRestart -> dừng ngay");
            l2.PreStatus = er; s2 = true; CHK(C2(er, 100) is { done: false }, "rig: đã từng thấy tủ sạc rồi về ErrRestart -> dừng ngay");
            int cp = (int)ChannelStatus.Complete; s2 = false; l2.PreStatus = cp;
            CHK(C2(cp, 100) == null && C2(cp, 4900) == null, "rig: tủ còn báo Complete của lần chạy TRƯỚC ngay sau Start -> chưa coi là hết quy trình");
            CHK(C2(cp, 5100) is { done: false }, "rig: quá 5 s vẫn Complete cũ, chưa từng thấy chạy -> dừng, KHÔNG tính hoàn tất");
            s2 = true; CHK(C2(cp, 100) is { done: true }, "rig: đã thấy tủ chạy rồi báo Complete -> hết quy trình");
            s2 = false; l2.PreStatus = (int)ChannelStatus.Stop; CHK(C2(cp, 100) is { done: true }, "rig: trước Start là Stop, nay Complete -> hết quy trình");
        }
        {   // quy trình nhiều bước: xả tới SOC thấp -> sạc tới SOC cao -> nghỉ
            List<TestStep> F() => new()
            {
                new TestStep { Name = "XA", Mode = StepMode.CC, Current = -20, Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Le, Value = 30 }, new Cutoff { Type = CutoffType.Time, Value = 3600, Action = CutoffAction.Stop } } },
                new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 30, Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Ge, Value = 50 } } },
                new TestStep { Name = "NGHI", Mode = StepMode.Rest, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 60, Action = CutoffAction.Stop } } },
            };
            var fsup = new RigFlowSupervisor(F());
            CHK(RigFlowSupervisor.Needed(F()) && fsup.MaxAmps == 30, "flow-sup: nhận ra điều kiện cắt SOC phía PC, dòng lớn nhất 30 A");
            { string lp = Path.Combine(Path.GetTempPath(), "rb-selftest-link-" + Guid.NewGuid().ToString("N") + ".lock");
              bool free0 = !CabinetLinkLock.HeldByOther(lp); var h = CabinetLinkLock.TryHold(lp); bool held = h != null && CabinetLinkLock.HeldByOther(lp) && CabinetLinkLock.TryHold(lp) == null; h?.Dispose();
              CHK(free0 && held && !CabinetLinkLock.HeldByOther(lp), "khoá kết nối tủ: nấc hv/charge giữ -> tiến trình khác thấy bận; nhả -> rảnh"); try { File.Delete(lp); } catch { } }
            { string rlp = Path.Combine(Path.GetTempPath(), "rb-selftest-live-" + Guid.NewGuid().ToString("N") + ".json");
              RigLive.Write(new RigLiveState { Ch = 1, Stage = "charge", Phase = "Running", BmsV = RigLive.N(363.6), BmsI = RigLive.N(double.NaN), Soc = 23.5, Log = { "a" } }, rlp);
              var rlr = RigLive.Read(rlp); CHK(rlr != null && rlr.Ch == 1 && rlr.BmsV == 363.6 && rlr.BmsI == null && rlr.Log.Count == 1, "rig-live: ghi/đọc trạng thái lần chạy (NaN -> null)");
              File.SetLastWriteTimeUtc(rlp, DateTime.UtcNow.AddSeconds(-30)); CHK(RigLive.Read(rlp) == null, "rig-live: đang chạy mà file cũ quá 6 s -> coi như không có");
              { string ld = Path.Combine(Path.GetTempPath(), "rb-logo-test-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(ld);
                CHK(RbConsole.LogoDataUri(ld, "vendor") == "", "logo: không có file -> rỗng");
                File.WriteAllBytes(Path.Combine(ld, "logo-vendor.png"), new byte[] { 1, 2, 3 });
                CHK(RbConsole.LogoDataUri(ld, "vendor") == "data:image/png;base64,AQID" && RbConsole.LogoDataUri(ld, "customer") == "", "logo: file png -> data URI, bên kia vẫn rỗng");
                try { Directory.Delete(ld, true); } catch { } }
              RigLive.Write(new RigLiveState { Ch = 1, Done = true, Result = "x" }, rlp); File.SetLastWriteTimeUtc(rlp, DateTime.UtcNow.AddSeconds(-30)); CHK(RigLive.Read(rlp)?.Done == true, "rig-live: lần chạy đã xong vẫn hiện trong 10 phút");
              try { File.Delete(rlp); } catch { } }
            CHK(RigFlowSupervisor.SkipLeading(F(), 15) == 1, "flow-sup: pack vào ở SOC thấp hơn ngưỡng xả -> bỏ bước xả, không nạp cho tủ");
            CHK(RigFlowSupervisor.SkipLeading(F(), 62) == 0 && RigFlowSupervisor.SkipLeading(F(), 40) == 0, "flow-sup: SOC cao hơn ngưỡng xả -> giữ nguyên quy trình");
            CHK(RigFlowSupervisor.SkipLeading(F(), double.NaN) == 0 && RigFlowSupervisor.SkipLeading(F(), -1) == 0, "flow-sup: chưa có SOC -> không bỏ bước nào");
            { var one = F().Take(1).ToList(); CHK(RigFlowSupervisor.SkipLeading(one, 15) == 0, "flow-sup: không bỏ bước cuối cùng"); }
            { var jf = F(); jf[1].Cutoffs[0].Action = CutoffAction.JumpTo; jf[1].Cutoffs[0].JumpTo = 3; CHK(RigFlowSupervisor.SkipLeading(jf, 15) == 0, "flow-sup: quy trình có JumpTo -> không bỏ bước (tránh lệch số bước đích)"); }
            CHK(fsup.Tick(1, 62, -20, 1000).act == RigFlowSupervisor.Act.None, "flow-sup: pack vào ở SOC cao, đang xả -> KHÔNG dừng (khác đường một bước)");
            CHK(fsup.Tick(1, double.NaN, -20, 1500).act == RigFlowSupervisor.Act.None && fsup.Tick(1, -1, -20, 1600).act == RigFlowSupervisor.Act.None, "flow-sup: chưa có SOC -> không làm gì");
            var j1 = fsup.Tick(1, 30, -20, 2000);
            CHK(j1.act == RigFlowSupervisor.Act.Jump && j1.toStep == 2, "flow-sup: xả tới ngưỡng -> nhảy bước 2");
            CHK(fsup.Tick(1, 29.9, -20, 3000).act == RigFlowSupervisor.Act.None, "flow-sup: đang chờ tủ sang bước -> không gửi dồn");
            var j2 = fsup.Tick(1, 29.9, -20, 7100);
            CHK(j2.act == RigFlowSupervisor.Act.Jump && j2.toStep == 2, "flow-sup: 5 s tủ chưa sang bước -> gửi lại");
            CHK(fsup.Tick(2, 30, 30, 8000).act == RigFlowSupervisor.Act.None && fsup.Pending < 0, "flow-sup: tủ sang bước 2 -> xong lệnh nhảy");
            CHK(fsup.Tick(2, 49.9, 30, 9000).act == RigFlowSupervisor.Act.None, "flow-sup: đang sạc, chưa tới ngưỡng -> đi tiếp");
            var j3 = fsup.Tick(2, 50, 30, 10000);
            CHK(j3.act == RigFlowSupervisor.Act.Jump && j3.toStep == 3, "flow-sup: sạc tới ngưỡng -> nhảy bước nghỉ");
            CHK(fsup.Tick(3, 50.2, 0, 11000).act == RigFlowSupervisor.Act.None, "flow-sup: bước nghỉ -> để tủ tự đếm thời gian");
            var fsup2 = new RigFlowSupervisor(F()); fsup2.Tick(1, 30, -20, 0); fsup2.Tick(1, 30, -20, 5001); fsup2.Tick(1, 30, -20, 10002);
            CHK(fsup2.Tick(1, 30, -20, 15003).act == RigFlowSupervisor.Act.Fault, "flow-sup: gửi 3 lần tủ không sang bước -> dừng bảo vệ");
            CHK(new RigFlowSupervisor(F()).Tick(0, 52.5, 30, 0).act == RigFlowSupervisor.Act.Fault, "flow-sup: SOC vượt ngưỡng sạc + 2 % mà còn dòng sạc -> dừng bảo vệ dù không đọc được bước");
            CHK(new RigFlowSupervisor(F()).Tick(0, 27.9, -20, 0).act == RigFlowSupervisor.Act.Fault, "flow-sup: SOC dưới ngưỡng xả − 2 % mà còn dòng xả -> dừng bảo vệ");
            var last = new List<TestStep> { new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 10, Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Ge, Value = 40 } } } };
            CHK(new RigFlowSupervisor(last).Tick(1, 40, 10, 0).act == RigFlowSupervisor.Act.Finish, "flow-sup: bước cuối đạt SOC -> kết thúc đạt");
            var keyed = new List<TestStep> { new TestStep { Mode = StepMode.CC, Current = 10, Cutoffs = { new Cutoff { Type = CutoffType.Soc, Cmp = Cmp.Ge, Value = 40, SignalKey = 135173 } } } };
            CHK(!RigFlowSupervisor.Needed(keyed) && new RigFlowSupervisor(keyed).Tick(1, 45, 10, 0).act == RigFlowSupervisor.Act.None, "flow-sup: điều kiện SOC có khoá tín hiệu -> để tủ tự cắt");
            {   // lựa chọn theo bước (VinFast 16/12/2026): ô tích, tự dừng, giới hạn theo BMS, nghỉ tới khi áp ổn định
                var so_lim0 = new Dictionary<string, (double? min, double? max)> { ["cellVRun"] = (2.5, 3.65), ["cellVdiff"] = (null, 50), ["tempC"] = (0, 45), ["tempDiff"] = (null, 8), ["errorLevel"] = (null, 0), ["insulation"] = (500, null), ["curDiff"] = (null, 3) };
                var so_stp = new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 52, StopOn = new() { "cellVRun", "tempC", "curDiff" } };
                var so_okM = StepGuardMeas.Empty; so_okM.CellVMax = 3.40; so_okM.CellVMin = 3.30; so_okM.TempMax = 30; so_okM.TempMin = 27; so_okM.CabI = 52; so_okM.BmsI = 51.6;
                var sgd1 = new RigStepGuard(so_lim0);
                CHK(sgd1.Check(1, so_stp, so_okM, 0) == null && sgd1.Check(1, so_stp, so_okM, 5000) == null, "tự dừng: số đo trong giới hạn -> không dừng");
                var so_hot = so_okM; so_hot.TempMax = 46;
                CHK(sgd1.Check(1, so_stp, so_hot, 6000) == null && sgd1.Check(1, so_stp, so_hot, 7900) == null, "tự dừng: vượt chưa đủ 2 s liên tục -> chưa dừng");
                CHK(sgd1.Check(1, so_stp, so_hot, 8000) is { } so_w1 && so_w1.Contains("nhiệt độ cao nhất"), "tự dừng: nhiệt vượt liên tục 2 s -> dừng, nêu đúng mục");
                var sgd2 = new RigStepGuard(so_lim0); sgd2.Check(1, so_stp, so_hot, 0); sgd2.Check(1, so_stp, so_okM, 1000);
                CHK(sgd2.Check(1, so_stp, so_hot, 2500) == null, "tự dừng: về lại trong giới hạn thì đếm lại từ đầu (lọc mẫu đơn lẻ)");
                var so_dv = so_okM; so_dv.CellVDiff = 0.080;
                CHK(new RigStepGuard(so_lim0) is var sgd3 && sgd3.Check(1, so_stp, so_dv, 0) == null && sgd3.Check(1, so_stp, so_dv, 9000) == null, "tự dừng: mục KHÔNG tích (chênh áp cell) vượt giới hạn -> không dừng, chỉ ghi");
                var so_stpDv = new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 52, StopOn = new() { "cellVdiff" } };
                CHK(new RigStepGuard(so_lim0) is var sgd4 && sgd4.Check(1, so_stpDv, so_dv, 0) == null && sgd4.Check(1, so_stpDv, so_dv, 2000) != null, "tự dừng: chênh áp cell 80 mV so với giới hạn mV của hồ sơ -> dừng khi đã tích");
                CHK(new RigStepGuard(new()) is var sgd5 && sgd5.Check(1, so_stp, so_hot, 0) == null && sgd5.Check(1, so_stp, so_hot, 9000) == null, "tự dừng: hồ sơ chưa có giới hạn -> không xét");
                CHK(new RigStepGuard(so_lim0) is var sgd6 && sgd6.Check(1, so_stp, StepGuardMeas.Empty, 0) == null && sgd6.Check(1, so_stp, StepGuardMeas.Empty, 9000) == null, "tự dừng: không có số đo -> không xét");
                var so_cd = so_okM; so_cd.BmsI = 45;
                CHK(new RigStepGuard(so_lim0) is var sgd7 && sgd7.Check(1, so_stp, so_cd, 0) == null && sgd7.Check(1, so_stp, so_cd, 2000) is { } so_w7 && so_w7.Contains("lệch dòng"), "tự dừng: dòng tủ và dòng BMS lệch quá giới hạn -> dừng");
                var sgd8 = new RigStepGuard(so_lim0); sgd8.Check(1, so_stp, so_hot, 0);
                CHK(sgd8.Check(2, so_stp, so_hot, 1900) == null && sgd8.Check(2, so_stp, so_hot, 3800) == null && sgd8.Check(2, so_stp, so_hot, 3900) != null, "tự dừng: sang bước khác thì đếm lại");
                List<TestStep> so_CS() => new() { new TestStep { Name = "XA", Mode = StepMode.CC, Current = -52, LimitByBms = true }, new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 52, LimitByBms = true }, new TestStep { Name = "SAC2", Mode = StepMode.CC, Current = 52 } };
                var so_c1 = so_CS(); var so_n1 = RigStepGuard.ClampToBms(so_c1, 40.7, 100);
                CHK(so_c1[0].Current == -52 && so_c1[1].Current == 40 && so_c1[2].Current == 52 && so_n1.Count == 1, "giới hạn theo BMS: sạc 52 A hạ còn 40 A (BMS cho 40,7 A); xả trong mức thì giữ; bước không tích thì giữ");
                var so_c2 = so_CS(); RigStepGuard.ClampToBms(so_c2, 200, 30.2);
                CHK(so_c2[0].Current == -30 && so_c2[1].Current == 52, "giới hạn theo BMS: xả 52 A hạ còn 30 A, giữ dấu âm; không bao giờ tăng dòng");
                var so_c3 = so_CS(); var so_n3 = RigStepGuard.ClampToBms(so_c3, 0, double.NaN);
                CHK(so_c3[0].Current == -52 && so_c3[1].Current == 52 && so_n3.Count == 2, "giới hạn theo BMS: mức cho phép 0 hoặc không đọc được -> giữ nguyên bước, có ghi chú");
                var so_rs = new RestSettle(); bool so_st1 = false; for (long tq = 0; tq <= 59000; tq += 1000) so_st1 |= so_rs.Feed(tq, 370.000, 5);
                CHK(!so_st1 && so_rs.Feed(60000, 370.001, 5), "nghỉ tới khi ổn định: chưa đủ một cửa sổ 60 s thì chưa kết thúc; đủ và áp gần như đứng yên -> kết thúc");
                var so_rs2 = new RestSettle(); bool so_st2 = false; for (long tq = 0; tq <= 120000; tq += 1000) so_st2 |= so_rs2.Feed(tq, 370 + tq * 0.0000005, 5);
                CHK(!so_st2, "nghỉ tới khi ổn định: áp còn hồi 30 mV/phút so với ngưỡng 5 -> chưa kết thúc");
    var so_rs3 = new RestSettle(); bool so_st3 = false; for (long tq = 0; tq <= 60000; tq += 500) so_st3 |= so_rs3.Feed(tq, (tq / 500) % 3 == 0 ? 369.5 : 369.6, 20);
    CHK(so_st3, "nghỉ tới khi ổn định: số đo nhảy qua lại một nấc 0,1 V của BMS (pack đứng yên) vẫn được coi là ổn định");
    var so_rs4 = new RestSettle(); bool so_st4 = false; for (long tq = 0; tq <= 90000; tq += 500) so_st4 |= so_rs4.Feed(tq, Math.Round(374 - tq * 0.00002, 1), 20);
    CHK(!so_st4, "nghỉ tới khi ổn định: áp còn tụt 1,2 V/phút (đọc theo nấc 0,1 V) -> chưa kết thúc");
                List<TestStep> so_RF() => new() { new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 20, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 600, Action = CutoffAction.Next } } },
                    new TestStep { Name = "NGHI", Mode = StepMode.Rest, SettleMvPerMin = 5, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 1800, Action = CutoffAction.Next } } },
                    new TestStep { Name = "NGHI2", Mode = StepMode.Rest, SettleMvPerMin = 5, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 1800, Action = CutoffAction.Stop } } } };
                var so_sp = new RigFlowSupervisor(so_RF()); var so_a0 = RigFlowSupervisor.Act.None; int so_to0 = 0;
                for (long tq = 0; tq <= 60000 && so_a0 == RigFlowSupervisor.Act.None; tq += 1000) { var so_r0 = so_sp.Tick(2, 30, 0, tq, 370.0); so_a0 = so_r0.act; so_to0 = so_r0.toStep; }
                CHK(so_a0 == RigFlowSupervisor.Act.Jump && so_to0 == 3, "nghỉ tới khi ổn định: bước nghỉ giữa quy trình -> gửi nhảy sang bước kế");
                var so_sp2 = new RigFlowSupervisor(so_RF()); var so_a2 = RigFlowSupervisor.Act.None;
                for (long tq = 0; tq <= 60000 && so_a2 == RigFlowSupervisor.Act.None; tq += 1000) so_a2 = so_sp2.Tick(3, 30, 0, tq, 370.0).act;
                CHK(so_a2 == RigFlowSupervisor.Act.Finish, "nghỉ tới khi ổn định: bước nghỉ cuối -> hết quy trình");
                var so_sp3 = new RigFlowSupervisor(so_RF()); var so_a3 = RigFlowSupervisor.Act.None;
                for (long tq = 0; tq <= 120000 && so_a3 == RigFlowSupervisor.Act.None; tq += 1000) so_a3 = so_sp3.Tick(1, 30, 20, tq, 370.0).act;
                CHK(RigFlowSupervisor.Needed(new() { new TestStep { Name = "NGHI", Mode = StepMode.Rest, SettleMvPerMin = 5, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 600, Action = CutoffAction.Stop } } } }), "nghỉ tới khi ổn định: quy trình chỉ có bước nghỉ ổn định áp vẫn bật bộ giám sát bước phía PC");
    CHK(so_a3 == RigFlowSupervisor.Act.None, "nghỉ tới khi ổn định: không áp dụng cho bước sạc dù áp đứng yên");
                var so_bad1 = new TestFlow { Steps = { new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 10, SettleMvPerMin = 5 } } };
                var so_bad2 = new TestFlow { Steps = { new TestStep { Name = "NGHI", Mode = StepMode.Rest, Measure = new() { "curDiff" } } } };
                var so_bad3 = new TestFlow { Steps = { new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 10, StopOn = new() { "khongco" } } } };
                var so_good = new TestFlow { Phases = new() { ["before"] = new() { "soc", "cellV" }, ["hvOn"] = new() }, Steps = { new TestStep { Name = "SAC", Mode = StepMode.CC, Current = 10, LimitByBms = true, LogMs = 1000, Measure = new() { "current", "temp" }, StopOn = new() { "tempC" } },
                    new TestStep { Name = "NGHI", Mode = StepMode.Rest, SettleMvPerMin = 5, Measure = new() { "ocv" } } } };
                CHK(StepOpt.Problem(so_bad1) != "" && StepOpt.Problem(so_bad2) != "" && StepOpt.Problem(so_bad3) != "" && StepOpt.Problem(so_good) == "", "lựa chọn theo bước: khai sai (ổn định áp ở bước sạc, nhóm lạ, mục tự dừng lạ) bị từ chối; khai đúng được nhận");
                var so_rt2 = TestFlow.Parse(System.Text.Json.JsonSerializer.Serialize(so_good));
                CHK(so_rt2.Steps[0].LimitByBms && so_rt2.Steps[0].LogMs == 1000 && so_rt2.Steps[0].StopOn![0] == "tempC" && so_rt2.Steps[1].SettleMvPerMin == 5 && so_rt2.Phases!["before"].Count == 2 && TestFlow.Parse("{\"Steps\":[{\"Name\":\"A\",\"Mode\":\"Rest\"}]}").Steps[0].Measure == null,
                    "lựa chọn theo bước: lưu rồi đọc lại giữ nguyên; quy trình cũ không khai thì như trước (tất cả, không tự dừng)");
            }
        }
        CHK(C(Rt(), Ok(), bmsAge: 2500) is { done: false }, "rig: BMS im lặng > 2 s -> dừng bảo vệ");
        var mf1 = Ok(); mf1.HvSts = 0; CHK(C(Rt(), mf1) is { done: false }, "rig: BMS báo HV tắt -> dừng bảo vệ");
        var mf2 = Ok(); mf2.HvilOk = false; CHK(C(Rt(), mf2) is { done: false }, "rig: HVIL hở -> dừng bảo vệ");
        var mf3 = Ok(); mf3.Soc = 31; CHK(C(Rt(), mf3) is { done: true }, "rig: SOC đạt mục tiêu -> kết thúc đạt");
        CHK(C(Rt(), Ok(), run: 600000) is { done: true }, "rig: hết thời gian -> kết thúc");
        CHK(C(Rt(i: 14), Ok()) is { done: false } && C(Rt(i: 12.9), Ok()) == null, "rig: dòng tủ vượt đặt 10 % + 2 A -> dừng");
        var mf4 = Ok(); mf4.PackCur = 20; mf4.AllowChg = 15; ml.Amps = 30; CHK(C(Rt(i: 20), mf4, run: 1000) == null && C(Rt(i: 20), mf4, run: 1400) == null && C(Rt(i: 20), mf4, run: 1500) is { done: false }, "rig: dòng vượt mức BMS cho phép LIÊN TỤC 500 ms -> dừng (mẫu đầu chưa dừng)");
        mf4.AllowOverSinceMs = -1; mf4.AllowChg = 0; bool alw1 = C(Rt(i: 20), mf4, run: 1000) == null; mf4.AllowChg = 67; alw1 &= C(Rt(i: 20), mf4, run: 1100) == null && mf4.AllowOverSinceMs < 0; mf4.AllowChg = 0; alw1 &= C(Rt(i: 20), mf4, run: 1600) == null;
        CHK(alw1, "rig: một mẫu 'cho phép 0 A' đơn lẻ rồi trở lại -> KHÔNG dừng, bộ đếm về 0"); ml.Amps = 10;
        CHK(C(Rt(v: 391), Ok()) is { done: false } && C(Rt(v: 300), Ok()) is { done: false } && C(Rt(v: 300), Ok(), run: 5000) == null, "rig: áp kênh ngoài ngưỡng -> dừng (áp thấp có 20 s ân hạn lúc khởi động)");
        CHK(C(Rt(dc: 1L << 56), Ok()) is { done: false } && C(Rt(dc: 1L << 8), Ok(), bdc: 1L << 8) == null, "rig: bit lỗi DC MỚI -> dừng; bit có sẵn trước Start thì bỏ qua");
        CHK(C(Rt(st: 4), Ok()) is { done: false } && C(Rt(st: 7), Ok()) is { done: true }, "rig: tủ Protect -> dừng; Complete -> kết thúc đạt");
        sc = false; CHK(C(Rt(st: 6), Ok(), run: 5000) == null && C(Rt(st: 6), Ok(), run: 25000) is { done: false }, "rig: tủ còn Stop trong 20 s đầu -> chờ; sau đó -> dừng");
        CHK(C(Rt(), Ok(), rtAge: 11000) is { done: false } && C(null, Ok(), rtAge: 11000, started: false) == null, "rig: mất realtime tủ > 10 s -> dừng (nấc hv không cần realtime)");

        var hg = new SafetyGuard(new MockEstop(true)); hg.Arm(); var hd = new MockDigitalOut(); var hw = new MockWriter();
        var ho = new StartOrchestrator(hg, new Pci1734Do(hd, hg), hd, new CanetPump(new MockCanPort(), hg), new GuardedWriter(hw, hg),
            new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, NoFileStart = true, StepGuid = "G", Steps = { new TestStep { Mode = StepMode.CC, Current = 5 } } });
        var hfb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 368 };
        for (int k = 0; k < 25 && ho.Phase != StartPhase.Running; k++) ho.Advance(hfb, 0);
        CHK(ho.Phase == StartPhase.Running && hw.Sent.Count == 0, "nấc hv (NoFileStart): tới HV ON + OCV đạt mà KHÔNG gửi lệnh nào xuống tủ");
        {   // điện áp đo lên chậm sau HV ON (realtime tủ trễ): chờ tối đa OcvSettleMs, quá hạn vẫn ngoài cửa sổ thì dừng
            StartPhase RunOcv(Func<long, double> volt, long settle)
            {
                var g2 = new SafetyGuard(new MockEstop(true)); g2.Arm(); var d2 = new MockDigitalOut();
                var o2 = new StartOrchestrator(g2, new Pci1734Do(d2, g2), d2, new CanetPump(new MockCanPort(), g2), new GuardedWriter(new MockWriter(), g2),
                    new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, NoFileStart = true, StepGuid = "G", OcvSettleMs = settle, Steps = { new TestStep { Mode = StepMode.CC, Current = 5 } } });
                var f2 = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 0 };
                long tOcv = -1;
                for (long ms = 0; ms <= 8000 && o2.Phase is not (StartPhase.Running or StartPhase.Error or StartPhase.Aborted); ms += 100)
                { if (o2.Phase == StartPhase.OcvChecked && tOcv < 0) tOcv = ms; f2.PackVolt = volt(tOcv < 0 ? 0 : ms - tOcv); o2.Advance(f2, ms); }
                return o2.Phase;
            }
            CHK(RunOcv(dt => dt < 1500 ? 59 : 365, 3000) == StartPhase.Running, "OCV: số đo lên chậm 1,5 s rồi vào cửa sổ -> chờ rồi chạy tiếp (OcvSettleMs = 3 s)");
            CHK(RunOcv(dt => 59, 3000) == StartPhase.Error, "OCV: quá 3 s vẫn ngoài cửa sổ -> dừng");
            CHK(RunOcv(dt => dt < 1500 ? 59 : 365, 0) == StartPhase.Error, "OCV: OcvSettleMs = 0 -> xét ngay như cũ");
            {   // --ins-req: xung yêu cầu trên một khung rest-bus (ID/bit do người chạy cấp)
                var ir = RigCharge.ParseInsReq(new[] { "--ins-req", "217:1:40:15" })!.Value;
                CHK(ir.id == 0x217 && ir.idx == 1 && ir.mask == 0x40 && ir.ms == 15000 && ir.delay == 0, "--ins-req: đọc đúng ID:BYTE:MASK:GIÂY");
                var ir5 = RigCharge.ParseInsReq(new[] { "--ins-req", "217:1:40:40:15" })!.Value; var c1 = new byte[] { 0, 0x43, 0, 0, 0, 0, 0, 0 }; var c2 = new byte[] { 0, 0x03, 0, 0, 0, 0, 0, 0 }; var c3 = new byte[] { 0, 0x43, 0, 0, 0, 0, 0, 0 };
                CHK(ir5.delay == 40000 && ir5.ms == 15000 && !RigCharge.ApplyInsReq(ir5, c1, 39999) && c1[1] == 0x03 && RigCharge.ApplyInsReq(ir5, c2, 40000) && c2[1] == 0x43 && !RigCharge.ApplyInsReq(ir5, c3, 55000) && c3[1] == 0x03, "--ins-req 5 ô: xoá bit trong thời gian trễ, bật đủ số giây, rồi xoá");
                var b1 = new byte[] { 0, 0x03, 0, 0, 0, 0, 0, 0 }; bool on1 = RigCharge.ApplyInsReq(ir, b1, 14999);
                var b2 = new byte[] { 0, 0x43, 0, 0, 0, 0, 0, 0 }; bool on2 = RigCharge.ApplyInsReq(ir, b2, 15000);
                CHK(on1 && b1[1] == 0x43 && !on2 && b2[1] == 0x03, "--ins-req: trong xung bật bit, hết xung xoá bit, không đụng bit khác");
                CHK(RigCharge.ParseInsReq(new[] { "--go" }) == null, "--ins-req: không có tuỳ chọn -> phát đúng như hồ sơ");
                bool bad = false; try { RigCharge.ParseInsReq(new[] { "--ins-req", "217:0:40:15" }); } catch (ArgumentException) { bad = true; }
                CHK(bad, "--ins-req: byte 0 (checksum) bị từ chối");
            }
            (StartPhase ph, long tPass) RunIns(Func<long, double> kohm, long settle)
            {
                var g2 = new SafetyGuard(new MockEstop(true)); g2.Arm(); var d2 = new MockDigitalOut();
                var o2 = new StartOrchestrator(g2, new Pci1734Do(d2, g2), d2, new CanetPump(new MockCanPort(), g2), new GuardedWriter(new MockWriter(), g2),
                    new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, NoFileStart = true, StepGuid = "G", InsulationSettleMs = settle, PhaseTimeoutMs = 5000, Steps = { new TestStep { Mode = StepMode.CC, Current = 5 } } });
                var f2 = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 3999, HvSts = 2, PackVolt = 365 };
                long tIns = -1, tPass = -1;
                for (long ms = 0; ms <= 60000 && o2.Phase is not (StartPhase.Running or StartPhase.Error or StartPhase.Aborted); ms += 100)
                { if (o2.Phase == StartPhase.Insulation && tIns < 0) tIns = ms; if (tIns >= 0) f2.InsulationKohm = kohm(ms - tIns); o2.Advance(f2, ms); if (tPass < 0 && o2.Phase > StartPhase.Insulation && tIns >= 0) tPass = ms - tIns; }
                return (o2.Phase, tPass);
            }
            {   // --restbus-after-ins: không phát rest-bus trước khi đọc xong cách điện
                var rb_g3 = new SafetyGuard(new MockEstop(true)); rb_g3.Arm(); var rb_d3 = new MockDigitalOut(); var rb_p3 = new CanetPump(new MockCanPort(), rb_g3); int rb_sent = 0; rb_p3.Add(0x10, 20, () => { rb_sent++; return new byte[8]; });
                var rb_o3 = new StartOrchestrator(rb_g3, new Pci1734Do(rb_d3, rb_g3), rb_d3, rb_p3, new GuardedWriter(new MockWriter(), rb_g3),
                    new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, NoFileStart = true, StepGuid = "G", InsulationSettleMs = 5000, RestBusAfterInsulation = true, RestBusSettleMs = 3000, PhaseTimeoutMs = 5000, Steps = { new TestStep { Mode = StepMode.CC, Current = 5 } } });
                var rb_f3 = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 16000, HvSts = 2, PackVolt = 365 };
                long rb_tIns3 = -1, rb_tFirst = -1, rb_tNext = -1;
                for (long ms = 0; ms <= 60000 && rb_o3.Phase is not (StartPhase.Running or StartPhase.Error or StartPhase.Aborted); ms += 100)
                { if (rb_o3.Phase == StartPhase.Insulation && rb_tIns3 < 0) rb_tIns3 = ms; rb_o3.Advance(rb_f3, ms); if (rb_sent > 0 && rb_tFirst < 0) rb_tFirst = ms - rb_tIns3; if (rb_tNext < 0 && rb_o3.Phase > StartPhase.Insulation && rb_tIns3 >= 0) rb_tNext = ms - rb_tIns3; }
                CHK(rb_o3.Phase == StartPhase.Running && rb_tFirst >= 5000 && rb_tFirst < 5300 && rb_tNext >= 8000 && rb_tNext < 8400, "rest-bus sau cách điện: không phát khung nào trước khi cách điện đạt, phát rồi chờ RestBusSettleMs mới đi tiếp");
                rb_f3 = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 20, HvSts = 2, PackVolt = 365 }; rb_sent = 0;
                var rb_g4 = new SafetyGuard(new MockEstop(true)); rb_g4.Arm(); var rb_d4 = new MockDigitalOut(); var rb_p4 = new CanetPump(new MockCanPort(), rb_g4); rb_p4.Add(0x10, 20, () => { rb_sent++; return new byte[8]; });
                var rb_o4 = new StartOrchestrator(rb_g4, new Pci1734Do(rb_d4, rb_g4), rb_d4, rb_p4, new GuardedWriter(new MockWriter(), rb_g4),
                    new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, NoFileStart = true, StepGuid = "G", InsulationSettleMs = 5000, RestBusAfterInsulation = true, PhaseTimeoutMs = 5000, Steps = { new TestStep { Mode = StepMode.CC, Current = 5 } } });
                for (long ms = 0; ms <= 60000 && rb_o4.Phase is not (StartPhase.Running or StartPhase.Error or StartPhase.Aborted); ms += 100) rb_o4.Advance(rb_f3, ms);
                CHK(rb_o4.Phase == StartPhase.Error && rb_sent == 0, "rest-bus sau cách điện: cách điện dưới ngưỡng -> dừng, không phát rest-bus");
            }
            var i1 = RunIns(dt => dt < 20000 ? 3999 : 16000, 30000);
            CHK(i1.ph == StartPhase.Running && i1.tPass >= 30000 && i1.tPass < 31000, "cách điện: chờ đủ 30 s cho BMS đo rồi mới xét ngưỡng (không tính quá giờ pha trong lúc chờ)");
            CHK(RunIns(dt => dt < 20000 ? 3999 : 20, 30000).ph == StartPhase.Error, "cách điện: sau thời gian chờ, số đo thật dưới ngưỡng -> dừng (giá trị mặc định ban đầu không được dùng để cho qua)");
            CHK(RunIns(dt => 3999, 0).tPass < 1000, "cách điện: InsulationSettleMs = 0 -> xét ngay như cũ");
        }

        var rpj = Path.Combine(Path.GetTempPath(), "rb-rigprof-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(rpj, "{ /* chú thích */ \"Limits\": { \"PackVoltageMin\": 100, \"PackVoltageMax\": 200 }, \"Bms\": { \"SignalMap\": { \"HvSts\": \"X_HV\" }, \"RestBus\": [ { \"Id\": 5, \"PeriodMs\": 20, \"InitHex\": \"0A 00 00 00 00 00 00 00\", \"Name\": \"A\" }, { \"Id\": 6, \"PeriodMs\": 50, \"InitHex\": \"00 40\", \"Name\": \"B\", \"Protection\": \"none\", \"Enabled\": false }, ] } }");
        var rp = RigProfile.Load(rpj); File.Delete(rpj);
        CHK(rp.Frames.Count == 1 && rp.Frames[0].id == 5 && rp.Frames[0].protect && rp.Sig["hvsts"] == "X_HV" && rp.VMin == 100 && rp.VMax == 200, "RigProfile: đọc rest-bus (bỏ khung Enabled=false), bảng tên tín hiệu, ngưỡng áp");

        // ── số đo mở rộng của BMS: khung đánh số (cell, đầu dò nhiệt), cờ lỗi, Ah/Wh, DCIR, ghi/đọc telemetry ──
        var tdbc = Dbc.Parse("BO_ 100 T_Cells: 8 BMS\n SG_ X_Voltage_FrameNumber : 0|8@1+ (1,0) [0|255] \"\" V\n SG_ X_Voltage_Value1 : 8|16@1+ (1,0) [0|5000] \"\" V\n SG_ X_Voltage_Value2 : 24|16@1+ (1,0) [0|5000] \"\" V\n"
            + "BO_ 101 T_Temps: 8 BMS\n SG_ X_Temp_FrameNumber : 0|8@1+ (1,0) [1|255] \"\" V\n SG_ X_Temp_Value1 : 8|8@1+ (1,-40) [-40|215] \"\" V\n SG_ X_Temp_Value2 : 16|8@1+ (1,-40) [-40|215] \"\" V\n"
            + "BO_ 102 T_FaultMgr: 8 BMS\n SG_ X_bErrA : 0|1@1+ (1,0) [0|1] \"\" V\n SG_ X_RollCnt : 8|4@1+ (1,0) [0|15] \"\" V\n"
            + "BO_ 103 T_Vol: 8 BMS\n SG_ X_MaxCellVol : 0|16@1+ (0.001,0) [0|6] \"V\" V\n");
        var tm = new BmsTelemetry(rp, tdbc);
        tm.Feed(tdbc.ById(100)!, new byte[] { 1, 0x80, 0x0C, 0xE4, 0x0C, 0, 0, 0 });      // khung 1: 3200, 3300
        tm.Feed(tdbc.ById(100)!, new byte[] { 2, 0xB2, 0x0C, 0x00, 0x00, 0, 0, 0 });      // khung 2: 3250, ô không dùng
        tm.Feed(tdbc.ById(100)!, new byte[] { 0, 0xFF, 0x0F, 0xFF, 0x0F, 0, 0, 0 });      // khung số 0: bỏ
        tm.Feed(tdbc.ById(101)!, new byte[] { 1, 66, 255, 0, 0, 0, 0, 0 });               // 26 °C, ô đầy thang = không dùng
        var tcs = tm.CellStats();
        CHK(tm.Cells.Length == 3 && tm.Cells[0] == 3200 && tm.Cells[1] == 3300 && tm.Cells[2] == 3250 && tcs.n == 3 && tcs.iMin == 0 && tcs.iMax == 1 && Math.Abs(tcs.sumV - 9.75) < 1e-9,
            "telemetry: khung cell đánh số -> cell thứ (n-1)·N+k, bỏ khung số 0 và ô không dùng, giá trị mV đổi ra V khi cộng");
        CHK(tm.Temps.Length == 1 && tm.Temps[0] == 26, "telemetry: khung đầu dò nhiệt đánh số, ô đầy thang bị bỏ");
        tm.CellCount = 2; bool cc2 = tm.Cells.Length == 2 && tm.CellStats().n == 2; tm.CellCount = 0;
        CHK(cc2 && tm.Cells.Length == 3, "telemetry: --cells N chỉ lấy N giá trị đầu (BMS gửi dư ô ở khung cuối)");
        tm.Feed(tdbc.ById(102)!, new byte[] { 0, 3, 0, 0, 0, 0, 0, 0 }); tm.Feed(tdbc.ById(102)!, new byte[] { 1, 4, 0, 0, 0, 0, 0, 0 }); tm.Feed(tdbc.ById(102)!, new byte[] { 1, 5, 0, 0, 0, 0, 0, 0 });
        tm.Feed(tdbc.ById(103)!, new byte[] { 0xE4, 0x0C, 0, 0, 0, 0, 0, 0 });
        CHK(tm.FlagChanges.Count == 1 && tm.FlagChanges[0] == ("X_bErrA", 1L) && Math.Abs((tm.Get("CellVMax") ?? 0) - 3.3) < 1e-9, "telemetry: cờ lỗi BMS chỉ báo khi đổi giá trị (bỏ bộ đếm vòng); tín hiệu tổng hợp đọc theo hậu tố tên");
        CHK(tm.AllKeys.Select(k => k.key).SequenceEqual(new[] { "T_FaultMgr.X_bErrA", "T_Vol.X_MaxCellVol" }) && tm.AllKeys[1].unit == "V" && tm.All["T_FaultMgr.X_bErrA"] == 1 && Math.Abs(tm.All["T_Vol.X_MaxCellVol"] - 3.3) < 1e-9,
            "telemetry: bảng MỌI tín hiệu BMS — khoá Khung.TínHiệu, bỏ bộ đếm và ô của khung đánh số, có đơn vị");
        {
            var bd = Path.Combine(Path.GetTempPath(), "rb-bms-" + Guid.NewGuid().ToString("N")); var tb = new BmsTelemetry(rp, tdbc);
            using (var bl = new TeleLog(bd))
            {
                tb.Feed(tdbc.ById(103)!, new byte[] { 0xE4, 0x0C, 0, 0, 0, 0, 0, 0 }); bl.BmsRow(0, tb);
                tb.Feed(tdbc.ById(102)!, new byte[] { 1, 0, 0, 0, 0, 0, 0, 0 }); tb.Feed(tdbc.ById(103)!, new byte[] { 0x48, 0x0D, 0, 0, 0, 0, 0, 0 }); bl.BmsRow(2, tb);
            }
            var bls = File.ReadAllLines(Path.Combine(bd, "bms.csv"));
            CHK(bls.Length == 4 && bls[0] == "t,T_Vol.X_MaxCellVol,T_FaultMgr.X_bErrA" && bls[1] == "unit,V," && bls[2] == "0,3.3" && bls[3] == "2,3.4,1", "bms.csv: khung xuất hiện sau -> thêm cột cuối, viết lại tiêu đề, giữ dòng cũ");
            try { Directory.Delete(bd, true); } catch { }
        }
        for (long ms = 0; ms <= 3600_000; ms += 1000) tm.Integrate(10, 400, ms);
        for (long ms = 3601_000; ms <= 5400_000; ms += 1000) tm.Integrate(-5, 400, ms);
        CHK(Math.Abs(tm.AhChg - 10) < 0.01 && Math.Abs(tm.AhDis - 2.5) < 0.01 && Math.Abs(tm.WhChg - 4000) < 5 && Math.Abs(tm.AhNet - 7.5) < 0.02, "telemetry: đếm Ah/Wh theo dòng BMS, tách sạc và xả");
        var td = new BmsTelemetry(rp, tdbc); DcirEvent? tev = null; int tevN = 0;
        void TCell(int mv) => td.Feed(tdbc.ById(100)!, new byte[] { 1, (byte)(mv & 0xFF), (byte)(mv >> 8), (byte)(mv & 0xFF), (byte)(mv >> 8), 0, 0, 0 });
        for (long ms = 0; ms <= 20000; ms += 200)
        { bool on = ms > 5000; TCell(on ? 3210 : 3200); if (td.DcirStep(ms, on ? 50 : 0, on ? 372 : 360) is { } e) { tev = e; tevN++; } }
        CHK(tevN == 1 && tev != null && Math.Abs(tev.PackMohm - 240) < 0.01 && tev.CellMohm.Length == 2 && Math.Abs((tev.CellMohm[0] ?? 0) - 0.2) < 1e-6 && tev.I0 == 0 && tev.I1 == 50,
            "telemetry: DCIR từ bước dòng 0 -> 50 A sau 10 s: pack 240 mΩ, cell 0,2 mΩ, chỉ một lần đo");
        var td2 = new BmsTelemetry(rp, tdbc); int tev2 = 0;
        for (long ms = 0; ms <= 20000; ms += 200) { double ia = ms <= 5000 ? 0 : ms < 9000 ? 50 : ms < 14000 ? 20 : 35; if (td2.DcirStep(ms, ia, 365) != null) tev2++; }
        CHK(tev2 == 0, "telemetry: dòng không giữ ổn định đủ 10 s sau bước -> không ghi DCIR");
        var tdir = Path.Combine(Path.GetTempPath(), "rb-tele-" + Guid.NewGuid().ToString("N"));
        using (var tlg = new TeleLog(tdir, canLog: true))
        {
            tlg.Row(0, "Running", "1/2", 360, 0, 20, 4000, 50, 360.2, 0, "Charge", 0, tm);       // lần đầu: chưa ghi cell/đầu dò (chờ số phần tử đứng yên)
            tlg.Row(2, "Running", "1/2", 361, 10, 20.1, 4000, 50, 361.1, 9.9, "Charge", 1L << 58, tm);
            tlg.Row(4, "Running", "2/2", 362, 10, 20.2, 4000, 50, null, null, "Charge", 0, tm); tlg.Row(6, "Running, \"x\"", "2/2", 363, 10, 20.3, -1, -1, null, null, "", 0, tm);
            tlg.Event(1, "phase", "Running: có dấu , phẩy"); tlg.Dcir(tev!); tlg.Can(5, 0x100, new byte[] { 1, 2 });
        }
        var tjs = System.Text.Json.JsonSerializer.Serialize(TeleLog.Load(tdir)); using var tjd = System.Text.Json.JsonDocument.Parse(tjs); var tr0 = tjd.RootElement;
        CHK(tr0.GetProperty("rows").GetInt32() == 4 && tr0.GetProperty("cols").GetProperty("V").GetArrayLength() == 4 && tr0.GetProperty("cols").GetProperty("phase")[3].GetString() == "Running, \"x\"" && tr0.GetProperty("cols").GetProperty("ins_kOhm")[3].ValueKind == System.Text.Json.JsonValueKind.Null
            && tr0.GetProperty("cells").GetProperty("n").GetInt32() == 3 && tr0.GetProperty("cells").GetProperty("last")[1].GetDouble() == 3300 && tr0.GetProperty("temps").GetProperty("names").GetArrayLength() == 1
            && tr0.GetProperty("events")[0].GetProperty("text").GetString() == "Running: có dấu , phẩy" && tr0.GetProperty("dcir")[0].GetProperty("PackMohm").GetDouble() == 240 && tr0.GetProperty("canLog").GetBoolean()
            && File.ReadAllText(Path.Combine(tdir, "can.csv")).Trim() == "5,100,0102",
            "telemetry: ghi tele/temps/cells/events/dcir/can vào thư mục lần chạy rồi đọc lại đúng cho console");
        CHK(TeleLog.Load(Path.Combine(tdir, "khong-co")) == null, "telemetry: lần chạy không có tele.csv -> console không hiện phần số đo mở rộng");
        try { Directory.Delete(tdir, true); } catch { }
    }

    // 50. A3: orchestrator NẠP RECIPE (0x0211+0x0202) TRƯỚC FileStart (0x0301)
    var a3g = new SafetyGuard(new MockEstop(true)); a3g.Arm();
    var a3do = new MockDigitalOut(); var a3pci = new Pci1734Do(a3do, a3g); var a3mw = new MockWriter();
    var a3cfg = new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, StepGuid = "VF3",
        Steps = { new TestStep { Name = "CC", Mode = StepMode.CC, Current = 52, Cutoffs = { new Cutoff { Type = CutoffType.Voltage, Value = 390 } } } },
        Limits = new PackLimits { PackV = new NumRange { Min = 187, Max = 473 }, ChargeCurrentA = 52 } };
    var a3orch = new StartOrchestrator(a3g, a3pci, a3do, new CanetPump(new MockCanPort(), a3g), new GuardedWriter(a3mw, a3g), a3cfg);
    var a3fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 2, PackVolt = 368 };
    for (int k = 0; k < 25 && a3orch.Phase is not (StartPhase.Started or StartPhase.Error); k++) a3orch.Advance(a3fb, 0);
    int iAdd = a3mw.Sent.FindIndex(x => x.Cmd == 0x0202); int iFs = a3mw.Sent.FindIndex(x => x.Cmd == 0x0301);
    int iAdv = a3mw.Sent.FindIndex(x => x.Cmd == 0x0211);
    CHK(a3orch.Phase == StartPhase.Started && a3mw.Count(0x0201) == 0 && a3mw.Count(0x0211) == 1 && a3mw.Count(0x0202) == 1 && a3mw.Count(0x0301) == 1
        && iAdv >= 0 && iAdd > iAdv && iFs > iAdd,
        "A3: chuỗi Start 0x0211 → 0x0202 → 0x0301, không gửi 0x0201");
    {   // cùng một GUID ở cả 3 lệnh
        string G40(byte[] b) => System.Text.Encoding.ASCII.GetString(b, 0, 40).TrimEnd('\0');
        CHK(G40(a3mw.Sent[iAdv].Payload) == "VF3" && G40(a3mw.Sent[iAdd].Payload) == "VF3" && G40(a3mw.Sent[iFs].Payload) == "VF3", "A3: 0x0211/0x0202/0x0301 dùng CÙNG GUID");
    }

    // 50b. 0x0211 bố cục byte (số GIẢ, không phải số pack thật)
    {
        var adv = new AdvStepInfo { Guid = "G", VoltLower = 100, VoltUpper = 200, CurLower = -10, CurUpper = 10, PowLower = -1000, PowUpper = 1000,
            ProtectAction = 1, RecordMs = 1000, Dbc = { (1, "0123456789ABCDEF0123456789ABCDEF") } };
        var ab = SxWrite.SetAdvStepInfo(adv);
        int T(int i) => BitConverter.ToInt32(ab, 41 + 14 * i); double V(int i) => BitConverter.ToDouble(ab, 41 + 14 * i + 6);
        CHK(ab.Length == 40 + 1 + 7 * 14 + 1 + 9 + 1 + (1 + 4 + 42) && ab[0] == (byte)'G' && ab[40] == 7
            && T(0) == 2 && ab[45] == 1 && ab[46] == 2 && V(0) == 100 && T(1) == 1 && ab[60] == 1 && V(1) == 200
            && T(2) == 4 && V(2) == -10 && T(3) == 3 && V(3) == 10 && T(4) == 8 && V(4) == -1000 && T(5) == 7 && V(5) == 1000
            && T(6) == 15 && ab[41 + 14 * 6 + 5] == 0 && V(6) == 1.0, "0x0211: 7 mục bảo vệ đúng thứ tự 2,1,4,3,8,7,15 + phép so + giá trị (197 B)");
        int r = 41 + 7 * 14;
        CHK(ab[r] == 1 && ab[r + 1] == 1 && BitConverter.ToDouble(ab, r + 2) == 1000 && ab[r + 10] == 1 && ab[r + 11] == 3
            && BitConverter.ToInt32(ab, r + 12) == 42 && ab[r + 16] == 1 && ab[r + 17] == 1 && ab[r + 18] == (byte)'0' && ab[r + 18 + 32] == 0,
            "0x0211: mục ghi (loại 1 = 1000 ms) + mục DBC (loại 3, 42 B: số DBC, sn, MD5[40])");
        var ab0 = SxWrite.SetAdvStepInfo(new AdvStepInfo { Guid = "G", RecordMs = null });
        CHK(ab0.Length == 40 + 1 + 14 + 1 + 1 && ab0[40] == 1 && BitConverter.ToInt32(ab0, 41) == 15, "0x0211: không có ngưỡng/DBC -> chỉ còn mục hành động bảo vệ");
        var af = AdvStepInfo.From(new PackLimits { PackV = new NumRange { Min = 100, Max = 200 }, ChargeCurrentA = 10, ProtCurrentA = 11, ProtPowerW = 500 }, new(), "G", "AB");
        CHK(af.VoltLower == 100 && af.VoltUpper == 200 && af.CurLower == -11 && af.CurUpper == 11 && af.PowLower == -500 && af.PowUpper == 500 && af.Dbc.Count == 1,
            "AdvStepInfo.From: ngưỡng lấy từ hồ sơ pack (ProtCurrentA ưu tiên hơn ChargeCurrentA)");
        // So TỪNG BYTE với file mẫu dựng từ quy trình thật (nằm NGOÀI git vì chứa ngưỡng pack). Đặt RB_GOLDEN_DIR để chạy.
        string? gdir = Environment.GetEnvironmentVariable("RB_GOLDEN_DIR");
        string gfile = gdir is null ? "" : Path.Combine(gdir, "golden-0211.hex");
        if (File.Exists(gfile))
        {
            var gb = new List<byte>();
            foreach (var line in File.ReadLines(gfile))
            {
                if (line.StartsWith('#')) continue; var gf = line.Split('|'); if (gf.Length < 3) continue;
                foreach (var h in gf[2].Split(' ', StringSplitOptions.RemoveEmptyEntries)) gb.Add(Convert.ToByte(h, 16));
            }
            var gd = gb.Skip(2).ToArray();   // bỏ 2 byte mã lệnh
            // đọc ngược file mẫu thành AdvStepInfo rồi dựng lại
            var ga = new AdvStepInfo { Guid = System.Text.Encoding.UTF8.GetString(gd, 0, 40).TrimEnd('\0'), RecordMs = null };
            int q = 41; bool okParse = true;
            for (int i = 0; i < gd[40]; i++)
            {
                int type = BitConverter.ToInt32(gd, q); double val = BitConverter.ToDouble(gd, q + 6); okParse &= gd[q + 4] == 1; q += 14;
                switch (type) { case 2: ga.VoltLower = val; break; case 1: ga.VoltUpper = val; break; case 4: ga.CurLower = val; break; case 3: ga.CurUpper = val; break;
                    case 8: ga.PowLower = val; break; case 7: ga.PowUpper = val; break; case 15: ga.ProtectAction = (int)val; break; default: okParse = false; break; }
            }
            int nr = gd[q++]; for (int i = 0; i < nr; i++) { if (gd[q] == 1) ga.RecordMs = BitConverter.ToDouble(gd, q + 1); else okParse = false; q += 9; }
            int na = gd[q++];
            for (int i = 0; i < na; i++)
            {
                byte at = gd[q]; int al = BitConverter.ToInt32(gd, q + 1); q += 5;
                if (at == 3) for (int k = 0; k < gd[q]; k++) ga.Dbc.Add((gd[q + 1 + 41 * k], System.Text.Encoding.ASCII.GetString(gd, q + 2 + 41 * k, 40).TrimEnd('\0')));
                else okParse = false;
                q += al;
            }
            CHK(okParse && q == gd.Length && SxWrite.SetAdvStepInfo(ga).AsSpan().SequenceEqual(gd), $"0x0211 khớp TỪNG BYTE file mẫu quy trình thật ({gd.Length} B)");
        }
        else Console.WriteLine("  (bỏ qua so 0x0211 với file mẫu: chưa đặt RB_GOLDEN_DIR)");
    }

    // 51. A4: HvRequested SET tín hiệu VCU HvReq=1 vào khung CAN đang bơm
    var a4dbc = Dbc.Parse("BO_ 512 VcuHv: 8 VCU\n SG_ HvReq : 0|8@1+ (1,0) [0|1] \"\" BMS\n");
    var a4g = new SafetyGuard(new MockEstop(true)); a4g.Arm();
    var a4can = new MockCanPort(); var a4pump = new CanetPump(a4can, a4g);
    var a4sim = new BmsSim(a4dbc, a4pump) { Vf3FrameGuard = false }; a4sim.Register(new[] { ("VcuHv", 10) });
    var a4do = new MockDigitalOut(); var a4pci = new Pci1734Do(a4do, a4g);
    var a4cfg = new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, HvReqSignals = { ("VcuHv", "HvReq", 1) } };
    var a4orch = new StartOrchestrator(a4g, a4pci, a4do, a4pump, new GuardedWriter(new MockWriter(), a4g), a4cfg, null, a4sim);
    var a4fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, InsulationKohm = 100, HvSts = 0, PackVolt = 368 };
    for (int k = 0; k < 25 && a4orch.Phase is not (StartPhase.HvOn or StartPhase.Error); k++) a4orch.Advance(a4fb, k * 10);
    a4orch.Advance(a4fb, 300);   // 1 nhịp bơm sau khi HvReq đã set
    CHK(a4orch.Phase == StartPhase.HvOn && a4can.Sent.Any(f => f.Id == 512 && f.Data.Length > 0 && f.Data[0] == 1),
        "A4: HvReq=1 set vào khung VCU (0x200) bơm qua CAN");

    // 52. B4: LiveFeedback bóc realtime THẬT (0x1004 online + 0x1001 áp) + giải mã BMS CAN (HVIL/Sys/HV)
    var lfb = new LiveFeedback(new MockInsulationMeter(100));
    lfb.UpdateRealtime(Frame(8, 1, 1, 1, new byte[] { 0x04, 0x10 }.Concat(BitConverter.GetBytes(3.65)).ToArray()), 1);
    CHK(lfb.BmsOnline, "B4: 0x1004 có cell (3.65) -> BmsOnline=true (thoát -1)");
    lfb.UpdateRealtime(Frame(8, 2, 1, 1, new byte[] { 0x04, 0x10 }.Concat(BitConverter.GetBytes(-1.0)).ToArray()), 1);
    CHK(!lfb.BmsOnline, "B4: 0x1004 cell=-1 -> BmsOnline=false (không pack)");
    var rt1001 = new byte[258]; rt1001[0] = 0x01; rt1001[1] = 0x10; rt1001[2] = 1;   // cmd 0x1001 + n=1
    BitConverter.GetBytes((short)1).CopyTo(rt1001, 4);                                 // Ch=1 @o+0
    BitConverter.GetBytes(368.0).CopyTo(rt1001, 50);                                   // V @o+46
    lfb.UpdateRealtime(Frame(8, 3, 1, 1, rt1001), 1);
    CHK(Math.Abs(lfb.PackVolt - 368) < 0.5, "B4: 0x1001 kênh 1 -> PackVolt=368V");
    var bdbc = Dbc.Parse("BO_ 533 BmsSt: 8 BMS\n SG_ Hvil : 0|2@1+ (1,0) [0|3] \"\" VCU\n SG_ Sys : 8|4@1+ (1,0) [0|15] \"\" VCU\n SG_ Hv : 16|4@1+ (1,0) [0|15] \"\" VCU\n");
    var bmap = new BmsFeedbackMap { HvilSignal = "Hvil", SysStsSignal = "Sys", HvStsSignal = "Hv", HvilOkValue = 0 };
    lfb.UpdateFromBms(bdbc, new (uint, byte[])[] { (533u, new byte[] { 0x00, 0x01, 0x02, 0, 0, 0, 0, 0 }) }, bmap);
    CHK(lfb.HvilOk && lfb.SysSts == 1 && lfb.HvSts == 2, "B4: giải mã BMS CAN -> HvilOk + SysSts=1 + HvSts=2");

    // 41. Report (A5) + 42 DbcDiff (B3) + 43 Anomaly (D5) + 44 Crc variants (B2)
    var arep = Report.Acceptance(new RunRecord { Id = "r1", Model = "VF3 CKD", Channel = 1 }, new PassFailResult { Pass = true, Reasons = { "đạt" } }, 10);
    CHK(arep.Contains("PASS") && arep.Contains("VF3 CKD"), "Report nghiệm thu PASS");
    var da = Dbc.Parse("BO_ 100 A: 8 X\nBO_ 200 B: 8 X\n SG_ s : 0|8@1+ (1,0) [0|1] \"\" X\n");
    var db = Dbc.Parse("BO_ 200 B: 8 X\nBO_ 300 C: 8 X\n");
    var (add, rem, chg) = DbcDiff.Compare(da, db);
    CHK(add.Any(x => x.Contains("C")) && rem.Any(x => x.Contains("A")) && chg.Any(x => x.Contains("B")), "DbcDiff thêm/mất/đổi");
    var samp = new List<SampleRecord> {
        new() { I = 52, Soc = 20, V = 350, T = 25 }, new() { I = 52, Soc = 20, V = 350, T = 25 }, new() { I = 52, Soc = 20, V = 350, T = 25 } };
    CHK(Anomaly.Check(samp).Any(x => x.Contains("SOC đứng")), "Anomaly SOC stall khi sạc");
    CHK(Crc8.J1850Xor(Encoding.ASCII.GetBytes("123456789")) == 0x4B && Crc8.J1850(Encoding.ASCII.GetBytes("123456789")) == 0xB4, "Crc8 J1850 + xorout vector");

    // 38. Watchdog + InterlockMatrix (E2)
    var wd = new Watchdog(1000, 0); wd.Feed(500);
    CHK(wd.Ok(1000) && !wd.Ok(2000), "Watchdog ok trong hạn, treo quá hạn");
    var mx = new InterlockMatrix(); mx.Set("door", true); mx.Set("temp", true);
    CHK(mx.Check().ok, "Interlock đủ -> ok");
    mx.Set("temp", false);
    CHK(!mx.Check().ok && mx.Check().failing.Contains("temp"), "Interlock thiếu -> chặn + nêu tên");
    var ig = new SafetyGuard(new MockEstop(true)); mx.AttachTo(ig);
    CHK(!ig.Arm(), "Interlock gắn guard -> Arm fail khi interlock hỏng");

    // 39. ChannelScheduler (E3)
    var sch = new ChannelScheduler(2);
    var schFlow = TestFlow.Parse("{\"steps\":[{\"name\":\"C\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Stop\"}]}]}");
    sch.Enqueue(schFlow, "VF3"); sch.Enqueue(schFlow, "VF3"); sch.Enqueue(schFlow, "VF3");
    long sct = 0;
    CHK(sch.Dispatch(sct) == 2 && sch.RunningCount == 2 && sch.QueueLen == 1, "Scheduler gán 2 kênh, 1 hàng đợi");
    double ssoc = 20; for (int k = 0; k < 100 && sch.Slots.First(s => s.Channel == 1).State == ChanState.Running; k++) { ssoc += 1; sct += 1000; sch.Tick(1, new StepMeas { Soc = ssoc }, sct); }
    CHK(sch.Slots.First(s => s.Channel == 1).State == ChanState.Done, "Scheduler kênh 1 -> Done");
    sch.Reset(1); CHK(sch.Dispatch(sct) == 1 && sch.QueueLen == 0, "Scheduler kênh rảnh nhận run từ queue");

    // 40. RecipeStore versioning + approve (E4)
    var rtmp = Path.Combine(Path.GetTempPath(), "rbrec-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var rs = new RecipeStore(rtmp); var rflow = TestFlow.Parse("{\"name\":\"r\",\"steps\":[]}");
        int rv1 = rs.Save("r", rflow, "op"), rv2 = rs.Save("r", rflow, "op");
        CHK(rv1 == 1 && rv2 == 2 && rs.Versions("r").Count == 2, "Recipe versioning tăng dần");
        CHK(rs.LatestApproved("r") == null, "Recipe chưa duyệt -> không có approved");
        rs.Approve("r", 1);
        CHK(rs.LatestApproved("r")?.Meta.Version == 1 && rs.LatestApproved("r")!.Meta.Approved, "Recipe approve -> LatestApproved");
    }
    finally { try { Directory.Delete(rtmp, true); } catch { } }

    // 36. HisStats (D3) đếm + yield
    var sstmp = Path.Combine(Path.GetTempPath(), "rbstat-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var shs = new FileHisStore(sstmp);
        shs.EndRun(shs.StartRun(new RunRecord { Model = "VF3 CKD" }), "Pass", "");
        shs.EndRun(shs.StartRun(new RunRecord { Model = "VF3 CKD" }), "Fail", "");
        shs.EndRun(shs.StartRun(new RunRecord { Model = "VF3 CKD" }), "Aborted", "");
        var st = HisAnalyze.Compute(shs);
        CHK(st.Total == 3 && st.Pass == 1 && st.Fail == 1 && st.Aborted == 1 && Math.Abs(st.PassRatePct - 33.33) < 0.1, "HisStats đếm+yield");
    }
    finally { try { Directory.Delete(sstmp, true); } catch { } }

    // 37. AlertManager (D4)
    var am = new AlertManager(); var got = new List<Alert>(); am.AddSink(got.Add);
    am.Raise(AlertLevel.Critical, "ch1", "E52");
    CHK(got.Count == 1 && got[0].Level == AlertLevel.Critical && am.Recent.Count == 1, "AlertManager raise->sink");
    int acnt = 0; var am2 = new AlertManager(); am2.AddSink(a => { if (a.Level >= AlertLevel.Warn) acnt++; });
    am2.Raise(AlertLevel.Info, "x", "i"); am2.Raise(AlertLevel.Warn, "x", "w");
    CHK(acnt == 1, "AlertManager sink lọc mức");

    // 33. RigSelfTest (A1)
    var rst = RigSelfTest.Run(new MockEstop(true), new MockDigitalOut(), new MockCanPort(), new SafetyGuard(new MockEstop(true)));
    CHK(rst.Count == 4 && RigSelfTest.AllOk(rst), "RigSelfTest mock tất cả OK");
    CHK(!RigSelfTest.AllOk(RigSelfTest.Run(dout: new MockDigitalOut(8))), "RigSelfTest DO<32 -> FAIL");

    // 34. Calibration (A3)
    var cal = new CalibrationSet(); cal.Set("ch1.V", 1.01, -0.5);
    CHK(Math.Abs(cal.Apply("ch1.V", 100) - (100 * 1.01 - 0.5)) < 1e-9, "Calibration gain+offset");
    CHK(cal.Apply("ch2.V", 100) == 100, "Calibration khoá chưa có -> raw");

    // 35. TraceStore (A4) ghi + phát lại
    var ttmp = Path.Combine(Path.GetTempPath(), "rbtr-" + Guid.NewGuid().ToString("N")[..8] + ".csv");
    try
    {
        TraceStore.Record(ttmp, 0, new byte[] { 1, 2, 3 }); TraceStore.Record(ttmp, 100, new byte[] { 4, 5 });
        var rep = TraceStore.Replay(ttmp).ToList();
        CHK(rep.Count == 2 && rep[0].t == 0 && rep[0].data.Length == 3 && rep[1].data[0] == 4, "TraceStore ghi+phát lại");
    }
    finally { try { File.Delete(ttmp); } catch { } }

    // 54. Dừng êm CÓ TRÌNH TỰ (scheme VF3 bước 12–15): HV tắt -> KL15 mở (giữ BMS+) -> Sys_STS=6 -> cắt BMS+
    {
        var qe = new MockEstop(true); var qg = new SafetyGuard(qe); qg.Arm();
        var qdo = new MockDigitalOut(); var qwr = new MockWriter(); var qcr = new MockCrashSignal();
        var qo = new StartOrchestrator(qg, new Pci1734Do(qdo, qg), qdo, new CanetPump(new MockCanPort(), qg), new GuardedWriter(qwr, qg),
            new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, StopStepTimeoutMs = 5000 }, qcr);
        var qfb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
        for (int k = 0; k < 20 && qo.Phase != StartPhase.Running; k++) qo.Advance(qfb, 0);
        qo.BeginStop(1000);
        CHK(qo.Phase == StartPhase.StopHvOff && qwr.Count((ushort)SxCmd.Stop) == 1 && qdo.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)), "BeginStop: phát 0x0302, KL15 còn giữ khi chờ HV tắt");
        qo.Advance(qfb, 1500);
        CHK(qo.Phase == StartPhase.StopHvOff, "StopHvOff: HV còn ON -> chờ");
        qfb.HvSts = 0; qo.Advance(qfb, 2000);
        CHK(qo.Phase == StartPhase.StopKl15Off && !qdo.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)) && qdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && qcr.IsOn,
            "HV tắt -> KL15 mở, BMS+ và crash còn giữ");
        qfb.SysSts = 6; qo.Advance(qfb, 2500);
        CHK(qo.Phase == StartPhase.Stopped && !qdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && !qcr.IsOn, "Sys_STS=6 -> cắt BMS+ + tắt crash, Stopped");
        {   // VinFast yc #13: sau khi mở KL15 phải GIỮ BMS+ ít nhất Kl15OffHoldMs, kể cả khi BMS đã báo ngủ sớm
            var he = new MockEstop(true); var hg = new SafetyGuard(he); hg.Arm(); var hdo = new MockDigitalOut(); var hwr = new MockWriter(); var hcr = new MockCrashSignal();
            var ho = new StartOrchestrator(hg, new Pci1734Do(hdo, hg), hdo, new CanetPump(new MockCanPort(), hg), new GuardedWriter(hwr, hg),
                new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, StopStepTimeoutMs = 5000, Kl15OffHoldMs = 12000 }, hcr);
            var hfb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
            for (int k = 0; k < 20 && ho.Phase != StartPhase.Running; k++) ho.Advance(hfb, 0);
            ho.BeginStop(1000); hfb.HvSts = 0; ho.Advance(hfb, 2000);
            CHK(ho.Phase == StartPhase.StopKl15Off && !hdo.GetBit(Pci1734Do.BitOf(1, ChLine.Kl15)), "giữ BMS+: HV tắt -> KL15 mở tại t=2000");
            hfb.SysSts = 6; ho.Advance(hfb, 3000); ho.Advance(hfb, 13900);
            CHK(ho.Phase == StartPhase.StopKl15Off && hdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)), "giữ BMS+: BMS đã ngủ nhưng chưa đủ 12 s sau KL15 -> BMS+ còn giữ");
            ho.Advance(hfb, 14000);
            CHK(ho.Phase == StartPhase.Stopped && !hdo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)), "giữ BMS+: đủ 12 s sau KL15 -> cắt BMS+, Stopped");
        }
        // BMS không bao giờ báo ngủ: quá hạn vẫn cắt hết
        var q2do = new MockDigitalOut(); var q2 = new StartOrchestrator(qg, new Pci1734Do(q2do, qg), q2do, new CanetPump(new MockCanPort(), qg), new GuardedWriter(new MockWriter(), qg),
            new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0, StopStepTimeoutMs = 5000 });
        var q2fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
        for (int k = 0; k < 20 && q2.Phase != StartPhase.Running; k++) q2.Advance(q2fb, 0);
        q2.BeginStop(0); q2.Advance(q2fb, 6000); q2.Advance(q2fb, 12000);
        CHK(q2.Phase == StartPhase.Stopped && !q2do.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)) && q2.Note.Contains("KHÔNG"), "Dừng êm quá hạn -> vẫn cắt hết, ghi rõ BMS không báo ngủ");
        // E-STOP giữa lúc dừng êm -> Abort ngay
        var q3do = new MockDigitalOut(); var q3 = new StartOrchestrator(qg, new Pci1734Do(q3do, qg), q3do, new CanetPump(new MockCanPort(), qg), new GuardedWriter(new MockWriter(), qg),
            new StartConfig { Channel = 1, BmsPowerSettleMs = 0, R1PulseMs = 0 });
        for (int k = 0; k < 20 && q3.Phase != StartPhase.Running; k++) q3.Advance(q2fb, 0);
        q3.BeginStop(0); qe.EstopOk = false; q3.Advance(q2fb, 100);
        CHK(q3.Phase == StartPhase.Aborted && !q3do.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower)), "E-STOP khi đang dừng êm -> ABORT cắt hết");
    }

    // 53. Console hợp nhất: route + chạy mô phỏng tới PASS + lịch sử
    var cdir = Path.Combine(Path.GetTempPath(), "rbcon-" + Guid.NewGuid().ToString("N")[..8]);
    try
    {
        var rbCon = new RbConsole(cdir);
        CHK(rbCon.Handle("GET", "/", null, "").body.Contains("RB Pack Tester"), "Console: trang chính");
        CHK(rbCon.Handle("GET", "/api/status", null, "").status == 200, "Console: /api/status");
        CHK(rbCon.Handle("GET", "/api/nope", null, "").status == 404, "Console: route lạ -> 404");
        var conCh = new SimChannel { Ch = 1 };
        rbCon.SimRun(conCh, RbConsole.DefaultFlow(), "VF3 CKD", "SELFTEST", CancellationToken.None, tickDelayMs: 0).GetAwaiter().GetResult();
        CHK(conCh.Status == "Pass" && conCh.Soc >= 31, "Console: mô phỏng flow mặc định -> Pass, SOC>=31");
        CHK(rbCon.Handle("GET", "/api/runs", null, "").body.Contains("SELFTEST"), "Console: run có trong lịch sử");
        var conRd = rbCon.Handle("GET", "/api/run", "?id=" + conCh.RunId, "");
        CHK(conRd.status == 200 && conRd.body.Contains("\"points\""), "Console: chi tiết run có điểm đồ thị");
        var conSv = rbCon.Handle("POST", "/api/flow", "?name=t1", "{\"name\":\"t1\",\"steps\":[{\"name\":\"R\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":10,\"action\":\"Stop\"}]}]}");
        CHK(conSv.status == 200 && rbCon.Handle("GET", "/api/flows", null, "").body.Contains("t1"), "Console: lưu + liệt kê flow");
        CHK(rbCon.Handle("GET", "/api/run.csv", "?id=" + conCh.RunId, "").ctype.StartsWith("text/csv"), "Console: tải CSV của run");
        CHK(conRd.body.Contains("\"kpi\"") && conRd.body.Contains("\"steps\""), "Console: chi tiết run có KPI + tóm tắt bước");
        // Cài đặt + model + báo cáo theo mã sản xuất
        CHK(rbCon.Handle("POST", "/api/settings", null, "{\"Customer\":{\"Name\":\"KH thử\"},\"Vendor\":{\"Name\":\"NCC thử\"},\"Station\":\"ST-1\"}").status == 200
            && rbCon.Handle("GET", "/api/settings", null, "").body.Contains("KH th"), "Console: lưu + đọc cài đặt");
        CHK(rbCon.Handle("POST", "/api/models", null, "{\"name\":\"M-A\",\"pnPattern\":\"PN1*\",\"flow\":\"t1\"}").status == 200
            && rbCon.Handle("POST", "/api/models", null, "{\"name\":\"M-B\",\"flow\":\"khong-co\"}").status == 404
            && rbCon.Handle("GET", "/api/models", null, "").body.Contains("M-A"), "Console: lưu model, từ chối quy trình không tồn tại");
        CHK(rbCon.Handle("GET", "/api/report", "?barcode=khong-co-ma-nay", "").body.Contains("\"runs\":[]") && rbCon.Handle("GET", "/api/report", "", "").status == 400, "Console: báo cáo theo mã sản xuất (rỗng / thiếu mã)");
        CHK(rbCon.Handle("GET", "/api/models", null, "").body.Contains("\"Approval\":\"none\"") && rbCon.Handle("POST", "/api/models/approve", "?name=M-A", "").status == 200
            && rbCon.Handle("GET", "/api/models", null, "").body.Contains("\"Approval\":\"approved\""), "Console: duyệt quy trình của model");
        {   // Start với quy trình có sạc/xả trên console -> chuỗi có pack ở tiến trình riêng
            rbCon.Handle("POST", "/api/flow", "?name=c1", "{\"name\":\"c1\",\"steps\":[{\"name\":\"C\",\"mode\":\"CC\",\"current\":5,\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":10,\"action\":\"Stop\"}]}]}");
            rbCon.Handle("POST", "/api/models", null, "{\"name\":\"M-C\",\"pnPattern\":\"PNC*\",\"flow\":\"c1\"}");
            string pk_c1 = Path.Combine(cdir, "flows", "c1.json"), pk_t1 = Path.Combine(cdir, "flows", "t1.json"); List<string>? pk_got = null; bool pk_busy = false; Action<int>? pk_exit = null;
            rbCon.PackLauncher = (ar, lg, ex) => { pk_got = ar; pk_exit = ex; return (true, "giả"); }; rbCon.PackBusy = () => pk_busy;
            int pk_St(RbConsole.PackModel? m, string fl, string fp, string bc, int ch = 1, bool pause = false) => rbCon.PackStart(ch, fl, fp, m, bc, pause, "st")?.status ?? -1;
            string pk_Bd(RbConsole.PackModel? m, string bc) => rbCon.PackStart(1, "c1", pk_c1, m, bc, false, "st")?.body ?? "";
            CHK(rbCon.PackStart(1, "t1", pk_t1, rbCon.FindModel("M-A"), "PN1-1", false, "st") == null, "Start có pack: quy trình chỉ có bước nghỉ -> đi đường cũ");
            CHK(pk_Bd(null, "X").Contains("pack_need_model") && pk_Bd(rbCon.FindModel("M-C"), "PNC-1").Contains("not_approved") && pk_got == null, "Start có pack: thiếu model / model chưa duyệt -> từ chối");
            rbCon.Handle("POST", "/api/models/approve", "?name=M-C", "");
            CHK(pk_Bd(rbCon.FindModel("M-C"), "").Contains("need_barcode") && pk_Bd(rbCon.FindModel("M-C"), "PNC-1").Contains("pack_not_configured") && pk_got == null, "Start có pack: thiếu mã sản xuất / model chưa cấu hình chạy có pack -> từ chối");
            var pk_sj = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(Path.Combine(cdir, "settings.json")))!.AsObject();
            pk_sj["PackRun"] = new System.Text.Json.Nodes.JsonObject { ["M-C"] = "--cells 112 --profile \"C:/a b/p.json\"" }; File.WriteAllText(Path.Combine(cdir, "settings.json"), pk_sj.ToJsonString());
            CHK(pk_Bd(rbCon.FindModel("M-C"), "PNC-1").Contains("pack_not_configured") == false && pk_got == null == false, "Start có pack: đủ điều kiện -> khởi động");
            CHK(pk_got != null && pk_got.SequenceEqual(new[] { "--rig-charge", "1", "--stage", "charge", "--flow", pk_c1, "--model", "M-C", "--barcode", "PNC-1", "--his", cdir, "--his-id", pk_got[13], "--can-log", "--max-secs", "3600", "--cells", "112", "--profile", "C:/a b/p.json", "--go" }),
                "Start có pack: tham số chuỗi --rig-charge đúng (tham số riêng của model, đường dẫn có khoảng trắng, --go ở cuối)");
            pk_got = null; pk_busy = true; bool pk_bz = pk_Bd(rbCon.FindModel("M-C"), "PNC-1").Contains("rig_busy"); pk_busy = false;
            CHK(pk_bz && pk_St(rbCon.FindModel("M-C"), "c1", pk_c1, "PNC-1", ch: 2) == 409 && pk_St(rbCon.FindModel("M-C"), "c1", pk_c1, "PNC-1", pause: true) == 400 && pk_St(rbCon.FindModel("M-A"), "c1", pk_c1, "PN1-1") == 409 && pk_got == null,
                "Start có pack: đang có lần chạy khác / kênh chưa cho phép / tạm dừng sau Start / sai quy trình của model -> từ chối");
            rbCon.Handle("POST", "/api/settings", null, "{\"Station\":\"ST-2\"}");
            CHK(File.ReadAllText(Path.Combine(cdir, "settings.json")).Contains("PackRun") && pk_Bd(rbCon.FindModel("M-C"), "PNC-1").Contains("\"ok\":true"), "Start có pack: lưu Cài đặt từ giao diện không làm mất cấu hình chạy có pack");
            {   // lần chạy tạo sẵn trong Lịch sử: tiến trình con thoát mà chưa ghi kết quả -> Không đạt; đã ghi kết quả -> giữ nguyên
                var pk_l1 = rbCon.PackLaunch(1, pk_c1, rbCon.FindModel("M-C")!, "PNC-9", "st"); var pk_r0 = rbCon.His.GetRun(pk_l1.id);
                bool pk_run0 = pk_l1.ok && pk_r0 != null && pk_r0.Result == "running" && pk_r0.BarCode == "PNC-9" && pk_got!.Contains(pk_l1.id);
                pk_exit!(3); var pk_r1 = rbCon.His.GetRun(pk_l1.id);
                var pk_l2 = rbCon.PackLaunch(1, pk_c1, rbCon.FindModel("M-C")!, "PNC-10", "st"); rbCon.His.EndRun(pk_l2.id, "Pass", DateTime.Now.ToString("o")); pk_exit!(0);
                CHK(pk_run0 && pk_r1 != null && pk_r1.Result == "Fail" && pk_r1.Reasons.Contains("mã thoát 3") && rbCon.His.GetRun(pk_l2.id)!.Result == "Pass", "Start có pack: lần chạy tạo sẵn trong Lịch sử; tiến trình con chết sớm -> Không đạt kèm mã thoát");
                var rhx = RigHis.Open(cdir, 1, "charge", "M-C", "PNC-11", id: "20990101-000000-001"); CHK(rhx != null && rhx.Id == "20990101-000000-001" && rbCon.His.GetRun("20990101-000000-001") != null, "RigHis: --his-id ghi vào đúng mã lần chạy console tạo sẵn");
            }
            rbCon.PackLauncher = null; rbCon.PackBusy = null;
        }
        {
            var jm = new RbConsole.PackModel { SocEndMin = 28, SocEndMax = 33, PackVMax = 400, TempMax = 45 };
            {   // job WMS -> console: không ở chế độ tủ thật thì từ chối, không ghi lần chạy
                var wa = new WmsApi(rbCon.His, rbCon.WmsStart, rbCon.WmsStop); wa.BinMap["bin-19"] = 1; int before = rbCon.His.ListRuns().Count;
                var jr1 = wa.Handle("POST", "/jobs", "{\"job_id\":\"J-ST-1\",\"bin\":\"bin-19\",\"pack\":{\"sn\":\"S1\",\"pn\":\"P1\",\"model\":\"M\"}}", null);
                CHK(jr1.json.Contains("REJECTED_START") && jr1.json.Contains("live_off") && rbCon.His.ListRuns().Count == before && !rbCon.WmsStop(1), "Console: job WMS bị từ chối khi không nối tủ thật");
            }
            {   // nhiều mẫu mã sản xuất cho một model
                var pr = new PackRouter(new[] { ("M1", "AAA1*; AAA2*,BBB"), ("M2", "CCC*") }.SelectMany(x => RbConsole.PnList(x.Item2).Select(p => new PnRule { Pattern = p, Model = x.Item1 })));
                CHK(RbConsole.PnList(" A*; B ,C/D ").Length == 4 && pr.Resolve("AAA2-0001").model == "M1" && pr.Resolve("BBB").model == "M1" && pr.Resolve("CCC9").model == "M2" && !pr.Resolve("AAA3").ok && !pr.Resolve("BBB1").ok, "Console: một model nhiều mẫu mã sản xuất");
            }
            {   // bảng kiểm trước/trong/sau + điều kiện ngoài khoảng (VinFast 16/12/2026: yc 1, 2, 4, 6, 9, 10, 14) — số giả, không phải giới hạn pack
                var sk = SpecSet.Parse("{\"limits\":{\"soc\":{\"min\":10,\"max\":20},\"socAfter\":{\"min\":30},\"cellV\":{\"max\":5},\"tempC\":{\"max\":50},\"chargeCurrent\":{\"min\":9,\"max\":11},\"dischargeCurrent\":{\"max\":9},\"insulationMinKohm\":100},"
                    + "\"checkItems\":{\"before.cvmin\":{\"off\":true},\"after.soc\":{\"min\":40},\"during.tmax\":{\"stop\":true}},\"checks\":[{\"stage\":\"during\",\"name\":\"BDU\",\"signal\":\"X_Temp\",\"min\":10,\"max\":60,\"unit\":\"C\"},{\"stage\":\"sai\",\"signal\":\"Y\"}]}");
                CHK(sk.Single(x => x.Id == "after.soc").Min == 40 && sk.Single(x => x.Id == "before.soc").Max == 20 && !sk.Single(x => x.Id == "before.cvmin").On && sk.Count(x => x.Custom) == 1 && sk.Single(x => x.Id == "before.cvmax").Max == 5 && sk.Single(x => x.Id == "before.ins").Min == 100, "bảng kiểm: giới hạn riêng đè giới hạn chung, mục tắt, mục tự thêm, cellV dùng thay cellVBefore");
                Dictionary<string, double> sv = new() { ["@soc"] = 15, ["@ins"] = 0, ["@v"] = 350, ["T:CellVMax"] = 3.3, ["T:CellVMin"] = 3.2, ["T:CellTMax"] = 30, ["T:CellTMin"] = 29, ["N:X_Temp"] = 20 };
                double SG(string k) => sv.TryGetValue(k, out var x) ? x : double.NaN; string St(SpecRun r, string id) => r.Rows(true).Single(x => x.Id == id).Status;
                SpecRun Good() { var r = new SpecRun(sk) { InsKohm = 500 }; r.Snap("before", 1, SG); for (long m = 0; m <= 20000; m += 100) r.During(m, 1, m < 1000 ? 4 : m > 19500 ? 3 : 10, SG); sv["@soc"] = 45; r.Snap("after", 30, SG); sv["@soc"] = 15; return r; }
                var ck1 = Good(); CHK(ck1.Fails().Count == 0 && St(ck1, "before.ins") == "pass" && St(ck1, "during.ichg") == "pass" && St(ck1, "during.idis") == "skip" && St(ck1, "before.hvilhs") == "info" && St(ck1, "during.x1") == "pass", "bảng kiểm: lần chạy tốt đạt hết; bỏ đoạn dòng lên/xuống; cách điện lấy lúc đo đạt; mục xả không áp dụng khi chỉ sạc");
                var ck2 = new SpecRun(sk) { InsKohm = 500 }; sv["@soc"] = 25; ck2.Snap("before", 1, SG); sv["@soc"] = 15; sv.Remove("N:X_Temp"); for (long m = 0; m <= 20000; m += 100) ck2.During(m, 1, m == 9000 ? 12 : 10, SG); ck2.Snap("after", 30, SG); sv["N:X_Temp"] = 20;
                CHK(St(ck2, "before.soc") == "fail" && St(ck2, "during.ichg") == "fail" && St(ck2, "during.x1") == "nodata" && St(ck2, "after.soc") == "fail" && ck2.Fails().Count == 4 && !ck2.Fails().Any(x => x.Contains("25")) && new SpecRun(sk, false).Fails().Count == 0, "bảng kiểm: ngoài giới hạn hoặc không có số đo = NG, lý do không lộ giá trị; tắt xét thì không ảnh hưởng kết quả");
                var ck3 = new SpecRun(sk); sv["T:CellTMax"] = 55; CHK(ck3.During(0, 1, 10, SG) == null && ck3.During(1900, 1, 10, SG) == null && ck3.During(2000, 1, 10, SG) is { } gw && gw.Contains("Nhiệt độ"), "bảng kiểm: mục 'dừng khi NG' vượt liên tục 2 s -> dừng"); sv["T:CellTMax"] = 30;
                var gr = TestFlow.Parse("{\"steps\":[{\"name\":\"C\",\"mode\":\"CC\",\"current\":10,\"ranges\":[{\"signal\":\"Current\",\"min\":9,\"max\":11}],\"cutoffs\":[]}]}").Steps[0]; var ck4 = new SpecRun(sk); sv["@iabs"] = 3;
                CHK(ck4.CheckRanges(0, 1, gr, SG) == null && ck4.CheckRanges(4900, 1, gr, SG) == null && ck4.CheckRanges(5000, 1, gr, SG) == null && ck4.CheckRanges(8900, 1, gr, SG) == null && ck4.CheckRanges(9000, 1, gr, SG) is { } rw1 && rw1.Contains("FAIL"), "ngoài khoảng: bỏ 5 s đầu bước, liên tục 4 s thì FAIL và dừng");
                sv["@iabs"] = 10; var ck5 = new SpecRun(sk); ck5.CheckRanges(0, 1, gr, SG); CHK(ck5.CheckRanges(6000, 1, gr, SG) == null && ck5.CheckRanges(20000, 1, gr, SG) == null, "ngoài khoảng: trong khoảng thì không dừng"); sv.Remove("@iabs"); CHK(ck5.CheckRanges(21000, 1, gr, SG) == null && ck5.CheckRanges(25000, 1, gr, SG) != null, "ngoài khoảng: mất số đo liên tục cũng dừng");
                CHK(StepOpt.Problem(new TestFlow { Steps = { new TestStep { Mode = StepMode.CC, Ranges = new() { new RangeRule { Signal = "Current", Min = 5, Max = 1 } } } } }) != "" && RigCharge.RestOnlyProblem(new TestFlow { Steps = { new TestStep { Mode = StepMode.Rest, Ranges = new() { new RangeRule { Signal = "Soc", Max = 100 } }, Cutoffs = { new Cutoff { Type = CutoffType.Time, Value = 10, Action = CutoffAction.Stop } } } } }) != null, "ngoài khoảng: từ chối khoảng ngược; quy trình nghỉ có điều kiện này phải chạy có pack");
                var dsp = Dbc.Parse("BO_ 100 M1: 8 BMS\n SG_ X_Temp : 0|8@1+ (1,0) [0|255] \"C\" VCU\n SG_ X_RollCnt : 8|4@1+ (1,0) [0|15] \"\" VCU\nBO_ 101 M2: 8 VCU\n SG_ V_Req : 0|8@1+ (1,0) [0|1] \"\" BMS\n");
                CHK(SpecSet.BmsSignals(dsp).Select(x => x.name).SequenceEqual(new[] { "X_Temp" }) && SpecSet.MissingSignal(sk, new[] { gr }, dsp) == "" && SpecSet.MissingSignal(sk, Array.Empty<TestStep>(), new Dbc()) != "" && SpecSet.MissingSignal(new List<SpecItem>(), new[] { new TestStep { Ranges = new() { new RangeRule { Signal = "Khong_Co" } } } }, dsp).Contains("Khong_Co"), "bảng kiểm: chỉ nhận tín hiệu BMS có trong DBC, thiếu thì không chạy");
                {   // điều kiện của bước theo tín hiệu bất kỳ (giải pháp cấu hình R01, đợt 1) — số giả
                    Dictionary<string, double> rv = new() { ["N:X_Temp"] = 20, ["@stepS"] = 0, ["@soc"] = 15, ["@cvdiff"] = 5 }; double RG(string k) => rv.TryGetValue(k, out var x) ? x : double.NaN;
                    TestFlow RF(string rules, string cut = "{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":60,\"action\":\"Next\"}") => TestFlow.Parse("{\"steps\":[{\"name\":\"A\",\"mode\":\"CC\",\"current\":5,\"cutoffs\":[" + cut + "],\"rules\":[" + rules + "]},{\"name\":\"B\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":5,\"action\":\"Stop\"}]}]}");
                    string R1(string op, double v, string act, double hold = 2) => "{\"when\":[{\"signal\":\"X_Temp\",\"op\":\"" + op + "\",\"value\":" + v + ",\"value2\":40}],\"holdS\":" + hold + ",\"action\":\"" + act + "\",\"jumpTo\":2}";
                    var fa = RF(R1("Ge", 30, "Next")); var ea = new StepRuleEngine(fa.Steps); ea.Check(0, 1, RG); rv["N:X_Temp"] = 35;
                    CHK(ea.Check(4900, 1, RG) == null && ea.Check(5000, 1, RG) == null && ea.Check(6900, 1, RG) == null && ea.Check(7000, 1, RG) is { rule: { Action: RuleAction.Next } }, "điều kiện tín hiệu: bỏ 5 s đầu bước, giữ đủ thời gian mới tác động");
                    var eb = new StepRuleEngine(fa.Steps); eb.Check(0, 1, RG); eb.Check(6000, 1, RG); rv["N:X_Temp"] = 20; eb.Check(7000, 1, RG); rv["N:X_Temp"] = 35; CHK(eb.Check(8500, 1, RG) == null && eb.Check(10000, 1, RG) == null && eb.Check(10500, 1, RG) != null, "điều kiện tín hiệu: hết đạt giữa chừng thì đếm lại từ đầu");
                    var fand = RF("{\"when\":[{\"signal\":\"X_Temp\",\"op\":\"Ge\",\"value\":30},{\"signal\":\"CellVDiff\",\"op\":\"Ge\",\"value\":9}],\"action\":\"Fail\"}"); var ec = new StepRuleEngine(fand.Steps); ec.Check(0, 1, RG); bool one = ec.Check(6000, 1, RG) == null; rv["@cvdiff"] = 9; CHK(one && ec.Check(6100, 1, RG) is { rule: { Action: RuleAction.Fail } }, "điều kiện ghép VÀ: phải cùng đúng");
                    var en = new StepRuleEngine(RF(R1("Out", 10, "Ng") + "," + R1("Ge", 30, "Warn")).Steps); rv["N:X_Temp"] = 50; en.Check(0, 1, RG); en.Check(5000, 1, RG); bool go = en.Check(9000, 1, RG) == null && en.Check(12000, 1, RG) == null; CHK(go && en.Ng.Count == 1 && en.Notes.Count == 2 && new SpecRun(sk, false) { StepNg = en.Ng }.Fails().Count == 1, "ghi NG / cảnh báo: không dừng, ghi một lần; NG của bước luôn làm lần chạy không đạt");
                    var el = new StepRuleEngine(fa.Steps); el.Check(0, 1, RG); rv.Remove("N:X_Temp"); CHK(el.Check(5000, 1, RG) == null && el.Check(8900, 1, RG) == null && el.Check(9000, 1, RG) is { rule: null } lw && lw.why.Contains("mất tín hiệu"), "tín hiệu làm điều kiện mất liên tục 4 s -> dừng");
                    var esoc = new StepRuleEngine(RF("", "{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":30,\"action\":\"Next\"}").Steps); esoc.Check(0, 1, RG); bool sok = esoc.Check(20000, 1, RG) == null; rv["@soc"] = double.NaN; esoc.Check(21000, 1, RG); CHK(sok && esoc.Check(25000, 1, RG) is { rule: null }, "bước cắt theo SOC mà SOC ngừng phát -> dừng, không dùng số cũ"); rv["@soc"] = 15;
                    var tl9 = new BmsTelemetry(new RigProfile(), dsp); tl9.Clock = 1000; tl9.Feed(dsp.Messages.First(), new byte[] { 25, 0, 0, 0, 0, 0, 0, 0 }); var mt = new StepMeter(new RigFeedback(), tl9, new()); mt.Tick(2000, 1, null); double fresh = mt.Get("N:X_Temp"); mt.Tick(4100, 1, null); CHK(fresh == 25 && double.IsNaN(mt.Get("N:X_Temp")) && mt.Get("@stepS") == 2.1 && double.IsNaN(mt.Get("@cabV")), "số đo của bước: tín hiệu ngừng phát quá 3 s hoặc tủ không báo = không có số đo");
                    CHK(FlowCheck.RuleProblem(fa) == "" && FlowCheck.RuleProblem(RF(R1("In", 50, "Next"))) != "" && FlowCheck.RuleProblem(RF(R1("Ge", 1, "Next", 700))) != "" && FlowCheck.RuleProblem(RF("{\"when\":[],\"action\":\"Next\"}")) != "" && FlowCheck.RuleProblem(RF(R1("Ge", 1, "JumpTo").Replace("\"jumpTo\":2", "\"jumpTo\":7"))) != "", "kiểm lỗi điều kiện: khoảng ngược, giữ quá lâu, rỗng, nhảy sai bước đều bị từ chối");
                    CHK(FlowCheck.TimeProblem(fa) == "" && FlowCheck.TimeProblem(RF("", "{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":30,\"action\":\"Next\"}")) != "" && RigCharge.RestOnlyProblem(new TestFlow { Steps = { new TestStep { Mode = StepMode.Rest, Rules = fa.Steps[0].Rules, Cutoffs = fa.Steps[0].Cutoffs } } }) != "", "bước nào cũng phải có thời gian tối đa; quy trình có điều kiện tín hiệu không chạy kiểu không pack");
                    CHK(!System.Text.Json.JsonSerializer.Serialize(RF("").Steps[1]).Contains("Rules") && SpecSet.MissingSignal(new List<SpecItem>(), new[] { RF(R1("Ge", 1, "Next").Replace("X_Temp", "Khong")).Steps[0] }, dsp) != "" && SpecSet.MissingSignal(new List<SpecItem>(), fa.Steps, dsp) == "", "quy trình cũ lưu lại không thêm trường; tên tín hiệu không có trong DBC bị từ chối");
                }
                var stx = new RbConsole.StationSettings { DbcPath = "T.dbc" }; stx.PackRun["A"] = "--cells 1 --dbc P.dbc"; stx.PackRun["B"] = "--cells 1";
                CHK(RbConsole.EffDbc(new RbConsole.PackModel { Name = "A", Dbc = "M.dbc" }, stx) == ("M.dbc", "model") && RbConsole.EffDbc(new RbConsole.PackModel { Name = "A" }, stx) == ("P.dbc", "packrun") && RbConsole.EffDbc(new RbConsole.PackModel { Name = "B" }, stx) == ("T.dbc", "station"), "DBC: file của model thắng; file chung của trạm không đè model đã có file riêng");
                var ck6 = new SpecRun(sk); for (long m = 0; m <= 3000; m += 100) ck6.During(m, 1, -8, SG); for (long m = 3100; m <= 20000; m += 100) ck6.During(m, 2, 10, SG); CHK(St(ck6, "during.idis") == "skip" && St(ck6, "during.ichg") == "pass", "bảng kiểm: đoạn xả quá ngắn = không áp dụng, không phải NG");
                string xd = Path.Combine(Path.GetTempPath(), "rb-export-" + Guid.NewGuid().ToString("N")); var xh = new FileHisStore(Path.Combine(xd, "his"));
                foreach (var (b, day, rs) in new[] { ("P1", "2026-12-15", "Pass"), ("P2", "2026-12-16", "Fail"), ("P3", "2026-12-17", "Pass") }) { string xi = xh.StartRun(new RunRecord { BarCode = b, Model = "M", Channel = 2, StartIso = day + "T11:54:05.0000000", Source = "live" }); xh.AddSample(xi, new SampleRecord { TimeIso = day, StepName = "Running", V = 350, Soc = 31 }); xh.EndRun(xi, rs, day + "T12:00:00"); }
                var xp = new FileHisStore(Path.Combine(xd, "his2")); var xid = new System.Collections.Concurrent.ConcurrentBag<string>(); System.Threading.Tasks.Parallel.For(0, 24, _ => xid.Add(xp.StartRun(new RunRecord { Model = "M" }))); CHK(xid.Distinct().Count() == 24, "Lịch sử: nhiều kênh bắt đầu cùng lúc không trùng mã lần chạy");
                var xc = new RbConsole(xd, requireAuth: false); string XE(string q) => xc.Handle("GET", "/api/runs/export", q, "").body;
                CHK(XE("?from=2026-12-15&to=2026-12-16&result=all").Split("\r\n").Length == 4 && XE("?from=2026-12-15&to=2026-12-16&result=pass").Contains("P1,31%,A9-2,261215_115405,PASS") && !XE("?result=fail").Contains("P1") && xc.Handle("GET", "/api/runs/export", "?from=2026-12-17&to=2026-12-15", "").status == 400, "xuất log tổng hợp: lọc theo ngày và PASS/FAIL, đúng 5 cột mẫu");
                File.WriteAllText(Path.Combine(xd, "p.json"), "{\"limits\":{\"soc\":{\"max\":20}},\"giu\":1}"); File.WriteAllText(Path.Combine(xd, "x.dbc"), "BO_ 100 M1: 8 BMS\n SG_ X_Temp : 0|8@1+ (1,0) [0|255] \"C\" VCU\n");
                File.WriteAllText(Path.Combine(xd, "models.json"), System.Text.Json.JsonSerializer.Serialize(new[] { new { Name = "M", Profile = Path.Combine(xd, "p.json"), Dbc = Path.Combine(xd, "x.dbc"), ApprovedBy = "ai", FlowHash = "AA" } }));
                var xs = xc.Handle("POST", "/api/models/checks", "?name=M", "{\"judge\":false,\"items\":[{\"id\":\"before.soc\",\"max\":18}],\"checks\":[{\"stage\":\"before\",\"name\":\"B\",\"signal\":\"X_Temp\",\"min\":1,\"max\":9}]}"); var xl = SpecSet.Load(Path.Combine(xd, "p.json")); string xm = File.ReadAllText(Path.Combine(xd, "models.json"));
                CHK(xs.status == 200 && xl.Single(x => x.Id == "before.soc").Max == 18 && xl.Any(x => x.Custom && x.Signal == "X_Temp") && File.ReadAllText(Path.Combine(xd, "p.json")).Contains("giu") && !xm.Contains("\"AA\"") && xm.Contains("\"SpecJudge\": false") && xc.Handle("POST", "/api/models/checks", "?name=M", "{\"checks\":[{\"stage\":\"before\",\"signal\":\"Khong\"}]}").status == 400
                    && xc.Handle("POST", "/api/models/dbc", "?name=M", "{\"path\":\"" + xd.Replace('\\', '/') + "/khong-co.dbc\"}").status == 400, "bảng kiểm trên giao diện: lưu vào hồ sơ, giữ khoá khác, bỏ duyệt; từ chối tín hiệu/DBC không có");
                try { Directory.Delete(xd, true); } catch { }
            }
            {   // lần chạy hv/charge bằng dòng lệnh ghi vào Lịch sử console
                string rd = Path.Combine(Path.GetTempPath(), "rb-righis-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(rd);
                File.WriteAllText(Path.Combine(rd, "models.json"), "[{\"Name\":\"M1\",\"PnPattern\":\"PNA*; PNB*\",\"SocEndMin\":29,\"SocEndMax\":33,\"PackVMax\":400},{\"Name\":\"MT\",\"TempMax\":35}]");
                var h1 = RigHis.Open(rd, 1, "charge", "M1", "PN1")!; h1.Sample("Running", 350, 5, 28); h1.Sample("Running", 352, 5, 31); var e1 = h1.End(true, false, "");
                var h2 = RigHis.Open(rd, 1, "charge", "M1", "PN2")!; h2.Sample("Running", 350, 5, 20); var e2 = h2.End(false, false, "BMS im");
                var hpre = RigHis.Open(rd, 1, "hv", "", "PN4")!; hpre.Sample("RelaysOpen", -1, double.NaN, -1); hpre.Sample("Insulation", 361, 0, 28.5); hpre.End(true, false, "");
                var hpre_s = File.ReadAllLines(Path.Combine(hpre.Dir, "samples.csv"));
                CHK(hpre_s.Length == 2 && hpre_s[1].Contains("Insulation") && hpre_s[1].Contains(",361,"), "RigHis: mẫu trước khi BMS lên tiếng (V −1, chưa có SOC) không được ghi vào phiếu");
                var h3 = RigHis.Open(rd, 1, "charge", "KHONG-CO", "PN3")!; h3.Sample("Running", 350, 5, 31); var e3 = h3.End(true, false, "");
                var h4 = RigHis.Open(rd, 1, "hv", "M1", "PN4")!; var e4 = h4.End(true, true, "");
                var h5 = RigHis.Open(rd, 1, "charge", "MT", "PN5")!; h5.Sample("WaitHv", 0, 0, 0, 40); h5.Sample("Running", 350, 5, 31, 30); var e5 = h5.End(true, false, "");
                var h6 = RigHis.Open(rd, 1, "charge", "MT", "PN6")!; h6.Sample("Running", 350, 5, 31, 36); var e6 = h6.End(true, false, "");
                var h7 = RigHis.Open(rd, 1, "charge", "MT", "PN7")!; h7.Sample("Running", 350, 5, 31); var e7 = h7.End(true, false, "");
                CHK(e5.result == "Pass" && e6.result == "Fail" && e7.result == "Fail" && e7.reasons.Contains("nhiệt") && RigHis.ModelOf(rd, "PNB-001") == "M1" && RigHis.ModelOf(rd, "XXX") == "", "RigHis: xét nhiệt độ BMS + tự nhận model theo mã sản xuất");
                var runs = new FileHisStore(Path.Combine(rd, "his")).ListRuns();
                CHK(e1.result == "Pass" && e2.result == "Fail" && e2.reasons.Contains("BMS im") && e3.result == "Fail" && e4.result == "Stopped" && RigHis.Open(null, 1, "hv", "", "") == null
                    && runs.Count == 8 && runs.All(r => r.Source == "live" && r.EndIso != "") && runs.Any(r => r.BarCode == "PN1" && r.Result == "Pass" && r.Flow == "rig-charge"), "RigHis: lần chạy hv/charge ghi vào Lịch sử console + xét tiêu chí model");
                try { Directory.Delete(rd, true); } catch { }
            }
            CHK(RbConsole.Judge(jm, true, false, true, 30, 340, 350, 30).result == "Pass" && RbConsole.Judge(jm, true, false, true, 25, 340, 350, 30).result == "Fail"
                && RbConsole.Judge(jm, true, false, false, 0, 340, 350, 30).result == "Fail" && RbConsole.Judge(jm, true, false, true, 30, 340, 401, 30).result == "Fail"
                && RbConsole.Judge(null, true, true, true, 30, 0, 0, 0).result == "Fail" && RbConsole.Judge(null, true, false, false, 0, 0, 0, 0).result == "Pass", "Console: Đạt/Không đạt theo tiêu chí model");
        }
        CHK(rbCon.Handle("POST", "/api/backup", null, "").body.Contains("rb-backup-"), "Console: sao lưu dữ liệu");
        CHK(rbCon.Handle("POST", "/api/models/delete", "?name=M-A", "").status == 200 && rbCon.Handle("POST", "/api/models/delete", "?name=M-A", "").status == 404, "Console: xoá model");
        CHK(rbCon.Handle("POST", "/api/flow/delete", "?name=t1", "").status == 200 && !rbCon.Handle("GET", "/api/flows", null, "").body.Contains("t1"), "Console: xoá flow");
        CHK(rbCon.Handle("GET", "/api/devices", null, "").body.Contains("unchecked"), "Console: GET /api/devices KHÔNG tự dò thiết bị");
        CHK(rbCon.Handle("GET", "/api/status", null, "").body.Contains("NoteEn"), "Console: bảng trạng thái có bản EN");

        // 55. Console có đăng nhập: tạo admin lần đầu, phân quyền 3 vai trò, khoá khi sai nhiều lần (mật khẩu = giá trị test ngẫu nhiên)
        var ac = new RbConsole(Path.Combine(cdir, "auth"), requireAuth: true);
        string pA = "a-" + Guid.NewGuid().ToString("N"), pV = "v-" + Guid.NewGuid().ToString("N"), pO = "o-" + Guid.NewGuid().ToString("N");
        string TokOf(string body) => System.Text.Json.JsonDocument.Parse(body).RootElement.TryGetProperty("token", out var tk) ? tk.GetString() ?? "" : "";
        string Jb(object o) => System.Text.Json.JsonSerializer.Serialize(o);
        CHK(ac.Handle("GET", "/api/channels", null, "").status == 401, "Auth: chưa đăng nhập -> 401");
        CHK(ac.Handle("GET", "/api/me", null, "").body.Contains("\"setup\":true"), "Auth: chưa có user -> báo cần setup");
        CHK(ac.Handle("POST", "/api/setup", null, Jb(new { user = "admin", pass = "short" })).status == 400, "Auth: setup từ chối mật khẩu < 8 ký tự");
        var tA = TokOf(ac.Handle("POST", "/api/setup", null, Jb(new { user = "admin", pass = pA })).body);
        CHK(tA != "" && ac.Handle("GET", "/api/channels", null, "", tA).status == 200, "Auth: setup tạo admin + token dùng được");
        CHK(ac.Handle("POST", "/api/setup", null, Jb(new { user = "x", pass = pA })).status == 409, "Auth: setup lần 2 bị từ chối");
        CHK(!File.ReadAllText(Path.Combine(cdir, "auth", "users.json")).Contains(pA), "Auth: users.json không chứa mật khẩu rõ");
        CHK(ac.Handle("POST", "/api/users", null, Jb(new { user = "xem", role = "Viewer", pass = pV }), tA).status == 200
            && ac.Handle("POST", "/api/users", null, Jb(new { user = "vh", role = "Operator", pass = pO }), tA).status == 200, "Auth: admin thêm Viewer + Operator");
        var tV = TokOf(ac.Handle("POST", "/api/login", null, Jb(new { user = "xem", pass = pV })).body);
        var tO = TokOf(ac.Handle("POST", "/api/login", null, Jb(new { user = "vh", pass = pO })).body);
        CHK(ac.Handle("GET", "/api/runs", null, "", tV).status == 200 && ac.Handle("POST", "/api/sim/start", null, "{\"channel\":1}", tV).status == 403, "Auth: Viewer xem được, KHÔNG chạy được");
        CHK(ac.Handle("POST", "/api/sim/start", null, "{\"channel\":1}", tO).status == 200 && ac.Handle("POST", "/api/sim/stop", null, "{\"channel\":1}", tO).status == 200, "Auth: Operator chạy/dừng mô phỏng");
        CHK(ac.Handle("GET", "/api/users", null, "", tO).status == 403 && ac.Handle("GET", "/api/audit", null, "", tO).status == 403, "Auth: Operator KHÔNG xem người dùng/nhật ký");
        CHK(ac.Handle("POST", "/api/users/delete", null, Jb(new { user = "admin" }), tA).status == 409, "Auth: không tự xoá / không xoá admin cuối");
        CHK(ac.Handle("POST", "/api/users", null, Jb(new { user = "admin", role = "Viewer", pass = "" }), tA).status == 409, "Auth: không hạ quyền admin cuối");
        var auditBody = ac.Handle("GET", "/api/audit", null, "", tA).body;
        CHK(auditBody.Contains("sim-start") && auditBody.Contains("user-add") && !auditBody.Contains(pO), "Auth: nhật ký ghi thao tác, không ghi mật khẩu");
        CHK(ac.Handle("POST", "/api/users/delete", null, Jb(new { user = "xem" }), tA).status == 200 && ac.Handle("GET", "/api/runs", null, "", tV).status == 401, "Auth: xoá user -> token của user đó hết hiệu lực");
        CHK(ac.Handle("POST", "/api/logout", null, "", tO).status == 200 && ac.Handle("GET", "/api/runs", null, "", tO).status == 401, "Auth: đăng xuất -> token hết hiệu lực");
        int badSt = 0; for (int k = 0; k < 6; k++) badSt = ac.Handle("POST", "/api/login", null, Jb(new { user = "vh", pass = "sai-" + k })).status;
        CHK(badSt == 429 && ac.Handle("POST", "/api/login", null, Jb(new { user = "vh", pass = pO })).status == 429, "Auth: sai 5 lần -> khoá tạm (kể cả mật khẩu đúng)");
    }
    finally { try { Directory.Delete(cdir, true); } catch { } }

    Console.WriteLine(fails == 0 ? "== PASS ==" : $"== {fails} FAIL ==");
    return fails == 0 ? 0 : 1;
}

static string Ascii(byte[] b)
{
    var sb = new StringBuilder(); var run = new StringBuilder();
    void flush() { if (run.Length >= 4) { sb.Append(run); sb.Append(' '); } run.Clear(); }
    foreach (var c in b) { if (c >= 0x20 && c < 0x7F) run.Append((char)c); else flush(); }
    flush(); return sb.ToString().Trim();
}
static string Hex(byte[] b, int max = 48)
    => string.Join(" ", b.Take(max).Select(x => x.ToString("X2"))) + (b.Length > max ? $" …(+{b.Length - max})" : "");

static async Task<int> Monitor(string ip, int secs)
{
    Console.WriteLine($"[monitor CHỈ ĐỌC] tủ {ip}  (an toàn: không gửi lệnh ghi)");
    // 1) Đọc version qua DevGdb 10004
    using (var gdb = new SxTcp())
    {
        if (!gdb.Connect(ip, 10004))
            Console.WriteLine("  10004: KHÔNG kết nối (tủ/đường link?).");
        else
        {
            var body = gdb.Read(SxCmd.GdbVersion);
            if (body is null) Console.WriteLine("  0x3020: không có đáp (timeout).");
            else { Console.WriteLine($"  0x3020 version ({body.Length}B): {Hex(body)}");
                   var s = Ascii(body); if (s.Length > 0) Console.WriteLine($"    chuỗi: {s}"); }
            // Cửa sổ áp/dòng/công suất từng kênh (0x3014)
            var cw = gdb.ReadIds(SxCmd.GdbChannelWin);
            if (cw != null)
            {
                var wins = SxGdb.DecodeChannelWindow(SxGdb.PayloadFromBody(cw));
                if (wins.Count > 0) { Console.WriteLine("  0x3014 cửa sổ kênh:"); foreach (var w in wins) Console.WriteLine($"    {w}"); }
                else Console.WriteLine($"  0x3014 ({cw.Length}B): chưa bóc được (kiểm offset thật).");
            }
            // Module DC (0x3011) + AC (0x3013)
            var dc = gdb.ReadIds(SxCmd.GdbDcModule);
            if (dc == null) Console.WriteLine("  0x3011: không có đáp.");
            else if (SxGdb.DecodeDcModule(SxGdb.PayloadFromBody(dc)).Count == 0) Console.WriteLine($"  0x3011 ({dc.Length}B): không bóc được bản ghi module: {Hex(dc)}");
            if (dc != null)
                foreach (var d in SxGdb.DecodeDcModule(SxGdb.PayloadFromBody(dc)))
                { Console.WriteLine($"  {d}"); var al = ModuleAlarm.DecodeDc(d.Alarm).ToList(); if (al.Count > 0) Console.WriteLine($"      alarm: {string.Join(", ", al)}"); }
            var ac = gdb.ReadIds(SxCmd.GdbAcModule);
            if (ac != null)
                foreach (var m in SxGdb.DecodeAcModule(SxGdb.PayloadFromBody(ac))) Console.WriteLine($"  {m}");
            // Lịch sử/oplog LIVE (0x3101/3102) — đáp lớn, GHÉP MẢNH TCP
            var hist = gdb.ReadLargeGdb(SxCmd.GdbHistory);
            var hg = hist != null ? SxGdb.DecodeHistory(hist) : null;
            if (hg != null) Console.WriteLine($"  0x3101 lịch sử LIVE: next={hg.Next} size={hg.Size} records={hg.Records.Count} ({hist!.Length}B ghép)");
            if (hg != null && int.TryParse(Environment.GetEnvironmentVariable("RB_HIST_TAIL"), out var histTail) && histTail > 0)
                foreach (var r in hg.Records.OrderBy(x => x.Index).TakeLast(histTail))
                    Console.WriteLine($"    #{r.Index} A={r.CodeA} B={r.CodeB} C={r.CodeC} từ={r.Start} đến={r.End} cờ={r.Flag}");
            var op = gdb.ReadLargeGdb(SxCmd.GdbOpLog);
            var og = op != null ? SxGdb.DecodeOpLog(op) : null;
            if (og != null) Console.WriteLine($"  0x3102 oplog LIVE: next={og.Next} size={og.Size} records={og.Records.Count} ({op!.Length}B ghép)");
            if (og != null && int.TryParse(Environment.GetEnvironmentVariable("RB_OPLOG_TAIL"), out var opTail) && opTail > 0)
            {   // bộ đệm vòng: bản ghi mới nhất nằm ngay trước chỉ số "next"
                var rs = og.Records.OrderBy(x => x.Index).ToList();
                int cut = rs.FindIndex(x => x.Index >= og.Next); if (cut < 0) cut = rs.Count;
                foreach (var r in rs.Skip(cut).Concat(rs.Take(cut)).TakeLast(opTail))
                    Console.WriteLine($"    #{r.Index} {r.Time} loại={r.OpType} [{r.OperateName}] module={r.ModuleNum} cũ={r.RawValue} mới={r.ModifiedValue}");
            }
        }
    }
    // 2) LifeSync (10001) + nghe realtime UDP 10000
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs));
    using var pinger = new SxLifesyncPinger();
    using var life = new SxLifesync(10000);
    if (pinger.Connect(ip)) Console.WriteLine("  10001: LifeSync đang gửi nhịp 3s…");
    else Console.WriteLine("  10001: KHÔNG kết nối (chỉ nghe UDP thụ động).");
    int n = 0; var cap = new List<byte>();
    var listen = life.Listen((src, dg) => { n++; lock (cap) cap.AddRange(dg); }, cts.Token);
    var ping = pinger.Ping(TimeSpan.FromSeconds(3), cts.Token);
    Console.WriteLine($"  …nghe realtime {secs}s (Ctrl+C để dừng sớm)");
    try { await Task.WhenAll(listen, ping); } catch { }
    byte[] capBuf; lock (cap) capBuf = cap.ToArray();
    var msgs = SxRealtime.Scan(capBuf).ToList();
    Console.WriteLine($"  {n} datagram -> {msgs.Count} message (đã ghép mảnh).");
    PrintDecoded(msgs);
    return 0;
}

// Chẩn đoán CHỈ ĐỌC: dump RAW + độ dài từng lệnh DevGdb (soi vì sao 0x3011/3014 rỗng khi idle).
static int GdbProbe(string ip)
{
    Console.WriteLine($"[gdbprobe CHỈ ĐỌC] tủ {ip} 10004 — dump raw từng lệnh (không gửi lệnh ghi)");
    using var gdb = new SxTcp();
    if (!gdb.Connect(ip, 10004)) { Console.WriteLine("  KHÔNG kết nối 10004."); return 1; }
    (string name, SxCmd cmd)[] cmds = {
        ("0x3020 Version", SxCmd.GdbVersion), ("0x3011 DcModule", SxCmd.GdbDcModule),
        ("0x3013 AcModule", SxCmd.GdbAcModule), ("0x3014 ChannelWin", SxCmd.GdbChannelWin),
    };
    foreach (var (name, cmd) in cmds)
    {
        var body = cmd == SxCmd.GdbVersion ? gdb.Read(cmd) : gdb.ReadIds(cmd);
        if (body is null) { Console.WriteLine($"  {name}: null (timeout — tủ không đáp)"); continue; }
        var pl = SxGdb.PayloadFromBody(body);
        int ret = body.Length >= 4 ? BitConverter.ToInt16(body, 2) : -1;
        Console.WriteLine($"  {name}: body={body.Length}B ret={ret} payload={pl.Length}B");
        Console.WriteLine($"    body hex: {Hex(body)}");
        if (pl.Length > 0 && pl.Length <= 64) Console.WriteLine($"    payload : {Hex(pl)}");
    }
    // Thử đọc lớn (phòng trường hợp module phân mảnh như 0x3101)
    var big = gdb.ReadLargeGdb(SxCmd.GdbDcModule);
    Console.WriteLine($"  0x3011 ReadLargeGdb: {(big is null ? "null" : big.Length + "B payload")}");
    return 0;
}

// Mở card DO THẬT (RB_DAQNAVI) hoặc mock; báo cáo + ghi 0 toàn bộ (OFF fail-safe). KHÔNG xung relay/năng lượng.
static int RigIo(string device)
{
#if RB_DAQNAVI
    Console.WriteLine($"[rig-io] mở PCI-1734 THẬT (chỉ mở + ghi 0 = OFF, KHÔNG đóng relay nào)");
    // Thử theo descriptor rồi dò số board 0..3 (ghi OFF nếu mở được).
    var tries = new List<string> { device, "PCI-1734,BID#0", "PCI-1734,BID#1", "PCI-1734,BID#2", "PCI-1734,BID#3" };
    foreach (var dev in tries.Distinct())
    {
        try
        {
            using var dio = new Pci1734Daq(dev);
            Console.WriteLine($"  OK: '{dev}'  Count={dio.Count} DO");
            dio.AllZero();
            Console.WriteLine("  đã ghi 0 toàn bộ (OFF an toàn). Card PCI-1734 nối OK.");
            Console.WriteLine("  Đánh thức BMS+ (CH1 DO2)/KL15 (CH1 DO3) = lệnh NĂNG LƯỢNG -> chỉ qua orchestrator + E-STOP trên rig.");
            return 0;
        }
        catch (Exception ex) { Console.WriteLine($"  '{dev}' -> {ex.Message}"); }
    }
    Console.WriteLine("  => Không mở được card nào.");
    // Busy-hint: liệt kê tiến trình có thể đang giữ card (CHỈ ĐỌC — không dừng tiến trình nào).
    try
    {
        var holders = System.Diagnostics.Process.GetProcesses()
            .Where(p => System.Text.RegularExpressions.Regex.IsMatch(p.ProcessName,
                "HSBT|BTS|SystemPlatform|aaEngine|Platform", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
            .Select(p => $"{p.ProcessName}(pid {p.Id})").Distinct().ToList();
        if (holders.Count > 0)
            Console.WriteLine($"  GỢI Ý: card có thể bị giữ bởi: {string.Join(", ", holders)} — đóng hẳn rồi thử lại.");
        else
            Console.WriteLine("  GỢI Ý: không thấy HSBT/SystemPlatform/BTS; kiểm số board hoặc đăng ký thiết bị DAQNavi (Navigator).");
    }
    catch { }
    return 1;
#else
    Console.WriteLine("[rig-io] build KHÔNG có RB_DAQNAVI -> mock (build lại với -p:RbDaqnavi=true để lái card thật).");
    var m = new MockDigitalOut(32);
    Console.WriteLine($"  Name={m.Name}  Count={m.Count} DO (MOCK, không chạm card)");
    return 0;
#endif
}

// Đánh thức BMS 1 kênh = BẬT BMS+ (DO2) + KL15 (DO3) qua card THẬT, CÓ E-STOP gate (COM5). KHÔNG HV/contactor/Start.
// Guard không ARM được (E-STOP mất/không đọc) -> KHÔNG bật relay. Hết giờ hoặc E-STOP -> tắt toàn bộ DO (fail-safe).
static int RigWake(int channel, int secs)
{
#if RB_DAQNAVI && RB_SERIAL
    Console.WriteLine($"[rig-wake] kênh {channel}: chỉ BMS+/KL15 (điện áp thấp), KHÔNG HV/contactor. Giữ {secs}s, E-STOP bất kỳ lúc nào.");
    Pci1734Daq dio;
    try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message} (SystemPlatform/HSBT còn giữ?)"); return 1; }
    using (dio)
    using (var estop = new SerialEstop())
    {
        var guard = new SafetyGuard(estop);
        var pci = new Pci1734Do(dio, guard);
        System.Threading.Thread.Sleep(300);   // chờ poll E-STOP COM5 có số đọc
        Console.WriteLine($"  card={dio.Name}  E-STOP (echo TX-RX) nhả/an toàn = {estop.EstopOk}");
        if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP đang NHẤN / đứt dây / không echo) -> KHÔNG bật relay. [fail-safe]"); return 2; }
        try
        {
            pci.WakeBms(channel);
            Console.WriteLine($"  >>> BMS+ (DO{Pci1734Do.BitOf(channel, ChLine.BmsPower)}) + KL15 (DO{Pci1734Do.BitOf(channel, ChLine.Kl15)}) = ON. Nghe CANET song song…");
            for (int t = 0; t < secs * 10; t++)
            {
                if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP/guard MẤT an toàn -> tắt relay NGAY."); break; }
                System.Threading.Thread.Sleep(100);
            }
        }
        finally { dio.AllZero(); Console.WriteLine("  <<< relay OFF (toàn bộ 32 DO = 0). [fail-safe]"); }
    }
    return 0;
#else
    Console.WriteLine("[rig-wake] cần build: -p:RbDaqnavi=true -p:RbSerial=true (card PCI-1734 + E-STOP COM5).");
    return 1;
#endif
}

// DO-walk: bật/tắt TỪNG DO (0..31) một, in nhãn kỳ vọng để vận hành xác nhận (R23 mục 1).
// CHỈ đặc tính — công suất PHẢI tắt (tủ A2 off / không pack / không HV). E-STOP gate; hết/ mất E-STOP -> AllZero.
static int RigDoWalk(int secPerDo)
{
#if RB_DAQNAVI && RB_SERIAL
    Console.WriteLine($"[rig-do-walk] bật/tắt TỪNG DO (0..31), {secPerDo}s mỗi cái. CHỈ đặc tính — ĐẢM BẢO công suất TẮT (A2 off/không pack/không HV). E-STOP bất kỳ lúc nào.");
    Pci1734Daq dio;
    try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message} (SystemPlatform/HSBT còn giữ?)"); return 1; }
    using (dio)
    using (var estop = new SerialEstop())
    {
        var guard = new SafetyGuard(estop);
        System.Threading.Thread.Sleep(300);   // chờ poll E-STOP COM5
        Console.WriteLine($"  card={dio.Name}  E-STOP (echo TX-RX) nhả/an toàn = {estop.EstopOk}");
        if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP nhấn/đứt dây/không echo) -> KHÔNG chạy. [fail-safe]"); return 2; }
        try
        {
            for (int bit = 0; bit < dio.Count; bit++)
            {
                if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP/guard MẤT an toàn -> dừng NGAY."); break; }
                Console.WriteLine($"  >>> DO{bit,2} = ON   | kỳ vọng: {Pci1734Do.DescribeBit(bit)}   (xác nhận: click relay / đèn / đo thông mạch)");
                dio.SetBit(bit, true);
                for (int t = 0; t < secPerDo * 10; t++) { if (!guard.WriteAllowed()) break; System.Threading.Thread.Sleep(100); }
                dio.SetBit(bit, false);
            }
        }
        finally { dio.AllZero(); Console.WriteLine("  <<< tất cả 32 DO = 0. [fail-safe]"); }
    }
    return 0;
#else
    Console.WriteLine("[rig-do-walk] cần build: -p:RbDaqnavi=true -p:RbSerial=true (card PCI-1734 + E-STOP COM5).");
    return 1;
#endif
}

// Chẩn đoán E-STOP COM5 (ĐỌC-ONLY): tìm giao thức Nuvoton — nghe thụ động + thử query + poll để xem byte đổi khi nhấn/nhả.
static int EstopCheck(string com, int baud)
{
#if RB_SERIAL
    System.IO.Ports.SerialPort sp;
    try { sp = new System.IO.Ports.SerialPort(com, baud) { ReadTimeout = 250 }; sp.Open(); }
    catch (Exception e) { Console.WriteLine($"[estop-check] mở {com}@{baud} LỖI: {e.Message}"); return 1; }
    using (sp)
    {
        Console.WriteLine($"[estop-check] {com}@{baud} — CHỈ ĐỌC. Trong lúc chạy hãy NHẤN rồi NHẢ E-STOP để xem byte đổi.");
        // 1) nghe thụ động 2s (thiết bị có tự đẩy không)
        var buf = new List<byte>(); var sw = System.Diagnostics.Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < 2000) { try { buf.Add((byte)sp.ReadByte()); } catch { } }
        Console.WriteLine(buf.Count > 0 ? $"1) tự đẩy: {BitConverter.ToString(buf.Take(32).ToArray())}" : "1) không tự đẩy (cần query)");
        // 2) thử vài khung query
        byte[][] qs = { new byte[] { 0x3F }, new byte[] { 0x0D }, new byte[] { 0x01, 0x03, 0x00, 0x00, 0x00, 0x01 } };
        foreach (var q in qs)
        {
            try
            {
                sp.DiscardInBuffer(); sp.Write(q, 0, q.Length); System.Threading.Thread.Sleep(120);
                var r = new List<byte>(); try { while (true) r.Add((byte)sp.ReadByte()); } catch { }
                Console.WriteLine($"2) query {BitConverter.ToString(q)} -> {(r.Count > 0 ? BitConverter.ToString(r.ToArray()) : "(không đáp)")}");
            }
            catch (Exception e) { Console.WriteLine($"2) query {BitConverter.ToString(q)} lỗi: {e.Message}"); }
        }
        // 3) poll 8s để xem byte đổi theo trạng thái E-STOP
        Console.WriteLine("3) poll 8s (query 0x3F mỗi 500ms) — NHẤN/NHẢ E-STOP:");
        sw.Restart();
        while (sw.ElapsedMilliseconds < 8000)
        {
            try { sp.DiscardInBuffer(); sp.Write(new byte[] { 0x3F }, 0, 1); int b = sp.ReadByte(); Console.WriteLine($"   t={sw.ElapsedMilliseconds,4}ms resp=0x{b:X2}"); }
            catch { Console.WriteLine($"   t={sw.ElapsedMilliseconds,4}ms (không đáp)"); }
            System.Threading.Thread.Sleep(500);
        }
        return 0;
    }
#else
    Console.WriteLine("[estop-check] cần build -p:RbSerial=true"); return 1;
#endif
}

// Wake CÓ GIỚI HẠN: relay BMS+/KL15 + BƠM 28 khung CAN (giả BMS) qua CANET thật + nghe đáp.
// KHÔNG cách điện/C1/HvReq/FileStart (tránh HV vào kênh trống). E-STOP gate + fail-safe OFF.
static int RigWakeCan(int channel, int secs, string dbcPath, string canetIp, int canetPort)
{
#if RB_DAQNAVI && RB_SERIAL
    Console.WriteLine($"[rig-wake-can] kênh {channel}: relay BMS+/KL15 + bơm CAN qua CANET {canetIp}:{canetPort}. KHÔNG HV/contactor/FileStart. Giữ {secs}s, E-STOP bất kỳ lúc nào.");
    Pci1734Daq dio;
    try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message}"); return 1; }
    using (dio)
    using (var estop = new SerialEstop())
    {
        var guard = new SafetyGuard(estop);
        var pci = new Pci1734Do(dio, guard);
        System.Threading.Thread.Sleep(300);
        Console.WriteLine($"  E-STOP (echo TX-RX) nhả/an toàn = {estop.EstopOk}");
        if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP nhấn/đứt) -> KHÔNG bật relay/bơm. [fail-safe]"); return 2; }
        Dbc dbc; try { dbc = Dbc.LoadFiles(dbcPath); } catch (Exception ex) { Console.WriteLine($"  LỖI đọc DBC {dbcPath}: {ex.Message}"); return 1; }
        using var canet = new CanetTcp(canetIp, canetPort, 0);
        if (!canet.Connect()) { Console.WriteLine($"  KHÔNG nối CANET {canetIp}:{canetPort}."); return 1; }
        var pump = new CanetPump(canet, guard);
        var sim = new BmsSim(dbc, pump);
        int nreg = sim.RegisterRestBus();     // KHÔNG phát ID do chính BMS phát (trước đây phát cả 28 ID của BMS)
        Console.WriteLine($"  đăng ký {nreg} ID rest-bus (mọi khung chu kỳ trừ khung của BMS) từ DBC {dbcPath}");
        try
        {
            pci.WakeBms(channel);
            Console.WriteLine($"  >>> BMS+ (DO{Pci1734Do.BitOf(channel, ChLine.BmsPower)}) + KL15 (DO{Pci1734Do.BitOf(channel, ChLine.Kl15)}) = ON; bắt đầu bơm CAN + nghe đáp…");
            var rxIds = new SortedSet<uint>(); long rxCount = 0, sent = 0, t0 = Environment.TickCount64;
            while (Environment.TickCount64 - t0 < secs * 1000L)
            {
                if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP/guard MẤT an toàn -> dừng bơm NGAY."); break; }
                sent += pump.Tick(Environment.TickCount64 - t0);
                foreach (var fr in canet.ReadFrames(50)) { rxIds.Add(fr.id); rxCount++; }
            }
            Console.WriteLine($"  đã bơm {sent} khung; NHẬN {rxCount} khung về ({rxIds.Count} ID): {string.Join(" ", rxIds.Select(x => "0x" + x.ToString("X")))}");
            if (rxCount == 0) Console.WriteLine("  (0 khung về — CHƯA KẾT LUẬN nguyên nhân. Kiểm: relay có cấp 12V tới BMS; CANET đúng bitrate+forward-mode; bộ khung wake đúng; BMS đúng bus. KHÔNG mặc định 'thiếu cell'.)");
        }
        finally { dio.AllZero(); Console.WriteLine("  <<< relay OFF (32 DO = 0). [fail-safe]"); }
    }
    return 0;
#else
    Console.WriteLine("[rig-wake-can] cần build -p:RbDaqnavi=true -p:RbSerial=true"); return 1;
#endif
}

// QUÉT BMS trên cả 8 cổng CAN: cấp BMS+/KL15 1 LẦN rồi bơm rest-bus + nghe từng cổng (.5/.6 × 4001-4004)
// để tìm cổng BMS thật phát về. KHÔNG HV. Nguồn 12V BMS từ tủ điều khiển (không cần tủ AC→DC).
static int RigBmsScan(int channel, int secsPerPort, string dbcPath)
{
#if RB_DAQNAVI && RB_SERIAL
    Console.WriteLine($"[rig-bms-scan] kênh {channel}: BMS+/KL15 ON, quét 8 cổng CAN, bơm rest-bus + nghe mỗi cổng {secsPerPort}s. KHÔNG HV. E-STOP bất kỳ lúc nào.");
    Dbc dbc; try { dbc = Dbc.LoadFiles(dbcPath); } catch (Exception ex) { Console.WriteLine($"  LỖI đọc DBC {dbcPath}: {ex.Message}"); return 1; }
    Pci1734Daq dio;
    try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message} (SystemPlatform/HSBT còn giữ?)"); return 1; }
    using (dio)
    using (var estop = new SerialEstop())
    {
        var guard = new SafetyGuard(estop);
        var pci = new Pci1734Do(dio, guard);
        System.Threading.Thread.Sleep(300);
        Console.WriteLine($"  card={dio.Name}  E-STOP (echo TX-RX) nhả/an toàn = {estop.EstopOk}");
        if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP nhấn/đứt/không echo) -> KHÔNG bật relay. [fail-safe]"); return 2; }
        try
        {
            pci.WakeBms(channel);
            Console.WriteLine($"  >>> BMS+ (DO{Pci1734Do.BitOf(channel, ChLine.BmsPower)}) + KL15 (DO{Pci1734Do.BitOf(channel, ChLine.Kl15)}) = ON. Chờ 2s cho BMS boot…");
            System.Threading.Thread.Sleep(2000);
            (string ip, int port)[] ports = {
                ("10.227.234.5",4001),("10.227.234.5",4002),("10.227.234.5",4003),("10.227.234.5",4004),
                ("10.227.234.6",4001),("10.227.234.6",4002),("10.227.234.6",4003),("10.227.234.6",4004) };
            int hit = 0;
            foreach (var (ip, port) in ports)
            {
                if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP MẤT an toàn -> dừng quét."); break; }
                try
                {
                    using var canet = new CanetTcp(ip, port, 0);
                    if (!canet.Connect(4000)) { Console.WriteLine($"  {ip}:{port} = KHÔNG nối sau 4s (cổng đóng/đã có client)"); continue; }   // 4003 nhận chậm ~2s (thực đo)
                    var pump = new CanetPump(canet, guard); var sim = new BmsSim(dbc, pump); sim.RegisterRestBus();
                    var rxIds = new SortedSet<uint>(); long rx = 0, rxPassive = 0, sent = 0, t0 = Environment.TickCount64;
                    bool listenOnly = port is 4002 or 4004;            // bus 2 mỗi kênh = CHỈ NGHE (khảo sát trạm)
                    while (Environment.TickCount64 - t0 < 2000)         // pha 1: nghe thụ động (BMS tự heartbeat?)
                        foreach (var fr in canet.ReadFrames(50)) { rxIds.Add(fr.id); rxPassive++; }
                    t0 = Environment.TickCount64;
                    while (Environment.TickCount64 - t0 < secsPerPort * 1000L)   // pha 2: bơm rest-bus + nghe
                    {
                        if (!guard.WriteAllowed()) break;
                        if (!listenOnly) sent += pump.Tick(Environment.TickCount64 - t0);
                        foreach (var fr in canet.ReadFrames(50)) { rxIds.Add(fr.id); rx++; }
                    }
                    if (rx + rxPassive > 0) hit++;
                    Console.WriteLine($"  {ip}:{port}{(listenOnly ? " (chỉ nghe)" : "")} = thụ động {rxPassive} khung; bơm {sent}, nhận {rx} khung ({rxIds.Count} ID){(rxIds.Count > 0 ? " <<< CÓ KHUNG: " + string.Join(" ", rxIds.Take(12).Select(x => "0x" + x.ToString("X"))) : "")}");
                }
                catch (Exception ex) { Console.WriteLine($"  {ip}:{port} = LỖI: {ex.GetType().Name} {ex.Message.Split('.')[0]} (CANET reset/mode khác?)"); }
            }
            Console.WriteLine(hit > 0 ? $"  => {hit} cổng NHẬN được khung BMS." : "  => KHÔNG cổng nào nhận (BMS chưa phát: không-cell/wake/bitrate CANET, hoặc BMS+ chưa cấp 12V thật tới BMS).");
        }
        finally { dio.AllZero(); Console.WriteLine("  <<< relay OFF (32 DO = 0). [fail-safe]"); }
    }
    return 0;
#else
    Console.WriteLine("[rig-bms-scan] cần build -p:RbDaqnavi=true -p:RbSerial=true"); return 1;
#endif
}

// KẾT NỐI BMS ĐẦY ĐỦ theo trình tự sản xuất Haosen (không HV): mở relay -> crash-PWM (Victor) -> BMS+ -> 1,5s -> KL15
// -> rest-bus VCU/GW (lấy từ pack-profile lúc chạy, KHÔNG nhúng) -> nghe bus 1 + bus 2 -> giải mã trạng thái BMS -> tắt.
static int RigBmsConnect(int channel, int secs, string profilePath, string dbcPath, string? victorIpArg, bool scan = false)
{
    var (vicIpDef, vicSrc) = VictorCrashSignal.ForChannel(channel); string victorIp = victorIpArg ?? vicIpDef;
#if RB_DAQNAVI && RB_SERIAL
    string canIp = channel <= 2 ? "10.227.234.5" : "10.227.234.6";
    int p1 = channel % 2 == 1 ? 4001 : 4003, p2 = p1 + 1;      // bus 1 điều khiển, bus 2 chỉ nghe (khảo sát trạm)
    Console.WriteLine($"[rig-bms-connect] kênh {channel}: crash-PWM {victorIp} SOURce{vicSrc} -> BMS+ -> 1,5s -> KL15 -> rest-bus {canIp}:{p1} + nghe :{p2}, {secs}s. KHÔNG HV/C1/Start.");
    // rest-bus từ profile (JSON có chú thích)
    var frames = new List<(uint id, int period, byte[] init, bool protect, string name)>();
    try
    {
        using var doc = System.Text.Json.JsonDocument.Parse(File.ReadAllText(profilePath),
            new System.Text.Json.JsonDocumentOptions { CommentHandling = System.Text.Json.JsonCommentHandling.Skip, AllowTrailingCommas = true });
        System.Text.Json.JsonElement? rb = null;
        void Find(System.Text.Json.JsonElement e)
        {
            if (rb != null) return;
            if (e.ValueKind == System.Text.Json.JsonValueKind.Object)
                foreach (var p in e.EnumerateObject()) { if (p.NameEquals("RestBus") && p.Value.ValueKind == System.Text.Json.JsonValueKind.Array) { rb = p.Value; return; } Find(p.Value); }
            else if (e.ValueKind == System.Text.Json.JsonValueKind.Array) foreach (var x in e.EnumerateArray()) Find(x);
        }
        Find(doc.RootElement);
        if (rb == null) { Console.WriteLine("  profile không có RestBus."); return 1; }
        foreach (var f in rb.Value.EnumerateArray())
        {
            if (f.TryGetProperty("Enabled", out var en) && en.ValueKind == System.Text.Json.JsonValueKind.False) continue;
            var init = f.GetProperty("InitHex").GetString()!.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(h => Convert.ToByte(h, 16)).ToArray();
            bool prot = !(f.TryGetProperty("Protection", out var pr) && pr.GetString() == "none");
            frames.Add((f.GetProperty("Id").GetUInt32(), f.GetProperty("PeriodMs").GetInt32(), init, prot, f.GetProperty("Name").GetString() ?? ""));
        }
    }
    catch (Exception ex) { Console.WriteLine($"  LỖI đọc profile {profilePath}: {ex.Message}"); return 1; }
    int crcOk = frames.Count(f => f.protect && f.init.Length == 8 && f.init[0] == Crc8.J1850Xor(f.init.AsSpan(1)));
    Console.WriteLine($"  rest-bus: {frames.Count} khung; kiểm CRC byte0 của payload mẫu: {crcOk}/{frames.Count(f => f.protect)} khớp J1850-xorout");
    Dbc? dbc = null; try { dbc = Dbc.LoadFiles(dbcPath); } catch { Console.WriteLine("  (không đọc được DBC — chỉ in ID thô)"); }

    Pci1734Daq dio;
    try { dio = new Pci1734Daq(); } catch (Exception ex) { Console.WriteLine($"  LỖI mở card: {ex.Message}"); return 1; }
    using (dio)
    using (var estop = new SerialEstop())
    {
        var guard = new SafetyGuard(estop); var pci = new Pci1734Do(dio, guard);
        System.Threading.Thread.Sleep(300);
        Console.WriteLine($"  B1 card={dio.Name}, E-STOP nhả/an toàn = {estop.EstopOk}; mở toàn bộ relay");
        dio.AllZero();
        if (!guard.Arm()) { Console.WriteLine("  KHÔNG ARM (E-STOP) -> dừng. [fail-safe]"); return 2; }
        VictorScpi? vic = null; VictorCrashSignal? crash = null;
        using var bus1 = new CanetTcp(canIp, p1, 0); using var bus2 = new CanetTcp(canIp, p2, 0);
        try
        {
            vic = new VictorScpi(victorIp, 8010);
            if (vic.Connect()) { crash = new VictorCrashSignal(vic, vicSrc); Console.WriteLine($"  B2 crash-PWM SOURce{vicSrc} 4,17Hz/9,99V/offset 2,5V/83%/CMOS (theo scheme VF3): đọc lại OUTPut{vicSrc}? = {(crash.On() ? "ON" : "KHÔNG xác nhận")}"); }
            else Console.WriteLine("  B2 KHÔNG nối Victor — tiếp tục (crash chỉ ảnh hưởng pha HV)");
            if (scan)
            {   // QUÉT: cấp nguồn BMS 1 lần, mở cả 8 cổng CANET để NGHE, lần lượt PHÁT rest-bus trên từng cổng (secs giây/cổng).
                // Nghe đồng thời mọi cổng: nếu 2 cổng chung 1 bus vật lý thì khung RB phát ra sẽ hiện ở cổng kia (= khung đã ra tới dây).
                var eps = new[] { "10.227.234.5", "10.227.234.6" }.SelectMany(ip => new[] { 4001, 4002, 4003, 4004 }.Select(p => (ip, p))).ToArray();
                var all = eps.Select(e => new CanetTcp(e.ip, e.p, 0)).ToArray();
                try
                {
                    var ok = all.Select(c => c.Connect(3000)).ToArray();
                    Console.WriteLine("  B3 mount 8 cổng: " + string.Join("  ", eps.Select((e, k) => $"{e.ip.Split('.')[3]}:{e.p}={(ok[k] ? "OK" : "LỖI")}")));
                    pci.SetLine(channel, ChLine.BmsPower, true); Console.WriteLine("  B4 BMS+ ON, chờ 1,5 s");
                    System.Threading.Thread.Sleep(1500);
                    pci.SetLine(channel, ChLine.Kl15, true); Console.WriteLine($"  B5 KL15 ON, quét: phát {secs}s trên từng cổng, nghe cả 8");
                    var tot = eps.Select(_ => new SortedDictionary<uint, int>()).ToArray();
                    bool stop = false;
                    void Listen(SortedDictionary<uint, int>[] win)
                    {
                        for (int k = 0; k < all.Length; k++)
                            if (ok[k]) foreach (var fr in all[k].ReadFrames(1)) { win[k][fr.id] = win[k].GetValueOrDefault(fr.id) + 1; tot[k][fr.id] = tot[k].GetValueOrDefault(fr.id) + 1; }
                    }
                    {   // nghe 3 s trước khi phát gì: BMS có tự phát không?
                        var w0 = eps.Select(_ => new SortedDictionary<uint, int>()).ToArray(); long tq = Environment.TickCount64;
                        while (Environment.TickCount64 - tq < 3000 && guard.WriteAllowed()) Listen(w0);
                        Console.WriteLine($"    (chưa phát) nghe 3s: {w0.Sum(w => w.Values.Sum())} khung");
                    }
                    for (int tx = 0; tx < all.Length && !stop; tx++)
                    {
                        if (!ok[tx]) { Console.WriteLine($"    TX {eps[tx].ip}:{eps[tx].p}: bỏ qua (không nối được)"); continue; }
                        var win = eps.Select(_ => new SortedDictionary<uint, int>()).ToArray();
                        var sDue = new long[frames.Count]; var sRc = new byte[frames.Count]; long sSent = 0, sT0 = Environment.TickCount64;
                        while (Environment.TickCount64 - sT0 < secs * 1000L)
                        {
                            if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP MẤT an toàn -> dừng NGAY."); stop = true; break; }
                            long now = Environment.TickCount64 - sT0;
                            for (int i = 0; i < frames.Count; i++)
                            {
                                if (now < sDue[i]) continue;
                                var f = frames[i]; var d = (byte[])f.init.Clone();
                                if (f.protect && d.Length == 8) { d[1] = (byte)((d[1] & 0xF0) | (sRc[i] & 0x0F)); d[0] = Crc8.J1850Xor(d.AsSpan(1)); sRc[i] = (byte)((sRc[i] + 1) & 0x0F); }
                                all[tx].Send(f.id, d, f.id > 0x7FF); sDue[i] = now + f.period; sSent++;
                            }
                            Listen(win);
                        }
                        var hits = Enumerable.Range(0, all.Length).Where(k => win[k].Count > 0)
                            .Select(k => $"{eps[k].ip.Split('.')[3]}:{eps[k].p} nhận {win[k].Values.Sum()} khung [{string.Join(" ", win[k].Take(12).Select(x => $"0x{x.Key:X}×{x.Value}"))}]").ToList();
                        Console.WriteLine($"    TX {eps[tx].ip}:{eps[tx].p}: phát {sSent}; " + (hits.Count == 0 ? "KHÔNG cổng nào nhận gì" : string.Join(" | ", hits)));
                    }
                    Console.WriteLine($"  B6 KẾT QUẢ QUÉT: tổng nhận {tot.Sum(w => w.Values.Sum())} khung trên 8 cổng." + (tot.Any(w => w.ContainsKey(0x215)) ? " CÓ 0x215 (BMS online)." : " KHÔNG có 0x215."));
                }
                finally { foreach (var c in all) c.Dispose(); }
                return 0;
            }
            bool c1 = bus1.Connect(4000), c2 = bus2.Connect(4000);
            Console.WriteLine($"  B3 mount CAN: bus1 {canIp}:{p1} = {(c1 ? "OK" : "LỖI")}, bus2 :{p2} = {(c2 ? "OK" : "LỖI")}");
            if (!c1) return 1;
            pci.SetLine(channel, ChLine.BmsPower, true); Console.WriteLine("  B4 BMS+ ON, chờ 1,5 s");
            System.Threading.Thread.Sleep(1500);
            pci.SetLine(channel, ChLine.Kl15, true); Console.WriteLine("  B5 KL15 ON, bắt đầu rest-bus + nghe");
            var due = new long[frames.Count]; var rc = new byte[frames.Count];
            var seen1 = new SortedDictionary<uint, int>(); var seen2 = new SortedDictionary<uint, int>();
            byte[]? last215 = null; long sent = 0, t0 = Environment.TickCount64, nextRep = 5000;
            var lastData = new Dictionary<uint, byte[]>(); long firstRxMs = -1;
            while (Environment.TickCount64 - t0 < secs * 1000L)
            {
                if (!guard.WriteAllowed()) { Console.WriteLine("  E-STOP MẤT an toàn -> dừng NGAY."); break; }
                long now = Environment.TickCount64 - t0;
                for (int i = 0; i < frames.Count; i++)
                {
                    if (now < due[i]) continue;
                    var f = frames[i]; var d = (byte[])f.init.Clone();
                    if (f.protect && d.Length == 8) { d[1] = (byte)((d[1] & 0xF0) | (rc[i] & 0x0F)); d[0] = Crc8.J1850Xor(d.AsSpan(1)); rc[i] = (byte)((rc[i] + 1) & 0x0F); }   // log CAN thật: RC đếm 0..15 (trước đây RB đếm 0..14)
                    bus1.Send(f.id, d, f.id > 0x7FF); due[i] = now + f.period; sent++;
                }
                foreach (var fr in bus1.ReadFrames(1)) { seen1[fr.id] = seen1.GetValueOrDefault(fr.id) + 1; lastData[fr.id] = fr.data; if (firstRxMs < 0) firstRxMs = now; if (fr.id == 0x215) last215 = fr.data; }
                if (c2) foreach (var fr in bus2.ReadFrames(1)) seen2[fr.id] = seen2.GetValueOrDefault(fr.id) + 1;
                if (now >= nextRep) { Console.WriteLine($"    t={now / 1000}s: đã phát {sent}; bus1 nhận {seen1.Values.Sum()} khung/{seen1.Count} ID; bus2 nhận {seen2.Values.Sum()} khung/{seen2.Count} ID"); nextRep += 5000; }
            }
            Console.WriteLine($"  B6 KẾT QUẢ: phát {sent} khung rest-bus.");
            Console.WriteLine($"     bus1 nhận {seen1.Values.Sum()} khung, ID: {(seen1.Count == 0 ? "(không)" : string.Join(" ", seen1.Select(k => $"0x{k.Key:X}×{k.Value}")))}");
            Console.WriteLine($"     bus2 nhận {seen2.Values.Sum()} khung, ID: {(seen2.Count == 0 ? "(không)" : string.Join(" ", seen2.Take(30).Select(k => $"0x{k.Key:X}×{k.Value}")))}");
            if (last215 != null && dbc?.ById(0x215) is { } m215)
                Console.WriteLine("     0x215: " + string.Join(", ", m215.Signals.Where(s => s.Name.Contains("Sys_STS") || s.Name.Contains("HVIL") || s.Name.Contains("HVOnOff") || s.Name.Contains("IGN")).Select(s => $"{s.Name}={SignalCodec.UnpackPhys(s, last215):0}")));
            else Console.WriteLine("     KHÔNG nhận 0x215 (trạng thái BMS) -> BMS chưa online.");
            if (firstRxMs >= 0) Console.WriteLine($"     khung BMS đầu tiên: {firstRxMs} ms sau KL15");
            if (dbc != null && lastData.Count > 0)
            {   // giá trị cuối của các tín hiệu nấc hv/charge sẽ dùng (tên lấy từ hồ sơ, như RigCharge)
                try
                {
                    var rp = RigProfile.Load(profilePath);
                    foreach (var (key, def) in new[] { ("PackVoltage", "HVPackVol_MEAS"), ("PackCurrent", "PackCur_MEAS"), ("Soc", "SocActual_EST"), ("Insulation", "PackInsuRes"), ("CellTempMax", "MaxCellTemp"), ("AllowChgCurr", "AllowChgCurr"), ("HvSts", "HVOnOff_STS"), ("SysSts", "Sys_STS"), ("Hvil", "HVIL_STS") })
                    {
                        string? nm = rp.Name(dbc, key, def); if (nm == null) { Console.WriteLine($"     {key}: không có trong DBC"); continue; }
                        bool got = false;
                        foreach (var kv in lastData)
                        {
                            var sg = dbc.ById(kv.Key)?.Signals.FirstOrDefault(s => s.Name == nm); if (sg == null) continue;
                            Console.WriteLine($"     {key} ({nm}) = {SignalCodec.UnpackPhys(sg, kv.Value):0.###} {sg.Unit}"); got = true; break;
                        }
                        if (!got) Console.WriteLine($"     {key} ({nm}): chưa nhận khung chứa tín hiệu này");
                    }
                }
                catch (Exception ex) { Console.WriteLine("     (không giải mã được tín hiệu: " + ex.Message + ")"); }
            }
        }
        finally
        {
            try { pci.SetLine(channel, ChLine.Kl15, false); } catch { }
            System.Threading.Thread.Sleep(1000);
            dio.AllZero(); crash?.Off(); vic?.Dispose();
            Console.WriteLine("  B7 KL15 OFF -> BMS+ OFF -> crash OFF; 32 DO = 0. [fail-safe]");
        }
    }
    return 0;
#else
    Console.WriteLine("[rig-bms-connect] cần build -p:RbDaqnavi=true -p:RbSerial=true"); return 1;
#endif
}

// Test Victor AFG trên rig: phát crash-PWM + ĐỌC LẠI (H19). KHÔNG cấp điện pack — chỉ ngõ ra máy phát.
static int VictorCrash(string ip, int secs, int src = 1)
{
    Console.WriteLine($"[victor-crash] Victor {ip}:8010 — crash-PWM SOURce{src} 4,17Hz/9,99V/offset 2,5V/83%/CMOS (=No Crash, theo scheme VF3) + ĐỌC LẠI [H19]. Giữ {secs}s.");
    using var v = new VictorScpi(ip, 8010);
    if (!v.Connect()) { Console.WriteLine($"  KHÔNG nối Victor {ip}:8010."); return 1; }
    Console.WriteLine($"  *IDN? -> {v.Idn()}");
    var crash = new VictorCrashSignal(v, src);
    bool ok = crash.On();
    Console.WriteLine($"  On() + đọc lại OUTP? -> {(ok ? "ĐANG PHÁT (xác nhận)" : "KHÔNG xác nhận — máy phát chưa lên / SCPI khác? [ĐỐI CHIẾU RIG]")}");
    try
    {
        long t0 = Environment.TickCount64;
        while (Environment.TickCount64 - t0 < secs * 1000L)
        { System.Threading.Thread.Sleep(1000); Console.WriteLine($"  t={(Environment.TickCount64 - t0) / 1000}s  OUTP? = {(crash.IsOn ? "ON" : "OFF(!)")}"); }
    }
    finally { crash.Off(); Console.WriteLine("  <<< OUTP OFF (tắt crash-PWM). [kết thúc]"); }
    return 0;
}

// Chẩn đoán CANET forward: nghe RAW + dump hex. Dùng khi có pack để biết CANET có đẩy khung về client không
// và framing thật (so với giả định 14B ZLG). Chỉ đọc — không cấp điện, không bơm.
static int CanetListen(string ip, int port, int secs)
{
    Console.WriteLine($"[canet-listen] {ip}:{port} — nghe RAW {secs}s (chỉ đọc). Dump hex byte nhận.");
    using var c = new System.Net.Sockets.TcpClient();
    try { if (!c.ConnectAsync(ip, port).Wait(2000)) { Console.WriteLine("  KHÔNG nối (timeout) — cổng đóng / client-mode / đã có client giữ?"); return 1; } }
    catch (Exception ex) { Console.WriteLine($"  KHÔNG nối: {ex.Message}"); return 1; }
    c.ReceiveTimeout = 500; var ns = c.GetStream(); var tmp = new byte[4096];
    long t0 = Environment.TickCount64, total = 0; int f14 = 0;
    while (Environment.TickCount64 - t0 < secs * 1000L)
    {
        int n; try { n = ns.Read(tmp, 0, tmp.Length); } catch { continue; }   // timeout -> thử tiếp
        if (n <= 0) continue;
        total += n; f14 += n / 14;
        Console.WriteLine($"  +{n}B: {BitConverter.ToString(tmp, 0, Math.Min(n, 56))}{(n > 56 ? "…" : "")}");
    }
    Console.WriteLine(total == 0
        ? $"  TỔNG 0 byte -> CANET KHÔNG đẩy gì về client (mode TX-only / bitrate lệch / bus im). So với ZCANPRO 500k."
        : $"  TỔNG {total} byte (~{f14} khung nếu 14B). Kiểm framing so khối 14B ZLG [info|ch|id4|data8].");
    return 0;
}

static void PrintDecoded(List<SxMessage> msgs)
{
    foreach (var g in msgs.GroupBy(m => m.Cmd).OrderBy(g => g.Key))
        Console.WriteLine($"    0x{g.Key:X4}: {g.Count()} msg");
    var last1001 = msgs.LastOrDefault(m => m.Cmd == 0x1001);
    if (last1001 != null)
    {
        Console.WriteLine("  0x1001 kênh (gần nhất):");
        foreach (var c in SxRealtime.Decode1001(last1001))
            Console.WriteLine($"    CH{c.Ch} {c.StatusName} V={c.V:F3} I={c.I:F3} T={c.T:F1} DC=0x{c.DcAlarm:X} step={c.StepId}/{c.StepNum}");
    }
    var bms = msgs.LastOrDefault(m => m.Cmd == 0x1004);
    if (bms != null) Console.WriteLine($"  0x1004 BMS: {(SxRealtime.BmsNoPack(bms) ? "KHÔNG pack (cell=-1)" : "có pack")}");
}

static int P1Demo()
{
    Console.WriteLine("[P1 demo] Device I/O + E-STOP guard (MOCK — không nối tủ/HW)\n");
    var es = new MockEstop(ok: false);
    var g = new SafetyGuard(es);
    var mdo = new MockDigitalOut(); var pci = new Pci1734Do(mdo, g);
    var mcan = new MockCanPort(); var pump = new CanetPump(mcan, g);
    foreach (var id in new uint[] { 0x1826F456, 0x182756F4, 0x1C0656F4 }) pump.Add(id, 50, () => new byte[8]);

    void Try(string what, Action a) { try { a(); Console.WriteLine($"  OK   {what}"); } catch (SafetyBlockedException ex) { Console.WriteLine($"  CHẶN {what}: {ex.Message}"); } }

    Console.WriteLine($"1) E-STOP MẤT (clone không có COM5). state={g.State}");
    Try("WakeBms ch3", () => pci.WakeBms(3));
    Console.WriteLine($"   Tick CAN -> {pump.Tick(0)} khung (đúng kỳ vọng: 0)\n");

    Console.WriteLine("2) Nối rig, E-STOP đóng + ARM:");
    es.EstopOk = true; g.Reset(); bool armed = g.Arm();
    Console.WriteLine($"   Arm={armed} state={g.State}");
    Try("WakeBms ch3", () => pci.WakeBms(3));
    Console.WriteLine($"   DO18(BMS+)={mdo.GetBit(18)} DO19(KL15)={mdo.GetBit(19)}");
    Console.WriteLine($"   Tick CAN t=0 -> {pump.Tick(0)} khung · t=60 -> {pump.Tick(60)} khung\n");

    Console.WriteLine("3) NHẤN E-STOP giữa chừng (mô phỏng sự cố):");
    es.EstopOk = false;
    Console.WriteLine($"   state={g.State} (TRIP chốt) · lý do: {g.LastReason}");
    Try("WakeBms ch4", () => pci.WakeBms(4));
    Console.WriteLine($"   Tick CAN -> {pump.Tick(120)} khung (dừng bơm — fail-safe)");
    Console.WriteLine("\n== P1 demo xong: mọi lệnh-ghi fail-safe qua SafetyGuard ==");
    return 0;
}

static int DbcList(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy DBC: {path}"); return 1; }
    var dbc = Dbc.Parse(File.ReadAllText(path));
    Console.WriteLine($"[dbc] {path}: {dbc.Messages.Count} message\n");
    foreach (var m in dbc.Messages.OrderBy(x => x.Id))
    {
        Console.WriteLine($"  0x{m.Id:X3} {m.Name}  dlc={m.Dlc}  cycle={(m.CycleMs > 0 ? m.CycleMs + "ms" : "-")}  ({m.Signals.Count} sig)");
        foreach (var s in m.Signals)
            Console.WriteLine($"      {s.Name,-22} {s.StartBit}|{s.Length}@{(s.LittleEndian ? 1 : 0)}{(s.Signed ? "-" : "+")} *{s.Factor}{(s.Offset != 0 ? $"{s.Offset:+0;-0}" : "")} {s.Unit}");
    }
    Console.WriteLine("\n(chỉ đọc cấu trúc — KHÔNG lưu/gửi nội dung DBC khách đi đâu)");
    return 0;
}

static int P2Demo()
{
    Console.WriteLine("[P2 demo] DBC engine -> BmsSim -> CanetPump (DBC TỔNG HỢP, không phải của khách)\n");
    string dbc = "BO_ 533 PackState: 8 BMS\n SG_ Current : 0|16@1- (0.1,-400) [-400|400] \"A\" T\n"
               + " SG_ Voltage : 16|16@1+ (0.1,0) [0|1000] \"V\" T\n SG_ HV : 32|1@1+ (1,0) [0|1] \"\" T\n"
               + "BA_ \"GenMsgCycleTime\" BO_ 533 50 ;\n";
    var d = Dbc.Parse(dbc);
    var es = new MockEstop(true); var g = new SafetyGuard(es); g.Arm();
    var can = new MockCanPort(); var pump = new CanetPump(can, g);
    var sim = new BmsSim(d, pump) { Vf3FrameGuard = false };   // DBC demo dùng byte0-1; VF3 guard xem selftest #17
    sim.Set("PackState", "HV", 0); sim.Set("PackState", "Current", 0); sim.Set("PackState", "Voltage", 350.0);
    int n = sim.RegisterAllCyclic();
    Console.WriteLine($"  đăng ký {n} message có chu kỳ; HV=Off, I=0 (khoá), U=350V");
    pump.Tick(0);
    var f = can.Sent[0];
    Console.WriteLine($"  phát 0x{f.Id:X3}: {string.Join(" ", f.Data.Select(b => b.ToString("X2")))}");
    var m = d.ById(0x215)!;
    double iA = SignalCodec.UnpackPhys(m.Sig("Current")!, f.Data);
    double uV = SignalCodec.UnpackPhys(m.Sig("Voltage")!, f.Data);
    long hv = SignalCodec.UnpackRaw(m.Sig("HV")!, f.Data);
    Console.WriteLine($"  giải lại: I={iA:F1}A  U={uV:F1}V  HV={hv}");
    Console.WriteLine("\n== P2 demo xong: DBC khách nạp runtime, pack đúng, bơm qua guard ==");
    return 0;
}

static int LicenseCli(List<string> a)
{
    if (a.Contains("--license-genkey"))
    {
        int i = a.IndexOf("--license-genkey");
        string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : ".";
        Directory.CreateDirectory(dir);
        var (priv, pub) = License.GenKey();
        File.WriteAllText(Path.Combine(dir, "rb-private.pem"), priv);
        File.WriteAllText(Path.Combine(dir, "rb-public.pem"), pub);
        Console.WriteLine($"Đã tạo rb-private.pem (GIỮ BÍ MẬT) + rb-public.pem (nhúng vào app) trong {dir}");
        return 0;
    }
    if (a.Contains("--license-sign"))
    {
        int i = a.IndexOf("--license-sign");
        if (i + 4 >= a.Count) { Console.WriteLine("dùng: --license-sign <licensee> <days(0=vô hạn)> <features csv|*> <private.pem> [out.json] [--machine ID|*]"); return 1; }
        int days = int.TryParse(a[i + 2], out var d) ? d : 0;
        int mi = a.IndexOf("--machine");
        var info = new LicenseInfo
        {
            Licensee = a[i + 1],
            ExpiryIso = days > 0 ? DateTime.Now.AddDays(days).ToString("o") : "",
            Features = a[i + 3].Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
            MachineId = mi >= 0 && mi + 1 < a.Count ? a[mi + 1] : "*",
        };
        var json = License.Sign(info, File.ReadAllText(a[i + 4]));
        string outp = i + 5 < a.Count && !a[i + 5].StartsWith("--") ? a[i + 5] : "license.json";
        File.WriteAllText(outp, json);
        Console.WriteLine($"Đã ký license cho '{info.Licensee}' -> {outp} (features: {string.Join(",", info.Features)}, máy: {info.MachineId})");
        return 0;
    }
    if (a.Contains("--license-check"))
    {
        int i = a.IndexOf("--license-check");
        if (i + 2 >= a.Count) { Console.WriteLine("dùng: --license-check <license.json> <public.pem>"); return 1; }
        var (ok, reason, info) = License.Verify(File.ReadAllText(a[i + 1]), File.ReadAllText(a[i + 2]));
        Console.WriteLine($"License: {(ok ? "HỢP LỆ" : "KHÔNG HỢP LỆ")} — {reason}");
        if (info != null) Console.WriteLine($"  licensee={info.Licensee} hạn={(info.ExpiryIso == "" ? "vô hạn" : info.ExpiryIso)} máy={info.MachineId} features={string.Join(",", info.Features)}");
        Console.WriteLine($"  máy hiện tại: {MachineId.Current()}");
        return ok ? 0 : 1;
    }
    return 1;
}

static int AuthHash(List<string> a)
{
    int i = a.IndexOf("--auth-hash");
    if (i + 3 >= a.Count) { Console.WriteLine("dùng: --auth-hash <name> <viewer|operator|admin> <password> [users.json]"); return 1; }
    string name = a[i + 1], roleS = a[i + 2], pass = a[i + 3];
    if (!Enum.TryParse<Role>(roleS, true, out var role)) { Console.WriteLine($"role không hợp lệ: {roleS}"); return 1; }
    var (salt, hash) = PassHash.Create(pass);
    var u = new AuthUser { Name = name, Role = role, Salt = salt, Hash = hash };
    if (i + 4 < a.Count && !a[i + 4].StartsWith("--"))
    {
        string file = a[i + 4];
        var list = File.Exists(file) ? System.Text.Json.JsonSerializer.Deserialize<List<AuthUser>>(File.ReadAllText(file)) ?? new() : new();
        list.RemoveAll(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)); list.Add(u);
        AuthService.Save(file, list);
        Console.WriteLine($"đã ghi user '{name}' ({role}) vào {file} (mật khẩu KHÔNG lưu — chỉ hash).");
    }
    else Console.WriteLine($"  {{ \"name\": \"{name}\", \"role\": \"{role}\", \"salt\": \"{salt}\", \"hash\": \"{hash}\" }}");
    return 0;
}

static async Task<int> FlowEditorServe(string dir, int port, int secs)
{
    var ed = new FlowEditor(dir);
    Console.WriteLine($"[flow-editor] http://localhost:{port}/  · lưu quy trình vào {dir}");
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs));
    await ed.Serve(port, cts.Token);
    return 0;
}

static async Task<int> WmsServe(string dir, int port, string? key, int secs, string? usersFile, string bind = "localhost", string? binMap = null)
{
    var his = new FileHisStore(dir);
    var exec = new CabinetExecutor();     // cầu API↔orchestrator: /stop -> orchestrator.Stop() (0x0302)
    (bool, string) OnStart(StartReq req)
    {
        // DEMO: ghi 1 run mô phỏng nền + đăng ký 1 orchestrator mock cho kênh (để /stop phát 0x0302).
        //       THẬT: executor dựng orchestrator với device rig; mọi năng lượng qua SafetyGuard.
        var id = his.StartRun(new RunRecord { Model = req.Model, Flow = req.Flow, Channel = req.Channel, BarCode = req.BarCode });
        var (orch, ctl) = WmsDemoOrchestrator(req.Channel);
        exec.Register(req.Channel, orch, ctl);
        _ = Task.Run(() =>
        {
            for (int k = 0; k < 10 && exec.IsRunning(req.Channel); k++)
            { his.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.ToString("o"), StepIndex = 0, StepName = "Charge", V = 350, I = 52, Soc = 20 + k }); Thread.Sleep(400); }
            his.EndRun(id, "Pass", DateTime.Now.ToString("o")); exec.Unregister(req.Channel);
        });
        return (true, id);
    }
    var auth = usersFile != null ? AuthService.Load(usersFile) : null;
    var api = new WmsApi(his, OnStart, ch => exec.Stop(ch), key, auth, exec.Ctl);   // /stop + ctl ops -> executor
    foreach (var kv in (binMap ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
    { var p2 = kv.Split('='); if (p2.Length == 2 && int.TryParse(p2[1], out int bch)) api.BinMap[p2[0].Trim()] = bch; }
    Console.WriteLine($"  e09: POST /jobs · GET /jobs/{{id}} · GET /jobs/{{id}}/result · bin→kênh: {api.BinMap.Count} mục · executor MOCK (không ra tủ)");
    Console.WriteLine($"[wms] REST API http://{bind}:{port}/api/  · key={(key != null ? "BẬT" : "tắt")} · auth={(auth != null ? "BẬT (X-Token)" : "tắt")} · lưu {dir}");
    Console.WriteLine("  GET /api/status · GET /api/runs · GET /api/run/{id} · POST /api/run/start · POST /api/run/stop");
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(secs));
    await api.Serve(port, cts.Token, bind);
    return 0;
}

// Orchestrator MOCK cho WMS demo: đã ARM + tiến tới Running, để /stop phát 0x0302 êm + ChannelControl (0x0303..0x0310). (THẬT: device rig.)
static (StartOrchestrator orch, ChannelControl ctl) WmsDemoOrchestrator(int channel)
{
    var es = new MockEstop(true); var g = new SafetyGuard(es); g.Arm();
    var dout = new MockDigitalOut(); var pci = new Pci1734Do(dout, g);
    var gw = new GuardedWriter(new MockWriter(), g);
    var o = new StartOrchestrator(g, pci, dout, new CanetPump(new MockCanPort(), g), gw,
                                  new StartConfig { Channel = channel, BmsPowerSettleMs = 0, R1PulseMs = 0, StepGuid = "S", HistoryDb = "H" });
    var fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };
    for (int k = 0; k < 20 && o.Phase != StartPhase.Running; k++) o.Advance(fb, 0);
    return (o, new ChannelControl(gw, "S", "H"));
}

static async Task<int> RunDemo(string dir, bool withDash, int port, int secs)
{
    Console.WriteLine($"[run-demo] Chuỗi ĐẦY ĐỦ: orchestrator → flow → HisData{(withDash ? " → dashboard" : "")} (MOCK, không tủ)\n");
    var g = new SafetyGuard(new MockEstop(true)); g.Arm();
    var odo = new MockDigitalOut(); var pci = new Pci1734Do(odo, g);
    var pump = new CanetPump(new MockCanPort(), g);
    var wr = new MockWriter(); var gw = new GuardedWriter(wr, g);
    var orch = new StartOrchestrator(g, pci, odo, pump, gw, new StartConfig { Channel = 1, StepGuid = "S", HistoryDb = "H", BmsPowerSettleMs = 0, R1PulseMs = 0, OcvLow = 356, OcvHigh = 380 });
    var fb = new MockFeedback { BmsOnline = true, HvilOk = true, SysSts = 1, HvSts = 2, PackVolt = 368 };

    Console.WriteLine("1) Đánh thức BMS + Start (orchestrator):");
    long t = 0;
    for (int k = 0; k < 20 && orch.Phase != StartPhase.Started; k++) { orch.Advance(fb, t); Console.WriteLine($"   - {orch.Note}"); t += 1000; }
    if (orch.Phase != StartPhase.Started) { Console.WriteLine($"   DỪNG: {orch.Note}"); return 1; }
    Console.WriteLine($"   FileStart phát: {wr.Count((ushort)SxCmd.FileStart)} khung · BMS+ DO={odo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower))}\n");

    var flow = TestFlow.Parse("{\"name\":\"VF3-CKD-demo\",\"steps\":["
        + "{\"name\":\"Charge\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Next\"}]},"
        + "{\"name\":\"Rest\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":5,\"action\":\"Next\"}]},"
        + "{\"name\":\"Discharge\",\"mode\":\"CC\",\"current\":-52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Le\",\"value\":25,\"action\":\"Stop\"}]}]}");
    var store = new FileHisStore(dir);
    var id = store.StartRun(new RunRecord { Model = "VF3 CKD", Flow = flow.Name, Channel = 1, BarCode = "DEMO" });
    Dashboard.DemoMeta("DEMO run-demo (VF3 CKD)", "Chạy test mô phỏng chuỗi đầy đủ — CHỈ ĐỌC/mock.");
    var http = withDash ? Dashboard.ServeOnly(port, secs) : Task.CompletedTask;
    if (withDash) Console.WriteLine($"   dashboard: http://localhost:{port}/  (xem live)\n");

    Console.WriteLine("2) Chạy flow + ghi lịch sử:");
    var fr = new FlowRunner(flow); fr.Start(t); double soc = 20; int prev = -1;
    while (fr.State == FlowState.Running && t < 1_000_000)
    {
        var sp = fr.Setpoint();
        if (sp.mode is StepMode.CC or StepMode.CCCV) soc = Math.Clamp(soc + (sp.value > 0 ? 0.5 : -0.5), 0, 100);
        double v = 350 + (soc - 30) * 0.5, cur = sp.value, temp = 25 + soc * 0.05;
        string step = $"{fr.Current?.Name} SOC={soc:F0}%";
        store.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.AddSeconds(t / 1000.0).ToString("o"), StepIndex = fr.StepIndex, StepName = fr.Current?.Name ?? "", V = v, I = cur, T = temp, Soc = soc });
        Dashboard.DemoChannel(1, fr.Current?.Name ?? "", v, cur, temp, step);
        if (fr.StepIndex != prev) { Console.WriteLine($"   - {fr.Note}  SOC={soc:F0}%"); prev = fr.StepIndex; }
        t += 1000; fr.Tick(new StepMeas { Soc = soc, V = v, I = cur, T = temp }, t);
        if (withDash) await Task.Delay(80);
    }
    string result = fr.State == FlowState.Complete ? "Pass" : "Fail";
    store.EndRun(id, result, DateTime.Now.ToString("o"));
    orch.Abort("flow xong — dừng an toàn");

    Console.WriteLine($"\n3) Kết quả: {result} · run {id} · {store.SampleCount(id)} mẫu");
    Console.WriteLine($"   samples.csv: {store.SamplesCsvPath(id)}");
    Console.WriteLine($"   ABORT sau chạy: BMS+ DO={odo.GetBit(Pci1734Do.BitOf(1, ChLine.BmsPower))} (phải false)");
    if (withDash) { Console.WriteLine($"\n   dashboard phục vụ thêm ~{secs}s…"); await http; }
    return 0;
}

static int HisList(string dir)
{
    var store = new FileHisStore(dir);
    var runs = store.ListRuns();
    Console.WriteLine($"[history] {dir}: {runs.Count} run · {HisAnalyze.Compute(store)}");
    foreach (var r in runs)
        Console.WriteLine($"  {r.Id}  {r.Model,-10} ch{r.Channel} flow={r.Flow}  {r.Result,-8} mẫu={store.SampleCount(r.Id)}  {r.StartIso}");
    return 0;
}

static int HisDemo(string dir)
{
    Console.WriteLine($"[his-demo] ghi 1 run mô phỏng vào {dir}\n");
    var store = new FileHisStore(dir);
    var flow = TestFlow.Parse("{\"name\":\"demo\",\"steps\":["
        + "{\"name\":\"Charge\",\"mode\":\"CC\",\"current\":52,\"cutoffs\":[{\"type\":\"Soc\",\"cmp\":\"Ge\",\"value\":31,\"action\":\"Next\"}]},"
        + "{\"name\":\"Rest\",\"mode\":\"Rest\",\"cutoffs\":[{\"type\":\"Time\",\"cmp\":\"Ge\",\"value\":5,\"action\":\"Next\"}]}]}");
    var id = store.StartRun(new RunRecord { Model = "VF3 CKD", Flow = flow.Name, Channel = 1, BarCode = "DEMO" });
    var fr = new FlowRunner(flow); long t = 0; fr.Start(t); double soc = 20;
    while (fr.State == FlowState.Running && t < 200000)
    {
        var sp = fr.Setpoint();
        if (sp.mode is StepMode.CC or StepMode.CCCV) soc = Math.Clamp(soc + (sp.value > 0 ? 0.5 : -0.5), 0, 100);
        store.AddSample(id, new SampleRecord { TimeIso = DateTime.Now.AddSeconds(t / 1000.0).ToString("o"), StepIndex = fr.StepIndex, StepName = fr.Current?.Name ?? "", V = 350, I = sp.value, T = 25, Soc = soc });
        t += 1000; fr.Tick(new StepMeas { Soc = soc, V = 350, I = sp.value, T = 25 }, t);
    }
    store.EndRun(id, fr.State == FlowState.Complete ? "Pass" : "Fail", DateTime.Now.ToString("o"));
    var r = store.GetRun(id)!;
    Console.WriteLine($"  run {id}: {r.Result} · {store.SampleCount(id)} mẫu · samples.csv = {store.SamplesCsvPath(id)}");
    Console.WriteLine("  --- samples.csv (5 dòng đầu) ---");
    foreach (var ln in File.ReadLines(store.SamplesCsvPath(id)).Take(5)) Console.WriteLine("  " + ln);
    return 0;
}

static int FlowRun(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy flow: {path}"); return 1; }
    var flow = TestFlow.Load(path);
    Console.WriteLine($"[flow] {flow.Name} · {flow.Steps.Count} bước");
    for (int i = 0; i < flow.Steps.Count; i++)
    {
        var s = flow.Steps[i];
        string sp = s.Mode switch { StepMode.CC or StepMode.CCCV => $"{s.Current}A", StepMode.CV => $"{s.Voltage}V", StepMode.CP => $"{s.Power}W", StepMode.Loop => $"→bước{s.LoopStart} ×{s.LoopCount}", _ => "-" };
        Console.WriteLine($"  {i + 1}. {s.Name,-12} {s.Mode,-5} {sp,-10} cutoff: {string.Join(", ", s.Cutoffs.Select(c => $"{c.Type}{(c.Cmp == Cmp.Ge ? "≥" : "≤")}{c.Value}→{c.Action}").Concat((s.Rules ?? new()).Select(r => string.Join(" & ", r.When.Select(StepRuleEngine.Text)) + $"→{r.Action}")))}");
    }
    Console.WriteLine("\n[dry-run] mô phỏng SOC ramp:");
    var fr = new FlowRunner(flow); long t = 0; fr.Start(t); double soc = 35; int prev = -1;
    for (int k = 0; k < 5000 && fr.State == FlowState.Running; k++)
    {
        if (fr.StepIndex != prev) { Console.WriteLine($"   t={t / 1000}s  → {fr.Note}  SOC={soc:F0}%"); prev = fr.StepIndex; }
        var s = fr.Setpoint();
        if (s.mode is StepMode.CC or StepMode.CCCV) soc = Math.Clamp(soc + (s.value > 0 ? 0.5 : -0.5), 0, 100);
        t += 1000; fr.Tick(new StepMeas { Soc = soc, V = 350, I = s.value, T = 25 }, t);
    }
    Console.WriteLine($"   → {fr.State}: {fr.Note}");
    return 0;
}

static int ShowProfile(string path, string? dbcPath)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy profile: {path}"); return 1; }
    var prof = PackProfile.Load(path);
    Console.WriteLine($"[profile] model={prof.Model} · frameGuard={prof.FrameGuard}");
    var L = prof.Limits;
    if (L != null)
    {
        Console.WriteLine($"  cấu trúc: {L.Structure} · DBC: {L.Dbc} · status: {L.Status.ToUpper()}");
        if (L.OcvBefore?.Has == true) Console.WriteLine($"  OCV trước: {L.OcvBefore} V · sau: {L.OcvAfter} V");
        if (L.Soc?.Has == true) Console.WriteLine($"  SOC: {L.Soc} % · đích: {L.SocTargetPct}%");
        if (L.CellV?.Has == true) Console.WriteLine($"  cell: {L.CellV} V · nhiệt: {L.TempC} °C · HVIL: {L.Hvil} V");
        if (L.ChargeCurrentA.HasValue)
        {
            string cut = L.ChargeMode == "CCCV" && L.CvVolt.HasValue ? $"→ CV {L.CvVolt}V" : $"→ cắt SOC {L.SocTargetPct}%";
            Console.WriteLine($"  sạc: {L.ChargeMode ?? "CC"} {L.ChargeCurrentA}A {cut} · max {L.MaxSeconds}s · cách điện ≥{L.InsulationMinKohm}kΩ · cap {L.NomCapAh}Ah");
        }
        if (L.DischargeEnable == true) Console.WriteLine($"  xả EOL: {L.DischargeCurrentA}A → SOC {L.DischargeSocStop}%");
        string st = L.Status.ToLowerInvariant();
        if (st == "confirmed") Console.WriteLine("  ✓ VinFast ĐÃ XÁC NHẬN — dùng chạy thật được (model này).");
        else if (st is "pending" or "sim-only") Console.WriteLine($"  ⚠ {L.Status.ToUpper()} — chỉ MÔ PHỎNG, chưa sạc pack thật khi chưa chốt.");
    }
    var sc = new StartConfig();
    if (prof.ApplyLimits(sc)) Console.WriteLine($"  → StartConfig OCV cửa sổ [{sc.OcvLow}–{sc.OcvHigh}] V");
    if (dbcPath != null && File.Exists(dbcPath))
    {
        var dbc = Dbc.Parse(File.ReadAllText(dbcPath));
        var g = new SafetyGuard(new MockEstop(true)); g.Arm();
        var sim = new BmsSim(dbc, new CanetPump(new MockCanPort(), g));
        Console.WriteLine($"  áp vào DBC ({dbc.Messages.Count} msg): {prof.Apply(dbc, sim)}");
    }
    return 0;
}

static int GdbMod(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy file: {path}"); return 1; }
    var rx = new System.Text.RegularExpressions.Regex(@"rx 0x(3011|3013) sn \d+ \d+ B ([0-9A-Fa-f]+)");
    foreach (var line in File.ReadLines(path))
    {
        var m = rx.Match(line); if (!m.Success) continue;
        var pl = Convert.FromHexString(m.Groups[2].Value);
        if (m.Groups[1].Value == "3011")
        {
            var mods = SxGdb.DecodeDcModule(pl);
            Console.WriteLine($"[0x3011 DC module] {mods.Count} module (recSize=(len-8)/n)");
            foreach (var d in mods)
            {
                Console.WriteLine($"   {d}  Vver={d.VersionVol:F0} Iver={d.VersionCur:F0} CPLD={d.Cpld:F0} DSP={d.Dsp:F0}");
                var al = ModuleAlarm.DecodeDc(d.Alarm).ToList(); if (al.Count > 0) Console.WriteLine($"      alarm: {string.Join(", ", al)}");
            }
        }
        else
        {
            var mods = SxGdb.DecodeAcModule(pl);
            Console.WriteLine($"[0x3013 AC module] {mods.Count} module");
            foreach (var a in mods) Console.WriteLine($"   {a}  (comm{a.CommStatus})");
        }
    }
    Console.WriteLine("\n(chỉ đọc capture khảo sát — không lưu/gửi đi đâu)");
    return 0;
}

static int GdbHist(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy file: {path}"); return 1; }
    var rx = new System.Text.RegularExpressions.Regex(@"rx 0x(3101|3102) sn \d+ \d+ B ([0-9A-Fa-f]+)");
    int hit = 0;
    foreach (var line in File.ReadLines(path))
    {
        var m = rx.Match(line); if (!m.Success) continue;
        hit++;
        var pl = Convert.FromHexString(m.Groups[2].Value);
        if (m.Groups[1].Value == "3101")
        {
            var g = SxGdb.DecodeHistory(pl); if (g == null) { Console.WriteLine("  0x3101: không bóc được"); continue; }
            Console.WriteLine($"[0x3101 lịch sử] next={g.Next} size={g.Size} records={g.Records.Count}");
            foreach (var r in g.Records.Take(3)) Console.WriteLine($"   #{r.Index} A={r.CodeA} B={r.CodeB} {r.Start} -> {(r.Open ? "(đang mở)" : r.End)} flag={r.Flag}");
            var last = g.Records.LastOrDefault(); if (last != null) Console.WriteLine($"   ... #{last.Index} {last.Start} flag={last.Flag}");
        }
        else
        {
            var g = SxGdb.DecodeOpLog(pl); if (g == null) { Console.WriteLine("  0x3102: không bóc được"); continue; }
            Console.WriteLine($"[0x3102 đổi tham số] next={g.Next} size={g.Size} records={g.Records.Count}  (OperateName UTF-8 đã render)");
            foreach (var r in g.Records.Take(3)) Console.WriteLine($"   #{r.Index} {r.Time} type={r.OpType} name='{Gb2312.Decode(r.OperateName)}' module={r.ModuleNum} raw={r.RawValue} -> mod={r.ModifiedValue}");
        }
    }
    if (hit == 0) Console.WriteLine("  không thấy rx 0x3101/0x3102 trong file.");
    Console.WriteLine("\n(chỉ đọc capture khảo sát — không lưu/gửi đi đâu)");
    return 0;
}

static int ParseFile(string path)
{
    if (!File.Exists(path)) { Console.WriteLine($"không thấy file: {path}"); return 1; }
    var msgs = SxRealtime.Scan(File.ReadAllBytes(path)).ToList();
    Console.WriteLine($"[parse] {path}: {msgs.Count} message");
    PrintDecoded(msgs);
    return 0;
}

static string? IpArg(List<string> a)
{
    int i = a.IndexOf("--monitor");
    return (i >= 0 && i + 1 < a.Count && !a[i + 1].StartsWith("--")) ? a[i + 1] : null;
}
static int IntArg(List<string> a, string flag, int def)
{
    int i = a.IndexOf(flag);
    return (i >= 0 && i + 1 < a.Count && int.TryParse(a[i + 1], out var v)) ? v : def;
}
static string? ArgVal(List<string> a, string flag)
{
    int i = a.IndexOf(flag);
    return (i >= 0 && i + 1 < a.Count && !a[i + 1].StartsWith("--")) ? a[i + 1] : null;
}

// ---- entry ----
try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }   // hiện chữ Hán oplog đúng
var a = args.ToList();
if (a.Count == 0 || a.Contains("--selftest")) return SelfTest(a.Contains("-v") || a.Contains("--verbose"));
if (a.Contains("--rig-selftest"))
{
    Console.WriteLine("[rig-selftest] (MOCK — thật sẽ nối driver trên rig)");
    var g = new SafetyGuard(new MockEstop(true));
    foreach (var c in RigSelfTest.Run(new MockEstop(true), new MockDigitalOut(), new MockCanPort(), g)) Console.WriteLine("  " + c);
    return 0;
}
if (a.Contains("--rig-io"))
{
    int i = a.IndexOf("--rig-io");
    return RigIo(i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : "PCI-1734,BID#0");
}
if (a.Contains("--spec-replay"))
{   // --spec-replay <thư mục lần chạy> --profile <rest-bus> --dbc <dbc> --spec <hồ sơ pack> [--cells n] : chấm lại bảng kiểm từ khung CAN đã ghi (chỉ đọc). Không in giá trị giới hạn.
    string RA(string k, string d = "") { int i = a.IndexOf(k); return i >= 0 && i + 1 < a.Count ? a[i + 1] : d; }
    var sr = SpecReplay.Run(RA("--spec-replay"), RigProfile.Load(RA("--profile", RigCharge.DefaultProfile)), Dbc.LoadFiles(RA("--dbc", RigCharge.DefaultDbc)), SpecSet.Load(RA("--spec")), int.TryParse(RA("--cells", "112"), out var rc) ? rc : 112);
    if (RA("--out") is { Length: > 0 } ro) File.WriteAllText(ro, sr.Json());
    foreach (var r in sr.Rows(true)) Console.WriteLine($"{r.Stage,-7} {r.Status,-7} {r.Lo?.ToString() ?? "-",9} .. {r.Hi?.ToString() ?? "-",-9} {r.Unit,-3} {r.Name}");
    Console.WriteLine("-> " + (sr.Fails() is { Count: > 0 } sf ? $"FAIL ({sf.Count}): " + string.Join(", ", sf) : "PASS")); return 0;
}
if (a.Contains("--stress")) return StressTest.Run(a);
if (a.Contains("--sim-charge2"))
{
#if RB_DAQNAVI && RB_SERIAL
    return RigSim.Run(a);
#else
    Console.WriteLine("--sim-charge2 cần bản build rig (-p:RbDaqnavi=true -p:RbSerial=true): nó chạy đúng đoạn mã nhiều kênh của bản rig với thiết bị giả."); return 1;
#endif
}
if (a.Contains("--rig-charge")) return RigCharge.Run(a);
if (a.Contains("--can-replay")) return RigCharge.CanReplay(a);
if (a.Contains("--rig-wake-can"))
{
    int i = a.IndexOf("--rig-wake-can");
    int ch = i + 1 < a.Count && int.TryParse(a[i + 1], out var cc) ? cc : 1;
    string dbc = ArgVal(a, "--dbc") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc";
    return RigWakeCan(ch, IntArg(a, "--secs", 15), dbc, ArgVal(a, "--canet") ?? "10.227.234.5", IntArg(a, "--port", 4001));
}
if (a.Contains("--rig-do-walk"))
    return RigDoWalk(IntArg(a, "--secs", 2));
if (a.Contains("--rig-wake"))
{
    int i = a.IndexOf("--rig-wake");
    int ch = i + 1 < a.Count && int.TryParse(a[i + 1], out var c) ? c : 1;
    return RigWake(ch, IntArg(a, "--secs", 8));
}
if (a.Contains("--rig-bms-connect"))
{
    int i = a.IndexOf("--rig-bms-connect");
    int ch = i + 1 < a.Count && int.TryParse(a[i + 1], out var c) ? c : 1;
    return RigBmsConnect(ch, IntArg(a, "--secs", 30), ArgVal(a, "--profile") ?? @"C:\RnB\rnbc-r059-hwtest\hwtest\profiles\vf3-ckd.json",
        ArgVal(a, "--dbc") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc", ArgVal(a, "--victor"), a.Contains("--scan"));
}
if (a.Contains("--rig-bms-scan"))
{
    int i = a.IndexOf("--rig-bms-scan");
    int ch = i + 1 < a.Count && int.TryParse(a[i + 1], out var c) ? c : 1;
    return RigBmsScan(ch, IntArg(a, "--secs", 3), ArgVal(a, "--dbc") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc");
}
if (a.Contains("--rig-bms-multi"))
{
    int i = a.IndexOf("--rig-bms-multi");
    string chArg = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : "1,2";
    int[] chs = chArg.Split(',').Select(s => int.TryParse(s.Trim(), out var c) ? c : 0).Where(c => c >= 1 && c <= 4).Distinct().ToArray();
    return RigMulti.RunBmsMulti(chs, IntArg(a, "--secs", 30), ArgVal(a, "--profile") ?? @"C:\RnB\rnbc-r059-hwtest\hwtest\profiles\vf3-ckd.json", ArgVal(a, "--dbc") ?? @"D:\test\01-VF3_Power_CAN_Matrix_v4.1.1.1.dbc");
}
if (a.Contains("--victor-crash")) return VictorCrash(ArgVal(a, "--victor-crash") ?? "10.227.234.3", IntArg(a, "--secs", 10), IntArg(a, "--source", 1));
if (a.Contains("--canet-listen")) return CanetListen(ArgVal(a, "--canet-listen") ?? "10.227.234.5", IntArg(a, "--port", 4001), IntArg(a, "--secs", 10));
if (a.Contains("--estop-check")) return EstopCheck("COM5", 9600);
if (a.Contains("--license-genkey") || a.Contains("--license-sign") || a.Contains("--license-check")) return LicenseCli(a);
if (a.Contains("--auth-hash")) return AuthHash(a);
if (a.Contains("--console"))
{
    int i = a.IndexOf("--console");
    string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-console");
    bool needAuth = !a.Contains("--no-auth");
    string? liveIp = ArgVal(a, "--live");
    var con = new RbConsole(dir, requireAuth: needAuth, live: liveIp != null) { RepoDir = ArgVal(a, "--repo") };
    // --live <ip>: chạy luôn màn theo dõi (giữ kết nối tới tủ, nhận lệnh nội bộ ở cổng --dash-port) trong cùng tiến trình
    if (liveIp != null) { Dashboard.HttpCmdOff = true; AppDomain.CurrentDomain.ProcessExit += (_, _) => RunLife.StopAllAndWait(20000); _ = Dashboard.Run(liveIp, IntArg(a, "--dash-port", 8080), IntArg(a, "--secs", 86400), false); }
    Console.WriteLine($"[console] http://localhost:{IntArg(a, "--port", 8088)}/  · dữ liệu {dir}  · {(liveIp != null ? "TỦ THẬT " + liveIp + " (lệnh qua E-STOP)" : "MÔ PHỎNG (không điều khiển phần cứng)")}");
    Console.WriteLine(needAuth ? "[console] có đăng nhập — lần đầu mở trang sẽ tạo tài khoản quản trị (users.json chỉ lưu hash)."
                               : "[console] --no-auth: KHÔNG đăng nhập, mọi người dùng trên máy này có quyền Admin.");
    using var cts = RunLife.UntilIdleAfter(IntArg(a, "--secs", 86400));   // hết giờ mà còn lần chạy pack -> không thoát giữa chừng
    {   // cổng nhận job của RB-WMS (hợp đồng e09): cấu hình trên giao diện (Cài đặt → Kết nối WMS) được ưu tiên; chưa khai thì lấy tham số dòng lệnh
        RbConsole.WmsCfg? wargs = null;
        if (a.Contains("--wms-port"))
        {
            wargs = new RbConsole.WmsCfg { Enabled = true, Bind = ArgVal(a, "--wms-bind") ?? "localhost", Port = IntArg(a, "--wms-port", 8090), Key = ArgVal(a, "--wms-key") ?? "" };
            foreach (var kv in (ArgVal(a, "--bin-map") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            { var p2 = kv.Split('='); if (p2.Length == 2 && int.TryParse(p2[1], out int bch)) wargs.BinMap[p2[0].Trim()] = bch; }
        }
        con.WmsApply(wargs);
    }
    await con.Serve(IntArg(a, "--port", 8088), cts.Token);
    RunLife.StopAllAndWait(20000);
    return 0;
}
if (a.Contains("--wizard"))
{
    int i = a.IndexOf("--wizard");
    string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-wizard");
    var wz = new Wizard(dir);
    Console.WriteLine($"[wizard] http://localhost:{IntArg(a, "--port", 8092)}/  · lưu {dir}");
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(IntArg(a, "--secs", 300)));
    await wz.Serve(IntArg(a, "--port", 8092), cts.Token);
    return 0;
}
if (a.Contains("--flow-editor"))
{
    int i = a.IndexOf("--flow-editor");
    string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-flows");
    return await FlowEditorServe(dir, IntArg(a, "--port", 8091), IntArg(a, "--secs", 300));
}
if (a.Contains("--wms"))
{
    int i = a.IndexOf("--wms");
    string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-his");
    int ki = a.IndexOf("--key");
    string? key = ki >= 0 && ki + 1 < a.Count ? a[ki + 1] : null;
    int ui = a.IndexOf("--users");
    string? usersFile = ui >= 0 && ui + 1 < a.Count ? a[ui + 1] : null;
    int bi = a.IndexOf("--bind"); string bind = bi >= 0 && bi + 1 < a.Count ? a[bi + 1] : "localhost";
    int mi = a.IndexOf("--bin-map"); string? binMap = mi >= 0 && mi + 1 < a.Count ? a[mi + 1] : null;
    return await WmsServe(dir, IntArg(a, "--port", 8090), key, IntArg(a, "--secs", 120), usersFile, bind, binMap);
}
if (a.Contains("--run-demo"))        // phải kiểm TRƯỚC --dashboard (dùng --dashboard làm cờ con)
{
    int i = a.IndexOf("--run-demo");
    string dir = i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-his");
    return await RunDemo(dir, a.Contains("--dashboard"), IntArg(a, "--port", 8080), IntArg(a, "--secs", 60));
}
if (a.Contains("--dashboard"))
{
    string? ip = IpArg(a);
    bool demo = a.Contains("--demo") || ip is null;
    return await Dashboard.Run(ip, IntArg(a, "--port", 8080), IntArg(a, "--secs", 120), demo);
}
if (a.Contains("--p1demo")) return P1Demo();
if (a.Contains("--p2demo")) return P2Demo();
if (a.Contains("--his-demo"))
{
    int i = a.IndexOf("--his-demo");
    return HisDemo(i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-his"));
}
if (a.Contains("--his"))
{
    int i = a.IndexOf("--his");
    return HisList(i + 1 < a.Count && !a[i + 1].StartsWith("--") ? a[i + 1] : Path.Combine(Path.GetTempPath(), "rb-his"));
}
if (a.Contains("--flow"))
{
    int i = a.IndexOf("--flow");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --flow <flow.json>"); return 1; }
    return FlowRun(a[i + 1]);
}
if (a.Contains("--bms-profile"))
{
    int i = a.IndexOf("--bms-profile");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --bms-profile <profile.json> [--dbc <file>]"); return 1; }
    int d = a.IndexOf("--dbc");
    return ShowProfile(a[i + 1], d >= 0 && d + 1 < a.Count ? a[d + 1] : null);
}
if (a.Contains("--gdbmod"))
{
    int i = a.IndexOf("--gdbmod");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --gdbmod <gdb-hex.txt>"); return 1; }
    return GdbMod(a[i + 1]);
}
if (a.Contains("--gdbhist"))
{
    int i = a.IndexOf("--gdbhist");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --gdbhist <gdb-hex.txt>"); return 1; }
    return GdbHist(a[i + 1]);
}
if (a.Contains("--dbc"))
{
    int i = a.IndexOf("--dbc");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --dbc <file.dbc>"); return 1; }
    return DbcList(a[i + 1]);
}
if (a.Contains("--parse"))
{
    int i = a.IndexOf("--parse");
    if (i + 1 >= a.Count) { Console.WriteLine("dùng: --parse <udp-raw.bin>"); return 1; }
    return ParseFile(a[i + 1]);
}
if (a.Contains("--gdbprobe"))
    return GdbProbe(IpArg(a) ?? "192.168.1.20");
if (a.Contains("--monitor"))
    return await Monitor(IpArg(a) ?? "192.168.1.20", IntArg(a, "--secs", 15));
Console.WriteLine("dùng: --selftest | --console [dir] [--port N] |--run-demo [dir] [--dashboard] | --wms [dir] [--port N] [--key K] [--users <f>] | --auth-hash <name> <role> <pass> [f] | --flow-editor [dir] [--port N] | --p1demo | --p2demo | --flow <json> | --his [dir] | --his-demo [dir] | --dbc <file> | --bms-profile <json> [--dbc <f>] | --gdbhist <file> | --gdbmod <file> | --parse <bin> | --monitor <ip> [--secs N] | --dashboard [--monitor <ip>] [--demo] [--port N] [--secs N] | --rig-do-walk [--secs N]");
return 0;
