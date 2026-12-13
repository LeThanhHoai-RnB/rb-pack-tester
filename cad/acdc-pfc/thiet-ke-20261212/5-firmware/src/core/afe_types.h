/* afe_types.h - kieu du lieu chung cua phan mem dieu khien bo AC/DC 50 kW 3 muc NPC (Red-Blue, clean-room).
 * Lop "core" la C99 thuan, KHONG phu thuoc phan cung: bien dich duoc cho may tinh (kiem chung) va cho STM32G474.
 * BAN DE KY SU XEM XET - chua phai ban nap chip. */
#ifndef AFE_TYPES_H
#define AFE_TYPES_H

#include <stdint.h>

/* ---- tan so (chot trong 02-thong-so-va-tinh-toan.md) ---- */
#define AFE_FSW_HZ      16000.0f                 /* tan so dong cat */
#define AFE_FCTRL_HZ    32000.0f                 /* ngat dieu khien: 2 lan / chu ky song mang (dinh + day) */
#define AFE_TC          (1.0f / AFE_FCTRL_HZ)
#define AFE_SLOW_DIV    32u                      /* 32 kHz / 32 = tac vu cham 1 kHz */

#define AFE_TWO_PI      6.283185307f
#define AFE_SQRT3       1.732050808f

/* ---- thu tu kenh ADC nhanh (lay mau dong bo PWM) ---- */
enum {
    AFE_ADC_IA = 0, AFE_ADC_IB, AFE_ADC_IC,      /* dong cuon L1, duong = tu cau ra luoi */
    AFE_ADC_VGA, AFE_ADC_VGB, AFE_ADC_VGC,       /* ap pha luoi (sau cau chi, truoc K1) so voi trung tinh gia cua bo S */
    AFE_ADC_VDCP, AFE_ADC_VDCN,                  /* ap nua bus tren (DCP-NP) va duoi (NP-DCN) */
    AFE_ADC_IDC,                                 /* dong DC ra tang sau, duong = tai keo tu bus (chinh luu) */
    AFE_ADC_VOUT,                                /* ap cong DC sau K3/K4 */
    AFE_ADC_FAST_N
};

/* so do da doi ra don vi SI */
typedef struct {
    float ia, ib, ic;
    float vga, vgb, vgc;
    float v1, v2;          /* nua tren, nua duoi */
    float idc;
    float vout;
} afe_meas_t;

/* ---- trang thai may ---- */
typedef enum {
    AFE_ST_INIT      = 0,   /* tu kiem, chuan offset ADC */
    AFE_ST_STANDBY   = 1,   /* cho lenh, moi contactor mo, dien tro xa dang noi */
    AFE_ST_PRECHG_AC = 2,   /* K6 hut (ngat xa), K2 dong: nap bus qua 3 x 22 Ohm */
    AFE_ST_CLOSE_K1  = 3,   /* dong K1, cho tiep diem phu, mo K2 */
    AFE_ST_BUS_RAMP  = 4,   /* bat xung, nang bus theo doc len gia tri dat */
    AFE_ST_PRECHG_DC = 5,   /* K4 + K5: can bang voi bus DC chung qua 220 Ohm */
    AFE_ST_CLOSE_DC  = 6,   /* dong K3, mo K5 */
    AFE_ST_RUN       = 7,   /* chay: chinh luu / tra luoi */
    AFE_ST_STOPPING  = 8,   /* cho tai ve 0, khoa xung, mo K3/K4, mo K1 */
    AFE_ST_DISCHARGE = 9,   /* dong K6: xa bus qua 750 Ohm */
    AFE_ST_FAULT     = 10   /* loi chot, cho lenh xoa */
} afe_state_t;

