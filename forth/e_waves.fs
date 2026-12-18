\ e_waves.fs - from e_waves.s by tools/s2fs.py

forward e_waves_intro e_waves_wave e_waves_outro w_strip_off w_fill_frame w_done_cnt w_fill_xoff @left'
forward @fill_r w_fill_to_right @fill_part @fill' @next.16 @fill_l w_fill_to_left @inc
forward @next1' :388 :389 :390 :391 w_strip_down_cnt w_strip_y @fill_line
forward w_strip_down w_strip_dy :392 @noclip' @clip' @notdone @done.12 :393
forward :394 w_wave_frame w_prepare_sine_buf w_render_strip :395 :396 @deflate w_wave_power
forward @next.17 @done.13 :398 :397 :400 :399 :402 :401
forward w_wave_ptr w_wave_dxl @dxl_h w_multable_ptr_l w_multable_ptr_h w_sintable w_wave_dx w_wave_dxx
forward :403 :404 w_wave_dxx_inv :405 :406 w_jump_table_l w_jump_table_h w_multable

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

10 60 * =: waves_scene_duration

$da =: w_sine_buf  \ has to be placed into zeropage for better speed



l: e_waves

  e_waves_intro jsr

  e_waves_wave jsr

  e_waves_outro jmp  \ jsr:rts



l: e_waves_intro

  0 lda.#
  w_strip_off 0 + sta
  w_strip_off 1 + sta
  w_strip_off 2 + sta
  w_fill_frame sta

l: @loop.30

  wait_frame jsr

  0 lda.#
  w_done_cnt sta
  z_cnt lo sta.z  \ 0 to 2

  screen lo lda.#  \ sy
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

l: @draw'

  z_cnt lo ldx.z
  w_strip_off lda.x
  asl.a
  tax
  w_fill_xoff 1 + lda.x  \ sx_h
  z_temp lo sta.z
  w_fill_xoff 0 + lda.x  \ sx_l
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  tay  \ tx=sx/8

  w_fill_xoff 0 + lda.x  \ sx_l
  7 and.#
  tax  \ off=sx&7

  z_cnt lo lda.z
  1 and.#
  @left' bne

l: @right'

  40 cpy.#
  @fill_r bcs

  w_fill_to_right lda.x

  @fill_part jsr

l: @fill_r

  dey
  40 cpy.#
  @fill' bcc

  @next.16 jmp

l: @left'

  z_temp lo sty.z
  39 lda.#
  sec
  z_temp lo sbc.z
  tay

  40 cpy.#
  @fill_l bcs

  w_fill_to_left lda.x

  @fill_part jsr

l: @fill_l

  iny
  40 cpy.#
  @next.16 bcs

l: @fill'

  5 ldx.#
l: :387
  $e0 lda.#
  z_dst sta.ziy
  tya
  clc
  40 adc.#
  tay
  dex
  :387 bne

l: @next.16

  z_cnt lo ldx.z
  w_strip_off lda.x
  127 cmp.#
  @inc bcc
  w_done_cnt inc
  @next1' jmp

l: @inc

  txa
  asl.a
  asl.a
  asl.a
  asl.a
  w_fill_frame cmp
  :388 bcs
  w_strip_off inc.x
l: :388

l: @next1'

  z_dst lo 0 + lda.z
  clc
  40 10 * lo adc.#
  z_dst lo 0 + sta.z
  z_dst lo 1 + lda.z
  40 10 * hi adc.#
  z_dst lo 1 + sta.z

  z_cnt lo inc.z
  z_cnt lo lda.z
  3 cmp.#
  :389 bcs
  @draw' jmp
l: :389

  w_fill_frame lda
  3 16 * cmp.#
  :390 bcs
  w_fill_frame inc
l: :390

  w_done_cnt lda
  3 cmp.#
  :391 bcs
  @loop.30 jmp
l: :391

  rts

l: @fill_part

  z_temp lo 1 + sta.z
  z_temp lo 2 + sty.z
  5 lda.#
  z_temp lo 0 + sta.z

l: @part_r

  z_temp lo 1 + lda.z
  z_dst sta.ziy
  tya
  clc
  40 adc.#
  tay
  z_temp lo 0 + dec.z
  @part_r bne

  z_temp lo 2 + ldy.z

  rts



l: e_waves_outro

  0 lda.#
  w_strip_down_cnt sta

