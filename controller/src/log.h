#ifndef RB_LOG_H
#define RB_LOG_H
/* Logging tối giản cho controller (không phụ thuộc syslog). */
#include <stdio.h>

#define RB_LOG(level, fmt, ...) \
    do { fprintf(stderr, "[%s] " fmt "\n", level, ##__VA_ARGS__); } while (0)

#define RB_LOG_INFO(fmt, ...)  RB_LOG("INFO",  fmt, ##__VA_ARGS__)
#define RB_LOG_WARN(fmt, ...)  RB_LOG("WARN",  fmt, ##__VA_ARGS__)
#define RB_LOG_ERROR(fmt, ...) RB_LOG("ERROR", fmt, ##__VA_ARGS__)

#endif /* RB_LOG_H */
