"""
proto.py — Giao thức TCP host<->controller (khớp controller/inc/host_proto.h).
CLEAN-ROOM (Red-Blue). Thuần struct, không phụ thuộc gì ngoài stdlib.
"""
import struct

MAGIC = 0x5248          # 'RH'
VER   = 1
PORT_CMD  = 7001
PORT_TELE = 7002

HT_PING         = 0
HT_LOAD_PROFILE = 1
HT_START        = 2
HT_STOP         = 3
HT_TELEMETRY    = 0x80

# ---- loại bước (khớp step_type_t) ----
STEP_CC, STEP_CV, STEP_CP, STEP_REST, STEP_LOOP, STEP_END = range(6)
STEP_NAME = {STEP_CC:"CC",STEP_CV:"CV",STEP_CP:"CP",STEP_REST:"REST",STEP_LOOP:"LOOP",STEP_END:"END"}

_HDR = struct.Struct("<HBBH")          # magic, ver, type, len
# wire 1 step: type u8, target f, v_cutoff f, i_cutoff f, duration_ms u32, loop_to i16, loop_count i16
_STEP = struct.Struct("<BfffIhh")      # 21 bytes
# telemetry record (khớp tele_rec_t packed): BBh 6f 3B i
_TELE = struct.Struct("<BBh6f3Bi")     # 35 bytes

def frame(msg_type, payload=b""):
    return _HDR.pack(MAGIC, VER, msg_type, len(payload)) + payload

def parse_header(buf):
    if len(buf) < _HDR.size: return None
    magic, ver, t, ln = _HDR.unpack_from(buf, 0)
    if magic != MAGIC or ver != VER: raise ValueError("bad header")
    return t, ln, _HDR.size

# ---- profile ----
def pack_profile(ch, steps):
    """steps: list dict {type,target,v_cutoff,i_cutoff,duration_ms,loop_to,loop_count}"""
    body = struct.pack("<BB", ch, len(steps))
    for s in steps:
        body += _STEP.pack(s.get("type",STEP_CC), s.get("target",0.0),
                           s.get("v_cutoff",0.0), s.get("i_cutoff",0.0),
                           s.get("duration_ms",0), s.get("loop_to",0), s.get("loop_count",0))
    return frame(HT_LOAD_PROFILE, body)

def cmd_start(ch): return frame(HT_START, struct.pack("<B", ch))
def cmd_stop(ch):  return frame(HT_STOP,  struct.pack("<B", ch))
def cmd_ping():    return frame(HT_PING)

# ---- telemetry ----
TELE_FIELDS = ("ch","state","err","pack_v","pack_i","soc","max_temp",
               "meas_v","meas_i","online","valid","hv","step_idx")

def parse_telemetry(payload):
    """payload = N * tele_rec_t -> list dict"""
    out = []
    n = len(payload) // _TELE.size
    for k in range(n):
        vals = _TELE.unpack_from(payload, k*_TELE.size)
        out.append(dict(zip(TELE_FIELDS, vals)))
    return out

STATE_NAME = {0:"IDLE",1:"WAKE_BMS",2:"WAIT_BMS",3:"PRECHARGE",4:"CLOSE_MAIN",
              5:"RUN",6:"STEP_DONE",7:"SAFE_STOP",8:"DONE",9:"ERROR"}
ERR_NAME = {0:"none",101:"BMS timeout",102:"HV not ready",103:"precharge fail",
            104:"contactor fb",105:"EPO",106:"over V",107:"over I",108:"over temp",109:"meas fail"}