l: @loop.31

  wait_frame jsr

  w_strip_down_cnt lda
  asl.a
  tax
  w_strip_y 1 + lda.x  \ sy
  lsr.a
  lsr.a
  lsr.a
  tay  \ ty=sy/8
  w_strip_y 1 + lda.x  \ sy
  7 and.#
  tax  \ off=sy&7

  dey
  dey
  $20 lda.#
  @fill_line jsr

  iny
  $20 lda.#
  @fill_line jsr

  iny
  w_strip_down lda.x
  @fill_line jsr

  iny
  txa
  clc
  8 adc.#
  tax
  w_strip_down lda.x
  @fill_line jsr

  iny
  w_strip_down lda.x
  @fill_line jsr

  iny
  w_strip_down lda.x
  @fill_line jsr

  iny
  w_strip_down lda.x
  @fill_line jsr

  iny
  txa
  clc
  8 adc.#
  tax
  w_strip_down lda.x
  @fill_line jsr

  w_strip_down_cnt lda
  asl.a
  tax

  w_strip_y 0 + lda.x
  clc
  w_strip_dy 0 + adc.x
  w_strip_y 0 + sta.x
  w_strip_y 1 + lda.x
  w_strip_dy 1 + adc.x
  w_strip_y 1 + sta.x

  w_strip_dy 0 + lda.x
  clc
  64 adc.#
  w_strip_dy 0 + sta.x
  :392 bcc
  w_strip_dy 1 + inc.x
l: :392

  w_strip_dy 1 + lda.x
  24 8 lshift hi cmp.#
  @noclip' bcc
  @clip' bne
  w_strip_dy 0 + lda.x
  24 8 lshift hi cmp.#
  @noclip' bcc
l: @clip'
  24 8 lshift lo lda.#
  w_strip_dy 0 + sta.x
  24 8 lshift hi lda.#
  w_strip_dy 1 + sta.x
l: @noclip'

  w_strip_y 1 + lda.x
  26 8 * 8 lshift hi cmp.#
  @notdone bcc
  @done.12 bne
  w_strip_y 0 + lda.x
  26 8 * 8 lshift lo cmp.#
  @notdone bcc
l: @done.12
  w_strip_down_cnt inc
l: @notdone

  w_strip_down_cnt lda
  3 cmp.#
  :393 bcs
  @loop.31 jmp
l: :393

  rts



l: @fill_line

  25 cpy.#
  :394 bcc
  rts
l: :394
  z_temp lo 0 + sty.z
  z_temp lo 1 + sta.z

  scr40_table_l lda.y
  z_dst lo 0 + sta.z
  scr40_table_h lda.y
  z_dst lo 1 + sta.z

  0 ldy.#
  z_temp lo 1 + lda.z

  :noname 40 0 do
  z_dst sta.ziy
  iny
  loop ; execute

  z_temp lo 0 + ldy.z

  rts



l: e_waves_wave

  0 lda.#
  w_wave_frame 0 + sta
  w_wave_frame 1 + sta

l: @loop.32

  0 lda.#
  w_prepare_sine_buf jsr

  \ jsr wait_frame

  screen 2 40 * - 0 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 0 40 * + hi lda.#
  z_dst lo 1 + sta.z
  0 40 * ldx.#
  w_render_strip jsr

  1 lda.#
  w_prepare_sine_buf jsr

  screen 2 40 * - 5 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 5 40 * + hi lda.#
  z_dst lo 1 + sta.z
  1 40 * ldx.#
  w_render_strip jsr

  2 lda.#
  w_prepare_sine_buf jsr

  screen 2 40 * - 10 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 10 40 * + hi lda.#
  z_dst lo 1 + sta.z
  2 40 * ldx.#
  w_render_strip jsr

  3 lda.#
  w_prepare_sine_buf jsr

  screen 2 40 * - 15 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 15 40 * + hi lda.#
  z_dst lo 1 + sta.z
  3 40 * ldx.#
  w_render_strip jsr

  4 lda.#
  w_prepare_sine_buf jsr

  screen 2 40 * - 20 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 20 40 * + hi lda.#
  z_dst lo 1 + sta.z
  4 40 * ldx.#
  w_render_strip jsr

  5 lda.#
  w_prepare_sine_buf jsr

  screen 2 40 * - 25 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 2 40 * - 25 40 * + hi lda.#
  z_dst lo 1 + sta.z
  5 40 * ldx.#
  w_render_strip jsr


  w_wave_frame 0 + inc
  :395 bne
  w_wave_frame 1 + inc
l: :395

  w_wave_frame 0 + lda
  waves_scene_duration lo cmp.#
  w_wave_frame 1 + lda
  waves_scene_duration hi sbc.#
  :396 bvc
  $80 eor.#
l: :396
  @deflate bpl

