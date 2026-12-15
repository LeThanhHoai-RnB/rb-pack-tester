/* dcd_types.h - kieu du lieu chung cua phan mem dieu khien tang DC/DC hai chieu KHONG cach ly (bus 880 V <-> pack), Red-Blue, clean-room.
 * Lop "core" la C99 thuan, KHONG phu thuoc phan cung: bien dich duoc cho may tinh (kiem chung) va cho STM32G474.
 * Cau hinh mach luc CHUA CHOT (1-phan-cung/01-phuong-an-cau-hinh.md, cho anh Hoai chon). Ma ho tro hai nhanh:
 *   DCD_TOPO_STK (phuong an B, phan cung de xuat): hai bo ha ap xep chong, bo A tren nua bus tren (cuon LA o cuc pack+),
 *                bo B tren nua bus duoi (cuon LB o cuc pack-); ap pack = Vo1 + Vo2; diem giua M RIENG cua kenh.
 *   DCD_TOPO_PAR (phuong an A): n nhanh 2 muc song song xen ke, moi nhanh mot cuon cam, cuc am pack = DC-.
 * Phuong an C (tu bay) KHONG duoc ho tro.
 * BAN DE KY SU XEM XET - chua phai ban nap chip. */
#ifndef DCD_TYPES_H
#define DCD_TYPES_H

#include <stdint.h>

#define DCD_FCTRL_HZ    32000.0f                 /* ngat dieu khien: lay mau + cap nhat duty 2 lan moi chu ky dong cat 16 kHz */
#define DCD_TC          (1.0f / DCD_FCTRL_HZ)
#define DCD_SLOW_DIV    32u                      /* 32 kHz / 32 = tac vu cham 1 kHz */
#define DCD_NPH_MAX     4u                       /* so cuon cam toi da (PAR: 1..4 nhanh; STK: luon 2) */

#define DCD_TOPO_PAR    0u
#define DCD_TOPO_STK    1u

/* ---- thu tu kenh ADC nhanh (lay mau dong bo PWM) ---- */
enum {
    DCD_ADC_IL1 = 0, DCD_ADC_IL2, DCD_ADC_IL3, DCD_ADC_IL4,   /* dong cuon cam (STK: IL1 = LA, IL2 = LB), duong = chieu sac pack */
    DCD_ADC_VBP, DCD_ADC_VBN,                    /* ap nua bus tren (DC+ - M) va duoi (M - DC-), SAU contactor bus KB */
    DCD_ADC_VO1,                                 /* STK: ap tu ra nua tren (pack+ - M);  PAR: ap tu ra (pack+ - pack-) */
    DCD_ADC_VO2,                                 /* STK: ap tu ra nua duoi (M - pack-);  PAR: khong dung */
    DCD_ADC_VPACK,                               /* ap phia pack cua contactor KP (kenh luong cuc: do duoc nguoc cuc) */
    DCD_ADC_IPACK,                               /* dong ra pack, cam bien rieng (tuy chon, tham so ipack_fitted), duong = sac */
    DCD_ADC_VBIN,                                /* ap bus TRUOC contactor KB (tuy chon, tham so vbin_fitted) */
    DCD_ADC_FAST_N
};

typedef struct {
    float il[DCD_NPH_MAX];
    float v1, v2;          /* nua bus tren, duoi (sau KB) */
    float vo1, vo2;        /* nua tu ra tren, duoi (PAR: vo1 = vout, vo2 = 0) */
    float vout;            /* ap tu ra tong, phia bo bien doi cua KP */
    float vpack;           /* ap phia pack cua KP, co dau */
    float ipack;           /* cam bien dong pack rieng (0 neu khong lap) */
    float vbin;            /* ap bus truoc KB (0 neu khong lap) */
    float i_out;           /* dong ra tinh tu cam bien cuon cam: PAR = tong cac nhanh; STK = (iLA + iLB) / 2 */
} dcd_meas_t;

/* ---- trang thai may (ten theo 0-he-thong/01-giao-dien.md muc 2.3) ---- */
typedef enum {
    DCD_ST_INIT        = 0,   /* tu kiem, chuan offset ADC */
    DCD_ST_STANDBY     = 1,   /* cho lenh Run, moi contactor mo */
    DCD_ST_PRECHG_BUS  = 2,   /* nap mem tu vao qua KBP, dong KB */
    DCD_ST_STANDBY_BUS = 3,   /* KB dong, tu vao da co ap bus; cho lenh Connect */
    DCD_ST_PRECHG_PACK = 4,   /* kiem cuc tinh / cua so ap / dinh tiep diem, khop ap (hoac cho pack tu tien nap), dong KP-, KP+ */
    DCD_ST_CONNECTED   = 5,   /* da noi pack, khoa xung (nghi / do OCV) */
    DCD_ST_RUN         = 6,   /* phat xung: sac / xa theo lenh */
    DCD_ST_STOPPING    = 7,   /* ha dong ve 0 theo doc, khoa xung */
    DCD_ST_DISCONNECT  = 8,   /* cho dong ve 0, mo KP+, KP-, kiem tiep diem phu */
    DCD_ST_DISCHARGE   = 9,   /* xa tu ra (day ve bus / dien tro); neu Run = 0: mo KB, xa tu vao */
    DCD_ST_FAULT       = 10   /* loi chot, cho lenh xoa */
} dcd_state_t;

