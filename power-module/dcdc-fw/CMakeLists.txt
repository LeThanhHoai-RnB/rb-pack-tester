# dcdc-fw — firmware điều khiển DC/DC (phần OS-free test được trên PC). CLEAN-ROOM (Red-Blue)
cmake_minimum_required(VERSION 3.10)
project(rb_dcdc C)
set(CMAKE_C_STANDARD 11)
add_compile_options(-Wall -Wextra)
include_directories(inc)

# unit-test vòng điều khiển (mô phỏng sạc pin)
add_executable(test_control test/test_control.c src/control_loop.c)
target_link_libraries(test_control m)

enable_testing()
add_test(NAME dcdc_control COMMAND test_control)

# Lưu ý: firmware thật cho MCU (HRTIM/ADC/CAN) build trong STM32CubeIDE,
# dùng control_loop.c + comm_proto.c + glue HAL (xem README).