l: @inflate

  w_wave_power 1 + inc
  w_wave_power 1 + lda
  19 8 * cmp.#
  @next.17 bcc

  19 8 * lda.#
  w_wave_power 1 + sta

  w_wave_power 0 + lda
  clc
  2 adc.#
  w_wave_power 0 + sta
  19 8 * cmp.#
  @next.17 bcc

  19 8 * lda.#
  w_wave_power 0 + sta

  w_wave_power 2 + lda
  clc
  3 adc.#
  w_wave_power 2 + sta
  19 8 * cmp.#
  @next.17 bcc

  19 8 * lda.#
  w_wave_power 2 + sta

  @next.17 jmp

l: @deflate

  w_wave_power 0 + lda
  w_wave_power 1 + ora
  w_wave_power 2 + ora
  @done.13 beq

  w_wave_power 2 + lda
  :398 beq
  sec
  8 sbc.#
  :397 bcs
  0 lda.#
l: :397
  w_wave_power 2 + sta
  @next.17 jmp
l: :398

  w_wave_power 1 + lda
  :400 beq
  sec
  6 sbc.#
  :399 bcs
  0 lda.#
l: :399
  w_wave_power 1 + sta
  @next.17 jmp
l: :400

  w_wave_power 0 + lda
  :402 beq
  sec
  4 sbc.#
  :401 bcs
  0 lda.#
l: :401
  w_wave_power 0 + sta
l: :402

l: @next.17

  @loop.32 jmp

l: @done.13

  rts



\ A=line 0..5

z_temp 0 + =: z_acc  \ word

l: w_prepare_sine_buf

  asl.a
  pha
  tax
  lsr.a
  lsr.a
  tay

  w_wave_ptr 0 + lda.x
  z_acc lo 0 + sta.z
  w_wave_ptr 1 + lda.x
  z_acc lo 1 + sta.z

\ lda w_wave_dxl+0,x
\ sta @dxl_l+1
  w_wave_dxl 1 + lda.x
  @dxl_h 1 + sta

  w_wave_power lda.y
  lsr.a
  lsr.a
  lsr.a
  tax
  w_multable_ptr_l lda.x
  z_src lo 0 + sta.z
  w_multable_ptr_h lda.x
  z_src lo 1 + sta.z

  0 ldx.#

  clc

l: @loop.33

  \ lda <Z_ACC+0
  \ clc
\ @dxl_l:
  \ adc #0
  \ sta <Z_ACC+0
  z_acc lo 1 + lda.z
l: @dxl_h
  0 adc.#
  z_acc lo 1 + sta.z
  tay

  w_sintable lda.y
  tay
  z_src lda.ziy

  w_sine_buf lo sta.zx

  inx
  21 cpx.#
  @loop.33 bne

  pla
  tax

  w_wave_ptr 0 + lda.x
  clc
  w_wave_dx 0 + adc.x
  w_wave_ptr 0 + sta.x
  w_wave_ptr 1 + lda.x
  w_wave_dx 1 + adc.x
  w_wave_ptr 1 + sta.x

  w_wave_dx 0 + lda.x
  clc
  w_wave_dxx 0 + adc.x
  w_wave_dx 0 + sta.x
  w_wave_dx 1 + lda.x
  w_wave_dxx 1 + adc.x
  w_wave_dx 1 + sta.x

  w_wave_dx 0 + lda.x
  1200 negate lo cmp.#
  w_wave_dx 1 + lda.x
  1200 negate hi sbc.#
  :403 bvc
  $80 eor.#
l: :403
  :404 bpl

  w_wave_dxx_inv 0 + lda.x
  w_wave_dxx 0 + sta.x
  w_wave_dxx_inv 1 + lda.x
  w_wave_dxx 1 + sta.x
l: :404

  w_wave_dx 0 + lda.x
  1200 lo cmp.#
  w_wave_dx 1 + lda.x
  1200 hi sbc.#
  :405 bvc
  $80 eor.#
l: :405
  :406 bmi

  w_wave_dxx_inv 0 + lda.x
  $ff eor.#
  w_wave_dxx 0 + sta.x
  w_wave_dxx_inv 1 + lda.x
  $ff eor.#
  w_wave_dxx 1 + sta.x
l: :406

  rts



\ X=column number offset for various versions of the columns (N*40)

l: w_render_strip

  txa
  clc
  w_jump_table_l lo adc.#
  z_src lo 0 + sta.z
  w_jump_table_l hi lda.#
  0 adc.#
  z_src lo 1 + sta.z

  txa
  clc
  w_jump_table_h lo adc.#
  z_dst lo 0 + sta.z
  w_jump_table_h hi lda.#
  0 adc.#
  z_dst lo 1 + sta.z

  0 ldx.#

