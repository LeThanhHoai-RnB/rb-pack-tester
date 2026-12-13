/* afe_nvm.h - bang tham so co ma so (doc/ghi qua CAN), he so hieu chuan, va dong goi de luu vao flash.
 *
 * - Moi tham so cho phep chinh co 1 ma 16 bit, kieu (float / uint32), gioi han duoi / tren. Tham so KHONG co trong bang
 *   (nguong bao ve cung, he so mach luc...) chi doi duoc bang cach bien dich lai - co chu y.
 * - Ban luu = dau 16 byte (dau hieu, phien ban, so muc, so thu tu, CRC32) + cac muc 8 byte (ma, kieu, gia tri).
 *   Muc co ma la hoac gia tri ngoai gioi han bi bo qua (giu mac dinh) -> firmware moi doc duoc ban luu cu va nguoc lai.
 * - Hai o luu A/B: ghi luan phien, o co CRC dung va so thu tu lon hon la o hien hanh -> mat dien luc ghi khong mat ban cu.
 * - Lop phan cung chi can: doc 2 o luc khoi dong (afe_nvm_pick + afe_nvm_load), va trong vong chinh
 *   goi afe_nvm_save_begin / ghi flash / afe_nvm_save_end. */
#ifndef AFE_NVM_H
#define AFE_NVM_H

#include "afe_types.h"

#define AFE_NVM_MAGIC       0x31504252u     /* "RBP1" */
#define AFE_NVM_FMT         1u
#define AFE_NVM_HDR         16u
#define AFE_NVM_MAX_BYTES   1024u
#define AFE_NVM_UNLOCK_KEY  0x52424346u     /* "FCBR": mo khoa ghi trong AFE_NVM_UNLOCK_MS */
#define AFE_NVM_UNLOCK_MS   60000u

#define AFE_PAR_F32         0u
#define AFE_PAR_U32         1u
#define AFE_PAR_FL_REINIT   1u              /* doi tham so nay phai khoi dong lai PLL (dinh muc luoi) */

/* ma lenh / ma tra loi cua kenh tham so tren CAN */
enum { AFE_PAR_OP_READ = 1, AFE_PAR_OP_WRITE = 2, AFE_PAR_OP_SAVE = 3, AFE_PAR_OP_DEFAULTS = 4, AFE_PAR_OP_UNLOCK = 5,
       AFE_PAR_OP_READ_IDX = 6, AFE_PAR_OP_INFO = 7 };
enum { AFE_PAR_OK = 0, AFE_PAR_E_ID = 1, AFE_PAR_E_RANGE = 2, AFE_PAR_E_BUSY = 3, AFE_PAR_E_LOCKED = 4, AFE_PAR_E_FAIL = 5,
       AFE_PAR_E_OP = 6 };

typedef struct {
    uint16_t id;
    uint8_t type;
    uint8_t flags;
    uint32_t off;           /* vi tri trong afe_app_t */
    float min, max;
} afe_par_desc_t;

typedef struct {
    uint32_t valid;         /* 1 = da nap duoc ban luu hop le luc khoi dong */
    uint32_t seq;           /* so thu tu cua ban luu hien hanh */
    uint32_t n_applied;     /* so muc da nhan tu ban luu */
    uint32_t n_rejected;    /* so muc bi bo (ma la / ngoai gioi han) */
    uint32_t dirty;         /* 1 = tham so trong RAM khac ban luu */
    uint32_t save_req;      /* 1 = cho lop phan cung ghi flash */
    uint32_t save_fail;     /* 1 = lan ghi gan nhat that bai */
    uint32_t unlock_ms;     /* con bao nhieu ms duoc phep ghi */
    volatile uint32_t reinit_req;   /* vong chinh dat, ngat (luc khoa xung) khoi dong lai PLL roi xoa */
} afe_nvm_t;

struct afe_app_s;

uint32_t afe_par_count(void);
const afe_par_desc_t *afe_par_desc(uint32_t idx);
const afe_par_desc_t *afe_par_find(uint32_t id);
int afe_par_get(const struct afe_app_s *a, uint32_t id, uint32_t *raw);
int afe_par_set(struct afe_app_s *a, uint32_t id, uint32_t raw);        /* chi kiem ma + gioi han, khong kiem trang thai */

uint32_t afe_crc32(const uint8_t *d, uint32_t n);
uint32_t afe_nvm_pack(const struct afe_app_s *a, uint8_t *buf, uint32_t max, uint32_t seq);   /* tra so byte (0 = khong du cho) */
int afe_nvm_check(const uint8_t *buf, uint32_t len, uint32_t *seq);                           /* 1 = ban luu hop le */
int afe_nvm_pick(const uint8_t *a, uint32_t la, const uint8_t *b, uint32_t lb);               /* 0 = o A, 1 = o B, -1 = khong o nao */
/* goi SAU afe_app_init va TRUOC khi bat ngat dieu khien; buf = 0 hoac ban hong -> giu mac dinh + canh bao NVM_DEFAULT */
uint32_t afe_nvm_load(struct afe_app_s *a, const uint8_t *buf, uint32_t len);
uint32_t afe_nvm_save_begin(struct afe_app_s *a, uint8_t *buf, uint32_t max);                 /* 0 = khong co gi de ghi */
void afe_nvm_save_end(struct afe_app_s *a, int ok);
void afe_nvm_slow(struct afe_app_s *a);                                                        /* moi ms */
/* xu ly 1 yeu cau tham so (8 byte) -> 8 byte tra loi; tra 1 neu co tra loi ngay, 0 neu tra loi sau (SAVE) */
int afe_par_request(struct afe_app_s *a, const uint8_t *req, uint8_t *rsp);

#endif