/* ---- ma loi (bit n trong bitmap 32 bit = ma n) ---- */
typedef enum {
    AFE_F_NONE = 0,
    AFE_F_EPO = 1,            /* mat EPO_OK (vong dung khan cap ho) */
    AFE_F_HW_TRIP = 2,        /* chot cung da cat (qua dong +-190 A / qua ap 488.3 V nua bus / DESAT / driver chua san sang) */
    AFE_F_SW_OC = 3,          /* qua dong tuc thoi phan mem (du phong cho bo so sanh cung) */
    AFE_F_AC_OVERLOAD = 4,    /* dong hieu dung qua tai keo dai */
    AFE_F_GRID_OV = 5,
    AFE_F_GRID_UV = 6,
    AFE_F_GRID_OF = 7,
    AFE_F_GRID_UF = 8,
    AFE_F_GRID_UNBAL = 9,
    AFE_F_PHASE_LOSS = 10,
    AFE_F_PHASE_SEQ = 11,     /* nguoc thu tu pha */
    AFE_F_PLL_UNLOCK = 12,
    AFE_F_ISLAND = 13,        /* chong tach dao: ROCOF hoac nhay goc pha */
    AFE_F_BUS_OV = 14,
    AFE_F_BUS_UV = 15,
    AFE_F_NP_IMBAL = 16,      /* lech diem giua */
    AFE_F_OVERTEMP = 17,
    AFE_F_NTC = 18,           /* NTC ho / chap */
    AFE_F_FAN = 19,
    AFE_F_K1_FB = 20,         /* tiep diem phu K1 khong khop lenh (K1 dinh / khong dong / dut day K1_AUX) */
    AFE_F_KDC_FB = 21,        /* tiep diem phu K3/K4 khong khop lenh */
    AFE_F_SS_AC = 22,         /* nap mem AC that bai / qua thoi gian */
    AFE_F_BUS_RAMP = 23,      /* nang bus that bai / qua thoi gian */
    AFE_F_SS_DC = 24,         /* nap mem DC that bai / qua thoi gian */
    AFE_F_DISCHARGE = 25,     /* xa bus khong xuong duoi 60 V trong thoi gian cho phep */
    AFE_F_CAN_TIMEOUT = 26,   /* mat lenh tu bo dieu khien tram khi dang chay */
    AFE_F_SELFTEST = 27,      /* offset ADC ngoai dai / tu kiem luc khoi dong */
    AFE_F_ADDR = 28,          /* dia chi DIP khong hop le (0) */
    AFE_F_TASK_OVERRUN = 29,  /* tac vu cham khong chay kip / ngat dieu khien dung */
    AFE_F_DC_OC = 30,         /* qua dong DC */
    AFE_F_GRID_OV_FAST = 31   /* qua ap luoi tuc thoi */
} afe_fault_t;

#define AFE_FBIT(code)   (1u << (uint32_t)(code))

/* ---- canh bao (khong dung may) ---- */
#define AFE_W_TEMP_DERATE     (1u << 0)   /* nhiet cao: dang giam cong suat */
#define AFE_W_GRID_NOT_OK     (1u << 1)   /* luoi chua dat dieu kien khoi dong */
#define AFE_W_START_INHIBIT   (1u << 2)   /* co lenh chay nhung chua du dieu kien */
#define AFE_W_LOAD_SLEW       (1u << 3)   /* tai DC doi nhanh hon 10 MW/s (vi pham yeu cau 10b cua tang DC/DC) */
#define AFE_W_CMD_RANGE       (1u << 4)   /* lenh CAN ngoai dai, da bi kep */
#define AFE_W_RESTART_WAIT    (1u << 5)   /* dang cho nguoi dien tro nap truoc khi khoi dong lai */
#define AFE_W_I_LIMIT         (1u << 6)   /* dang cham gioi han dong */
#define AFE_W_HW_TRIP_GUESS_OC (1u << 7)  /* suy doan: chot cung cat do qua dong */
#define AFE_W_HW_TRIP_GUESS_OV (1u << 8)  /* suy doan: chot cung cat do qua ap nua bus */
#define AFE_W_NVM_DEFAULT     (1u << 9)   /* khong co ban tham so hop le trong flash: dang chay mac dinh, CHUA hieu chuan */
#define AFE_W_NVM_FAIL        (1u << 10)  /* ghi flash that bai */
#define AFE_W_PQ_BUS_LIMIT    (1u << 11)  /* che do P/Q: lenh P bi bop vi ap bus cham cua so cho phep */
#define AFE_W_PQ_CMD_LOST     (1u << 12)  /* mat ban tin PQCmd: lenh P, Q ve 0 */
#define AFE_W_HW_TRIP_DRV_A   (1u << 13)  /* chot cung cat, luc do DRV_FLT_A# dang bao loi (driver pha A: DESAT / UVLO) */
#define AFE_W_HW_TRIP_DRV_B   (1u << 14)
#define AFE_W_HW_TRIP_DRV_C   (1u << 15)
#define AFE_W_FF_LOST         (1u << 16)  /* bu tai (Hall DC) khong hop le / bi tat: tang DC/DC phai ha doc cong suat (yeu cau 10c). Chi co trong ban tin Diag */
/* bit 7 / 8 (HW_TRIP_GUESS_OC / OV): dat khi chan OC_FLT# / OV_FLT# bao loi luc chot cat, HOAC khi ngat suy doan tu so do */