/* ---- ma loi (bit n trong bitmap 32 bit = ma n) ---- */
typedef enum {
    DCD_F_NONE = 0,
    DCD_F_EPO = 1,            /* mat EPO_OK: khoa xung roi mo ro-le NGAY (khong cho dong ve 0) */
    DCD_F_HW_TRIP = 2,        /* chot cung da cat (qua dong pha / qua ap ngo ra / qua ap bus / driver) */
    DCD_F_SW_OC = 3,          /* qua dong pha tuc thoi (phan mem, du phong cho bo so sanh cung) */
    DCD_F_OUT_OC = 4,         /* qua dong tong ra pack */
    DCD_F_PACK_SHORT = 5,     /* ngan mach phia pack: ap ngo ra sup dot ngot khi dang chay */
    DCD_F_PACK_OV = 6,
    DCD_F_PACK_UV = 7,
    DCD_F_REVERSE = 8,        /* pack dau nguoc cuc */
    DCD_F_BUS_OV = 9,
    DCD_F_BUS_UV = 10,        /* bus thap, hoac bus khong con cao hon pack (di-ot than se dan tu pack len bus) */
    DCD_F_NP_IMBAL = 11,      /* lech diem giua: hai nua bus, hoac hai nua tu ra (STK) */
    DCD_F_OVERTEMP = 12,
    DCD_F_NTC = 13,
    DCD_F_INTERLOCK = 14,     /* khoa lien dong dau noi pack ho khi dang noi / dang chay (F-23) */
    DCD_F_KPOS_FB = 15,       /* tiep diem phu KP+ khong khop lenh (dinh / khong dong / dut day) */
    DCD_F_KNEG_FB = 16,
    DCD_F_PRECHG = 17,        /* tien nap phia pack that bai / qua thoi gian (ca hai kieu) */
    DCD_F_PACK_WINDOW = 18,   /* ap pack truoc khi dong nam ngoai cua so tram khai bao (sai pack / khong co pack) */
    DCD_F_CAN_TIMEOUT = 19,
    DCD_F_SENSOR_I = 20,      /* cam bien dong khong khop nhau: STK iLA vs iLB (cung mot dong DC), va vs cam bien dong pack neu lap */
    DCD_F_SENSOR_V = 21,      /* ap ngo ra khong khop ap pack khi da dong, hoac khong khop mo hinh duty x Vbus */
    DCD_F_PH_IMBAL = 22,      /* PAR: dong cac nhanh lech nhau (mot nhanh chet / driver hong) */
    DCD_F_SELFTEST = 23,      /* tu kiem / offset ADC loi, hoac dia chi DIP = 0 */
    DCD_F_I_NOT_OFF = 24,     /* da khoa xung ma dong khong tat (nghi van chap, F-03): mo contactor NGAY, cam chay lai */
    DCD_F_TASK_OVERRUN = 25,
    DCD_F_WELD = 26,          /* nghi dinh tiep diem (kiem bang DIEN AP, khong chi tiep diem phu): tu bam ap khi contactor dang lenh mo */
    DCD_F_OVERLOAD = 27,      /* dong qua dinh muc lien tuc keo dai */
    DCD_F_DISCHARGE = 28,     /* tu khong xa duoi 60 V trong thoi gian cho phep */
    DCD_F_BUS_NOT_READY = 29, /* dang noi pack ma khong con mo-dun AC->DC nao Ready */
    DCD_F_KB_FB = 30,         /* tiep diem phu KB khong khop lenh */
    DCD_F_PRECHG_BUS = 31     /* nap mem tu vao that bai / qua thoi gian */
} dcd_fault_t;

#define DCD_FBIT(code)   (1u << (uint32_t)(code))

/* Loi KHONG khan cap (qua nhiet, NTC, qua tai, ap pack lech cham, thap ap bus cham, mat lenh, lech nhanh): neu dang phat xung thi
 * HA DONG VE 0 THEO DOC truoc (toi da soft_ramp_ms) roi moi khoa xung va bao loi, de khong dat buoc tai len bus (D-07, diem ho H2).
 * Phan loai theo NGUON phat hien trong dcd_prot_slow (bien "soft"); danh sach day du + ly do: 02-bao-ve.md. */
/* Loi cam chay lai (F-03, F-10, F-12): FaultReset khong xoa duoc; chi mat khi tat nguon dieu khien sau khi da sua. */
#define DCD_F_LOCKOUT_MASK (DCD_FBIT(DCD_F_WELD) | DCD_FBIT(DCD_F_I_NOT_OFF))