\ 36*20=720 bytes

  :noname 20 0 do

  w_sine_buf lo i + ldy.z  \ 3
  z_src lda.ziy  \ 5+
  there @ 9 + sta  \ 4
  z_dst lda.ziy  \ 5+
  there @ 5 + sta  \ 4
  0 jsr  \ 6
  inx  \ 2

  tya  \ 2
  clc  \ 2
  w_sine_buf lo i + 1 + adc.z  \ 3
  lsr.a  \ 2
  tay  \ 2
  z_src lda.ziy  \ 5+
  there @ 9 + sta  \ 4
  z_dst lda.ziy  \ 5+
  there @ 5 + sta  \ 4
  0 jsr  \ 6
  inx  \ 2

  loop ; execute

  rts




l: w_fill_to_right
  $20 db $65 db $74 db $75 db $61 db $f6 db $ea db $e7 db

l: w_fill_to_left
  $20 db $67 db $6a db $76 db $e1 db $f5 db $f4 db $e5 db

l: w_strip_down
  $e0 db $e3 db $f7 db $f8 db $62 db $79 db $6f db $64 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $20 db $63 db $77 db $78 db $e2 db $f9 db $ef db $e4 db

l: w_fill_xoff
  $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw
  $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw
  $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw $0000 dw
  $0000 dw $0000 dw $0005 dw $000b dw $0011 dw $0017 dw $001d dw $0023 dw
  $0029 dw $002f dw $0035 dw $003b dw $0041 dw $0046 dw $004c dw $0051 dw
  $0057 dw $005c dw $0061 dw $0067 dw $006c dw $0071 dw $0076 dw $007b dw
  $0080 dw $0085 dw $008a dw $008e dw $0093 dw $0098 dw $009c dw $00a1 dw
  $00a5 dw $00aa dw $00ae dw $00b2 dw $00b6 dw $00ba dw $00be dw $00c2 dw
  $00c6 dw $00ca dw $00ce dw $00d2 dw $00d6 dw $00d9 dw $00dd dw $00e0 dw
  $00e4 dw $00e7 dw $00ea dw $00ee dw $00f1 dw $00f4 dw $00f7 dw $00fa dw
  $00fd dw $0100 dw $0103 dw $0105 dw $0108 dw $010b dw $010d dw $0110 dw
  $0112 dw $0115 dw $0117 dw $0119 dw $011b dw $011d dw $011f dw $0121 dw
  $0123 dw $0125 dw $0127 dw $0129 dw $012b dw $012c dw $012e dw $012f dw
  $0131 dw $0132 dw $0133 dw $0135 dw $0136 dw $0137 dw $0138 dw $0139 dw
  $013a dw $013b dw $013c dw $013c dw $013d dw $013e dw $013e dw $013f dw
  $013f dw $0140 dw $0140 dw $0140 dw $0140 dw $0140 dw $0140 dw $0140 dw


  fload waves.fs
  fload waves2.fs
  fload waves3.fs

l: w_multable_ptr_l
  :noname 20 0 do
  w_multable i 40 * + lo db
  loop ; execute
l: w_multable_ptr_h
  :noname 20 0 do
  w_multable i 40 * + hi db
  loop ; execute

l: w_strip_off 0 db 0 db 0 db
l: w_fill_frame 0 db
l: w_done_cnt 0 db
l: w_strip_y 20 8 * 8 lshift dw 10 8 * 8 lshift dw 0 dw
l: w_strip_dy 0 dw 0 dw 0 dw
l: w_strip_down_cnt 0 db

l: w_wave_ptr 0 dw 200 dw 850 dw 700 dw 1050 dw 1300 dw
l: w_wave_dx 100 dw 200 dw 400 dw 600 dw 300 dw 750 dw
l: w_wave_dxx 10 negate 65535 and dw 10 dw 0 dw 10 dw 10 negate 65535 and dw 10 dw
l: w_wave_power 0 db 0 db 0 db
l: w_wave_dxl 2048 0 100 * - 2 * dw 2048 1 100 * - 2 * dw 2048 2 100 * - 2 * dw 2048 3 100 * - 2 * dw 2048 4 100 * - 2 * dw 2048 5 100 * - 2 * dw
l: w_wave_dxx_inv 20 0 5 * + dw 20 1 5 * + dw 20 2 5 * + dw 20 3 5 * + dw 20 4 5 * + dw 20 5 5 * + dw
l: w_wave_frame 0 dw
