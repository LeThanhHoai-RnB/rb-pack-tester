# rb-controller (Linux SBC) — CLEAN-ROOM (Red-Blue)
cmake_minimum_required(VERSION 3.10)
project(rb_controller C)
set(CMAKE_C_STANDARD 11)
add_compile_options(-Wall -Wextra)

include_directories(inc ../firmware-bridge/inc)

# App controller (chỉ build trên Linux vì dùng spidev)
add_executable(rb_controller
    src/main.c
    src/step_engine.c
    src/spi_bridge.c
    src/host_server.c
    src/gpio_util.c
    src/relay_ctrl.c
    src/power_ctrl.c
    src/safety.c
    src/safety_supervisor.c
    src/safety_io.c)

# Unit-test safety supervisor (OS-free)
add_executable(test_safety test/test_safety.c src/safety_supervisor.c)
add_test(NAME safety COMMAND test_safety)

# Unit-test parser wire profile (OS-free)
add_executable(test_wire
    test/test_wire.c
    src/host_server.c
    src/step_engine.c)
add_test(NAME wire_parse COMMAND test_wire)

# Unit-test step engine (chạy mọi nền) — dùng main riêng trong test
add_executable(test_step
    test/test_step.c
    src/step_engine.c)

enable_testing()
add_test(NAME step_engine COMMAND test_step)