/* ---- canh bao ---- */
#define DCD_W_TEMP_DERATE     (1u << 0)
#define DCD_W_BUS_NOT_READY   (1u << 1)   /* chua co mo-dun AC->DC nao bao Ready / bus chua du ap */
#define DCD_W_START_INHIBIT   (1u << 2)
#define DCD_W_NO_LIMITS       (1u << 3)   /* chua co / da mat ban tin Lim cua tram (dang chay: giu nguong cuoi) */
#define DCD_W_CMD_RANGE       (1u << 4)
#define DCD_W_RESTART_WAIT    (1u << 5)
#define DCD_W_FAN_FAIL        (1u << 6)   /* quat khong quay: giam dong (Q2-4), khong khoa xung */
#define DCD_W_FF_LOST_SEEN    (1u << 7)   /* mot mo-dun AC->DC bao mat bu tai: dang chay doc cong suat thap */
#define DCD_W_ACDC_LOST       (1u << 8)   /* mat ban tin Diag cua mo-dun AC->DC dang Ready: tu ha doc (an toan) */
#define DCD_W_BUS_DERATE      (1u << 9)   /* dang bop cong suat vi ap bus lech */
#define DCD_W_OPEN_LOADED     (1u << 10)  /* da mo contactor khi dong chua ve 0 (het thoi gian cho) */
#define DCD_W_SENSOR_BUS      (1u << 11)  /* ap bus tu do lech voi ap bus mo-dun AC->DC bao qua CAN */
#define DCD_W_SHARE_MISMATCH  (1u << 12)  /* ghep song song: dong kenh nay lech dong kenh ban (F-25) */
#define DCD_W_HW_OC           (1u << 13)  /* nguyen nhan chot cung: qua dong */
#define DCD_W_HW_OV           (1u << 14)  /* nguyen nhan chot cung: qua ap */
#define DCD_W_HW_DRV          (1u << 15)  /* nguyen nhan chot cung: driver */

/* ---- ngo vao so ---- */
#define DCD_DI_EPO_OK    (1u << 0)   /* 1 = vong dung khan cap kin */
#define DCD_DI_KPOS_AUX  (1u << 1)   /* 1 = KP+ dong */
#define DCD_DI_KNEG_AUX  (1u << 2)
#define DCD_DI_KB_AUX    (1u << 3)
#define DCD_DI_OC_FLT    (1u << 4)   /* 1 = bo so sanh qua dong dang bao */
#define DCD_DI_OV_FLT    (1u << 5)
#define DCD_DI_DRV_FLT   (1u << 6)
#define DCD_DI_LATCHED   (1u << 7)
#define DCD_DI_ILOCK_OK  (1u << 8)   /* 1 = khoa lien dong dau noi pack kin (F-23) */

/* ---- ngo ra so ---- */
#define DCD_DO_KPOS      (1u << 0)   /* KP+: contactor cuc duong phia pack */
#define DCD_DO_KNEG      (1u << 1)   /* KP-: contactor cuc am phia pack */
#define DCD_DO_KB        (1u << 2)   /* KB: contactor phia bus */
#define DCD_DO_KBP       (1u << 3)   /* KBP: nhanh nap mem (dien tro) song song KB */
#define DCD_DO_DIS_OUT   (1u << 4)   /* dien tro xa tu ra (neu mach co ro-le xa; khong co thi bo trong) */
#define DCD_DO_DIS_IN    (1u << 5)   /* dien tro xa tu vao */
#define DCD_DO_FLT_RST   (1u << 6)   /* 1 = dang keo xoa chot cung */
#define DCD_DO_LED_RUN   (1u << 7)
#define DCD_DO_LED_FLT   (1u << 8)
#define DCD_DO_KP_ALL    (DCD_DO_KPOS | DCD_DO_KNEG)
#define DCD_DO_K_ALL     (DCD_DO_KPOS | DCD_DO_KNEG | DCD_DO_KB | DCD_DO_KBP)

/* ---- che do lenh (ban tin Cmd) ---- */
#define DCD_MODE_IDLE    0u
#define DCD_MODE_CC      1u
#define DCD_MODE_CV      2u
#define DCD_MODE_CP      3u

/* ---- khau dang gioi han lenh dong (bao ra CAN) ---- */
#define DCD_LIM_CV       (1u << 0)
#define DCD_LIM_CP       (1u << 1)
#define DCD_LIM_I        (1u << 2)   /* gioi han dong cua tram / cua phan cung / giam theo nhiet */
#define DCD_LIM_SLEW     (1u << 3)
#define DCD_LIM_BUS      (1u << 4)
#define DCD_LIM_ZERO     (1u << 5)   /* dang bi ep ve 0 (dung / bus chua san sang) */

static inline float dcd_clampf(float x, float lo, float hi) { return x < lo ? lo : (x > hi ? hi : x); }
static inline float dcd_absf(float x) { return x < 0.0f ? -x : x; }
static inline float dcd_maxf(float a, float b) { return a > b ? a : b; }
static inline float dcd_minf(float a, float b) { return a < b ? a : b; }

#endif
