cmake_minimum_required(VERSION 3.20)
project(rb-pack-tester C ASM)

# ---------------------------------------------------------------------------
# Clean-room "module cầu" firmware skeleton (STM32G4, bare-metal)
# Build:  cmake -B build -DCMAKE_TOOLCHAIN_FILE=cmake/arm-none-eabi-toolchain.cmake
#         cmake --build build
# ---------------------------------------------------------------------------

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_C_EXTENSIONS OFF)

set(MCU_FLAGS -mcpu=cortex-m4 -mthumb -mfloat-abi=soft)

add_executable(${PROJECT_NAME}
  startup/startup_stm32g4.s
  src/main.c
  src/dbc_engine.c
  src/can_bridge.c
  src/safety.c
  src/db_self_test.c
)

target_include_directories(${PROJECT_NAME} PRIVATE inc generated test)

target_compile_options(${PROJECT_NAME} PRIVATE
  ${MCU_FLAGS}
  -ffunction-sections -fdata-sections
  -ffreestanding
  -Wall -Wextra
)

target_link_options(${PROJECT_NAME} PRIVATE
  ${MCU_FLAGS}
  --specs=nano.specs --specs=nosys.specs
  -T ${CMAKE_SOURCE_DIR}/linker/STM32G474VETx.ld
  -Wl,--gc-sections -Wl,-Map=${PROJECT_NAME}.map
)

# Post-build: produce .bin/.hex + print size
add_custom_command(TARGET ${PROJECT_NAME} POST_BUILD
  COMMAND ${CMAKE_OBJCOPY} -O binary $<TARGET_FILE:${PROJECT_NAME}> ${PROJECT_NAME}.bin
  COMMAND ${CMAKE_OBJCOPY} -O ihex   $<TARGET_FILE:${PROJECT_NAME}> ${PROJECT_NAME}.hex
  COMMAND ${CMAKE_SIZE} $<TARGET_FILE:${PROJECT_NAME}>
  VERBATIM
)
