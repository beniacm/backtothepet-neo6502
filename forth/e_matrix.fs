\ e_matrix.fs - from e_matrix.s by tools/s2fs.py

forward e_matrix_print e_matrix_fall :89 e_matrix_text @done.3 :90 :91 :92
forward mat_dy mat_ch mat_time mat_spawn mat_y mat_rand1 mat_rand2 mat_frame_m3
forward mat_column_m3 @next1 @hide @visible @fade' :93 @next @fade_even
forward @fade_odd :94 :95 @fade_even_write :96 :97 :98 :99
forward @fade_odd_write :100 :101 :102 :103 :104 :105 :106
forward :107

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

40 =: max_elements
z_loop =: mat_scan_y

3 60 * 15 - =: mat_duration_1
6 60 * =: mat_duration_2



l: e_matrix

  0 23 * ldx.#
  e_matrix_print jsr

  mat_duration_1 lo lda.#
  mat_duration_1 hi ldx.#
  e_matrix_fall jsr

  1 23 * ldx.#
  e_matrix_print jsr

  mat_duration_1 lo lda.#
  mat_duration_1 hi ldx.#
  e_matrix_fall jsr

  2 23 * ldx.#
  e_matrix_print jsr

  mat_duration_2 lo lda.#
  mat_duration_2 hi ldx.#
  e_matrix_fall jmp  \ jsr:rts


l: e_matrix_print

  txa
  pha

  screen 12 40 * + 5 + lo lda.#
  z_dst lo 0 + sta.z
  screen 12 40 * + 5 + hi lda.#
  z_dst lo 1 + sta.z

  0 ldy.#

l: @first_blink

  0 lda.#
  z_cnt lo sta.z

l: @blink1

  wait_frame jsr

  $20 ldx.#
  z_cnt lo lda.z
  8 and.#
  :89 bne
  $a0 ldx.#
l: :89
  txa
  z_dst sta.ziy

  z_cnt lo inc.z
  z_cnt lo lda.z
  32 cmp.#
  @blink1 bne


  pla
  tax

l: @loop.2

  $a0 lda.#
  z_dst sta.ziy

  wait_frame jsr

  e_matrix_text lda.x
  @done.3 beq

  z_dst sta.ziy
  iny
  inx
  @loop.2 jmp

l: @done.3

l: @second_blink

  0 lda.#
  z_cnt lo sta.z

l: @blink2

  wait_frame jsr

  $20 ldx.#
  z_cnt lo lda.z
  8 and.#
  :90 bne
  $a0 ldx.#
l: :90
  txa
  z_dst sta.ziy

  z_cnt lo inc.z
  check_marker jsr
  :91 bne
  @blink2 jmp
l: :91
  $20 lda.#
  z_dst sta.ziy

  rts



l: e_matrix_new_item

  rand8 jsr
  3 and.#
  :92 bne
  clc
  2 adc.#
l: :92
  clc
  1 adc.#
  mat_dy sta.y
  rand8 jsr
  $1f and.#
  $80 ora.#
  mat_ch sta.y

  rts



l: e_matrix_fall

  mat_time 0 + sta
  mat_time 1 + stx

  1 lda.#
  mat_spawn sta

  \ initializing arrays

  0 ldy.#

l: @init1

  rand8 jsr
  31 and.#
  clc
  25 adc.#
  asl.a
  asl.a
  mat_y sta.y

  e_matrix_new_item jsr

  iny
  max_elements cpy.#
  @init1 bne

  0 ldx.#

l: @init2

  rand8 jsr
  7 and.#
  15 adc.#
  $ff eor.#
  mat_rand1 sta.x

  rand8 jsr
  7 and.#
  31 adc.#
  $ff eor.#
  mat_rand2 sta.x

  inx
  @init2 bne

  0 lda.#
  mat_frame_m3 sta

l: @loop.3

  wait_frame jsr

  rand8 jsr
  z_rand sta.z

  0 lda.#
  mat_column_m3 sta

  max_elements 1 - ldy.#

l: @upd

  mat_y lda.y
  clc
  mat_dy adc.y
  mat_y sta.y
  @next1 bcc

  mat_spawn ldx
  @hide beq
  pha
  e_matrix_new_item jsr
  pla
  @next1 jmp

l: @hide

  mat_dy sta.y
  30 2 lshift lda.#
  mat_y sta.y

