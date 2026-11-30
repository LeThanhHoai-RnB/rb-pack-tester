/* Minimal Cortex-M4 startup for STM32G4 (rb-pack-tester)
 * Vector table + Reset_Handler (copies .data, zeroes .bss, calls main).
 */
.syntax unified
.cpu cortex-m4
.thumb

.global  g_pfnVectors
.global  Default_Handler

.section .isr_vector,"a",%progbits
.type g_pfnVectors, %object
g_pfnVectors:
  .word  _estack
  .word  Reset_Handler
  .word  NMI_Handler
  .word  HardFault_Handler
  .word  MemManage_Handler
  .word  BusFault_Handler
  .word  UsageFault_Handler
  .word  0
  .word  0
  .word  0
  .word  0
  .word  SVC_Handler
  .word  DebugMon_Handler
  .word  0
  .word  PendSV_Handler
  .word  SysTick_Handler
  /* IRQ0..IRQ19 placeholder — mở rộng theo part thực tế của anh */
  .word  Default_Handler   /* 0  */
  .word  Default_Handler   /* 1  */
  .word  Default_Handler   /* 2  */
  .word  Default_Handler   /* 3  */
  .word  Default_Handler   /* 4  */
  .word  Default_Handler   /* 5  */
  .word  Default_Handler   /* 6  */
  .word  Default_Handler   /* 7  */
  .word  Default_Handler   /* 8  */
  .word  Default_Handler   /* 9  */
  .word  Default_Handler   /* 10 */
  .word  Default_Handler   /* 11 */
  .word  Default_Handler   /* 12 */
  .word  Default_Handler   /* 13 */
  .word  Default_Handler   /* 14 */
  .word  Default_Handler   /* 15 */
  .word  Default_Handler   /* 16 */
  .word  Default_Handler   /* 17 */
  .word  Default_Handler   /* 18 */
  .word  Default_Handler   /* 19 */
.size g_pfnVectors, .-g_pfnVectors

.section .text.Reset_Handler
.weak Reset_Handler
.type Reset_Handler, %function
Reset_Handler:
  ldr   sp, =_estack

  /* Copy .data from flash (LOADADDR) to RAM */
  ldr   r0, =_sdata
  ldr   r1, =_edata
  ldr   r2, =_sidata
  b     .Lcopy_done
.Lcopy_loop:
  ldr   r3, [r2], #4
  str   r3, [r0], #4
.Lcopy_done:
  cmp   r0, r1
  bcc   .Lcopy_loop

  /* Zero .bss */
  ldr   r0, =_sbss
  ldr   r1, =_ebss
  movs  r2, #0
  b     .Lzero_done
.Lzero_loop:
  str   r2, [r0], #4
.Lzero_done:
  cmp   r0, r1
  bcc   .Lzero_loop

  bl    main
  b     .
.size Reset_Handler, .-Reset_Handler

.section .text.Default_Handler,"ax",%progbits
Default_Handler:
Infinite_Loop:
  b Infinite_Loop
.size Default_Handler, .-Default_Handler

.weak  NMI_Handler
.thumb_set NMI_Handler,Default_Handler
.weak  HardFault_Handler
.thumb_set HardFault_Handler,Default_Handler
.weak  MemManage_Handler
.thumb_set MemManage_Handler,Default_Handler
.weak  BusFault_Handler
.thumb_set BusFault_Handler,Default_Handler
.weak  UsageFault_Handler
.thumb_set UsageFault_Handler,Default_Handler
.weak  SVC_Handler
.thumb_set SVC_Handler,Default_Handler
.weak  DebugMon_Handler
.thumb_set DebugMon_Handler,Default_Handler
.weak  PendSV_Handler
.thumb_set PendSV_Handler,Default_Handler
.weak  SysTick_Handler
.thumb_set SysTick_Handler,Default_Handler
