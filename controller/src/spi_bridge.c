/*
 * spi_bridge.c — parse khung SPI (OS-free) + spidev (Linux). CLEAN-ROOM (Red-Blue).
 */
#include "spi_bridge.h"
#include <string.h>

/* CRC phải khớp firmware-bridge (rb_crc16). Khai báo lại ở đây cho controller. */
static uint16_t crc16_ccitt(const uint8_t *buf, uint32_t len) {
    uint16_t crc = 0xFFFF;
    for (uint32_t i = 0; i < len; i++) {
        crc ^= (uint16_t)buf[i] << 8;
        for (int b = 0; b < 8; b++)
            crc = (crc & 0x8000) ? (uint16_t)((crc << 1) ^ 0x1021) : (uint16_t)(crc << 1);
    }
    return crc;
}

bool bms_update_from_frame(const spi_status_frame_t *f, bms_state_t bms[NUM_CHAN], uint32_t now_ms) {
    if (f->magic != SPI_PROTO_MAGIC || f->ver != SPI_PROTO_VER) return false;
    if (f->sig_count > SPI_MAX_SIGNALS) return false;
    /* kiểm CRC: vùng từ đầu tới hết sigs[sig_count], với trường crc16 = 0 khi tính */
    spi_status_frame_t tmp = *f;
    uint32_t span = (uint32_t)((uint8_t *)&tmp.sigs[tmp.sig_count] - (uint8_t *)&tmp);
    uint16_t rx = tmp.crc16; tmp.crc16 = 0;
    if (crc16_ccitt((const uint8_t *)&tmp, span) != rx) return false;

    for (uint16_t k = 0; k < f->sig_count; k++) {
        const spi_sig_t *s = &f->sigs[k];
        if (s->ch >= NUM_CHAN) continue;
        bms_state_t *b = &bms[s->ch];
        bool valid = (s->flags & DBC_FLAG_VALID) && !(s->flags & DBC_FLAG_STALE);
        switch (s->sig_id) {
            case PS_PACK_V:    b->pack_v = s->value; break;
            case PS_PACK_I:    b->pack_i = s->value; break;
            case PS_SOC:       b->soc = s->value; break;
            case PS_TMAX:      b->max_temp = s->value; break;
            case PS_CCL:       b->ccl = s->value; break;
            case PS_DCL:       b->dcl = s->value; break;
            case PS_ISO_KOHM:  b->iso_kohm = s->value; break;
            case PS_CHG_ALLOW: b->charge_allowed = (s->value != 0.0f); break;
            case PS_DIS_ALLOW: b->discharge_allowed = (s->value != 0.0f); break;
            case PS_FAULT_FLAGS: b->fault_flags = (uint16_t)s->value; break;
            case PS_HV_STATUS: b->hv_status = (uint8_t)s->value; break;
            case PS_HEARTBEAT: {
                uint8_t hb = (uint8_t)s->value;
                if (hb != b->last_hb) { b->last_hb = hb; b->heartbeat = hb; b->last_update_ms = now_ms; }
            } break;
            default: break;
        }
        /* valid tổng hợp: cập nhật theo các signal tới hạn */
        if (s->sig_id == PS_PACK_V || s->sig_id == PS_PACK_I)
            b->valid = valid;
    }
    for (int ch = 0; ch < NUM_CHAN; ch++)
        bms[ch].online = ((uint32_t)(now_ms - bms[ch].last_update_ms) < BMS_HB_TIMEOUT_MS);
    return true;
}

/* ===== Linux spidev ===== */
#ifdef __linux__
#include <fcntl.h>
#include <unistd.h>
#include <sys/ioctl.h>
#include <linux/spi/spidev.h>

int spi_bridge_open(const char *dev, uint32_t hz) {
    int fd = open(dev, O_RDWR);
    if (fd < 0) return -1;
    uint8_t mode = SPI_MODE_0, bits = 8;
    ioctl(fd, SPI_IOC_WR_MODE, &mode);
    ioctl(fd, SPI_IOC_WR_BITS_PER_WORD, &bits);
    ioctl(fd, SPI_IOC_WR_MAX_SPEED_HZ, &hz);
    return fd;
}
int spi_bridge_read(int fd, spi_status_frame_t *out) {
    static uint8_t txbuf[sizeof(spi_status_frame_t)];
    struct spi_ioc_transfer tr;
    memset(&tr, 0, sizeof(tr));
    tr.tx_buf = (unsigned long)txbuf;
    tr.rx_buf = (unsigned long)out;
    tr.len = sizeof(spi_status_frame_t);
    return ioctl(fd, SPI_IOC_MESSAGE(1), &tr) < 0 ? -1 : 0;
}
void spi_bridge_close(int fd) { if (fd >= 0) close(fd); }
#endif