l: @next1

  25 4 * cmp.#
  @visible bcc

  24 lda.#
  mat_scan_y sta.z
  scr40_table_l 25 + lda
  z_dst lo 0 + sta.z
  scr40_table_h 25 + lda
  z_dst lo 1 + sta.z

  @fade' jmp

l: @visible

  lsr.a
  lsr.a
  tax

  scr40_table_l lda.x
  z_dst lo 0 + sta.z
  scr40_table_h lda.x
  z_dst lo 1 + sta.z

  mat_ch lda.y
  z_dst sta.ziy

  dex
  mat_scan_y stx.z

l: @fade'

  mat_column_m3 lda
  mat_frame_m3 cmp
  :93 beq
  @next jmp
l: :93

  tya
  1 and.#
  @fade_even beq
  @fade_odd jmp

l: @fade_even

  6 lda.#
  z_cnt lo sta.z

l: @fade_even_loop

  mat_scan_y lo ldx.z
  @next bmi

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :94 bcs
  z_dst lo 1 + dec.z
l: :94

  z_dst lda.ziy

  :95 bpl
  $7f and.#
  @fade_even_write bne

l: :95
  $20 cmp.#
  :96 bne

  z_cnt lo dec.z
  @next bmi

l: :96
  tax
  chr_to_density lda.x

  z_rand lo ldx.z
  z_rand lo inc.z
  mat_rand1 adc.x

  :97 bcs
  0 lda.#
l: :97
  tax
  density_to_chr lda.x

l: @fade_even_write

  z_dst sta.ziy

  mat_scan_y lo dec.z

  @fade_even_loop jmp


l: @fade_odd

  3 lda.#
  z_cnt lo sta.z

l: @fade_odd_loop

  mat_scan_y lo ldx.z
  @next bmi

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :98 bcs
  z_dst lo 1 + dec.z
l: :98

  z_dst lda.ziy

  :99 bpl
  $7f and.#
  @fade_odd_write bne

l: :99
  $20 cmp.#
  :100 bne

  z_cnt lo dec.z
  @next bmi

l: :100
  tax
  chr_to_density lda.x

  z_rand lo ldx.z
  z_rand lo inc.z
  mat_rand2 adc.x

  :101 bcs
  0 lda.#
l: :101
  tax
  density_to_chr lda.x

l: @fade_odd_write

  z_dst sta.ziy

  mat_scan_y lo dec.z

  @fade_odd_loop jmp



l: @next

  mat_column_m3 lda
  clc
  1 adc.#
  3 cmp.#
  :102 bcc
  0 lda.#
l: :102
  mat_column_m3 sta

  dey
  :103 bmi
  @upd jmp
l: :103

  mat_frame_m3 lda
  clc
  1 adc.#
  3 cmp.#
  :104 bcc
  0 lda.#
l: :104
  mat_frame_m3 sta

  \ jsr GETIN

  mat_time 1 + lda
  :105 bne
  mat_time 0 + lda
  25 4 * cmp.#
  :105 bcs
  0 lda.#
  mat_spawn sta
l: :105

  mat_time 0 + lda
  sec
  1 sbc.#
  mat_time 0 + sta
  :106 bcs
  mat_time 1 + dec
l: :106
  mat_time 1 + ora
  :107 beq
  @loop.3 jmp
l: :107

  rts



\ 23 chars per text line

l: e_matrix_text

  $13 db $08 db $09 db $12 db $15 db $38 db $02 db $09 db $14 db $20 db $10 db $12 db $05 db $13 db $05 db $0e db $14 db $13 db $20 db $00 db $20 db $20 db $00 db
  $01 db $20 db $10 db $12 db $0f db $10 db $05 db $12 db $20 db $04 db $05 db $0d db $0f db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $00 db
  $13 db $10 db $05 db $03 db $09 db $01 db $0c db $20 db $06 db $0f db $12 db $20 db $03 db $01 db $06 db $05 db $20 db $32 db $57 db $32 db $32 db $20 db $00 db


l: mat_y max_elements ds
l: mat_dy max_elements ds
l: mat_ch max_elements ds
l: mat_rand1 256 ds
l: mat_rand2 256 ds
l: mat_frame_m3 0 db
l: mat_column_m3 0 db
l: mat_spawn 0 db
l: mat_time 0 dw
