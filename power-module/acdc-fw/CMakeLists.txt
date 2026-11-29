# acdc-fw — firmware điều khiển AC/DC PFC (phần OS-free test được trên PC). CLEAN-ROOM (Red-Blue)
cmake_minimum_required(VERSION 3.10)
project(rb_acdc C)
set(CMAKE_C_STANDARD 11)
add_compile_options(-Wall -Wextra)
include_directories(inc)

add_executable(test_pfc test/test_pfc.c src/pfc_control.c)
target_link_libraries(test_pfc m)

enable_testing()
add_test(NAME pfc_voc COMMAND test_pfc)

# Firmware thật cho MCU: pfc_control.c + glue HAL (HRTIM 3-pha/ADC đồng bộ/PWM fault).