/* ---- ngo vao so (tac vu cham) ---- */
#define AFE_DI_EPO_OK   (1u << 0)   /* 1 = vong EPO kin */
#define AFE_DI_K1_AUX   (1u << 1)   /* 1 = K1 dong */
#define AFE_DI_K3_AUX   (1u << 2)
#define AFE_DI_K4_AUX   (1u << 3)
/* duong bao loi cua mach bao ve cung (bo C, them 13/12/2026). Lop HAL da dao muc: 1 = DANG BAO LOI. Chi de chan doan. */
#define AFE_DI_OC_FLT   (1u << 4)   /* OC_FLT#  : bo so sanh qua dong +-190 A */
#define AFE_DI_OV_FLT   (1u << 5)   /* OV_FLT#  : bo so sanh qua ap nua bus */
#define AFE_DI_DRV_A    (1u << 6)   /* DRV_FLT_A# */
#define AFE_DI_DRV_B    (1u << 7)
#define AFE_DI_DRV_C    (1u << 8)
#define AFE_DI_LATCHED  (1u << 9)   /* FAULT_LATCHED: chot da cat (du phong cho ngo FLT cua HRTIM) */

/* ---- ngo ra so ---- */
#define AFE_DO_K1       (1u << 0)   /* contactor AC chinh */
#define AFE_DO_K2       (1u << 1)   /* ro-le nap mem AC */
#define AFE_DO_K3       (1u << 2)   /* contactor DC + */
#define AFE_DO_K4       (1u << 3)   /* contactor DC - */
#define AFE_DO_K5       (1u << 4)   /* ro-le nap mem DC (220 Ohm song song K3) */
#define AFE_DO_K6       (1u << 5)   /* ro-le xa THUONG MO (phuong an B, 13/12/2026): 1 = hut = NOI dien tro xa vao bus */
#define AFE_DO_FLT_RST  (1u << 6)   /* 1 = dang keo FLT_RST# (xoa chot cung) */
#define AFE_DO_DRV_RST  (1u << 7)   /* 1 = dang keo DRV_RST# (xoa loi driver) */
#define AFE_DO_LED_RUN  (1u << 8)
#define AFE_DO_LED_FLT  (1u << 9)

/* ---- che do chieu cong suat (lenh CAN) ---- */
typedef enum {
    AFE_MODE_BIDIR = 0,       /* hai chieu (mac dinh) */
    AFE_MODE_RECT_ONLY = 1,   /* chi chinh luu (luoi -> bus) */
    AFE_MODE_REGEN_ONLY = 2   /* chi tra luoi */
} afe_mode_t;

/* ---- ung dung (tham so app_mode) ---- */
typedef enum {
    AFE_APP_BUS = 0,          /* giu ap bus DC (bo sac / tram test pack): cong suat do tai phia DC quyet dinh */
    AFE_APP_PQ = 1            /* PCS bam luoi: nhan lenh P, Q; ap bus do nguon phia DC (tang DC/DC hoac pin) giu */
} afe_app_mode_t;

static inline float afe_clampf(float x, float lo, float hi) { return x < lo ? lo : (x > hi ? hi : x); }
static inline float afe_absf(float x) { return x < 0.0f ? -x : x; }
static inline float afe_maxf(float a, float b) { return a > b ? a : b; }
static inline float afe_minf(float a, float b) { return a < b ? a : b; }

#endif
