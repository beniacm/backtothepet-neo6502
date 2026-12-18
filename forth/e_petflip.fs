\ e_petflip.fs - from e_petflip.s by tools/s2fs.py

forward pf_picture_1 pf_rle_src pf_text pf_text_off pf_noise_side pf_char_glyph pf_show_pic_from_left pf_scene_loop
forward pf_hide_pic pf_picture_2 pf_show_pic_from_right pf_picture_3 pf_all_three @lines_done :339 @up'
forward :340 @next.14 :341 pf_char_frame_0 pf_char_frame_1 pf_char_frame_2 pf_char_frame_delay pf_unrle_char
forward pf_char_pos pf_draw_char :342 :343 :344 :345 :346 :347
forward pf_char_frame_dx :348 pf_char_frame pf_text_pos pf_text_state pf_done pf_text_xoff pf_draw_text
forward :349 pf_picture_noise_left :350 pf_picture_noise_right :351 :352 :353 :354
forward :355 :356 @skip1 :357 :358 pf_char_hgt :359 pf_edge_zoom
forward :360 pf_l_scroll_right pf_unrle_column_left pf_r_scroll_left pf_unrle_column_right pf_frame_seq_1 pf_flip_flag pf_frames_ptr
forward :363 pf_tiles_flip pf_xoffx :364 pf_tiles_normal @seq pf_flipbuf @next.15
forward :365 pf_unrle_column :366 @norle :367 @push :368 :369
forward :370 :372 :374 :376 :378 :379 :380 :381
forward :382 pf_picture_noise_area pf_picture_noise_step pf_noise_off @skip' :383 :384 :385
forward :386

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

$80 =: pf_flip
7 =: pf_noise_step

l: e_petflip

  \ jsr clear_screen

  pf_picture_1 lo lda.#
  pf_rle_src 0 + sta
  pf_picture_1 hi lda.#
  pf_rle_src 1 + sta
  pf_text 0 10 * + lo lda.#
  pf_text_off 0 + sta
  pf_text 0 10 * + hi lda.#
  pf_text_off 1 + sta
  0 lda.#
  pf_noise_side sta
  0 64 * lda.#
  pf_char_glyph sta

  pf_show_pic_from_left jsr
  pf_scene_loop jsr
  pf_hide_pic jsr

  pf_picture_2 lo lda.#
  pf_rle_src 0 + sta
  pf_picture_2 hi lda.#
  pf_rle_src 1 + sta
  pf_text 1 10 * + lo lda.#
  pf_text_off 0 + sta
  pf_text 1 10 * + hi lda.#
  pf_text_off 1 + sta
  1 lda.#
  pf_noise_side sta
  1 64 * lda.#
  pf_char_glyph sta

  pf_show_pic_from_right jsr
  pf_scene_loop jsr
  pf_hide_pic jsr

  pf_picture_3 lo lda.#
  pf_rle_src 0 + sta
  pf_picture_3 hi lda.#
  pf_rle_src 1 + sta
  pf_text 2 10 * + lo lda.#
  pf_text_off 0 + sta
  pf_text 2 10 * + hi lda.#
  pf_text_off 1 + sta
  0 lda.#
  pf_noise_side sta
  2 64 * lda.#
  pf_char_glyph sta

  pf_show_pic_from_left jsr
  pf_scene_loop jsr
  pf_hide_pic jsr

  pf_all_three jmp  \ jsr:rts



l: pf_all_three_seq

  screen 0 40 * + 7 + lo db screen 0 40 * + 7 + hi db 1 db 15 db $42 db $5d db
  screen 0 40 * + 7 + lo db screen 0 40 * + 7 + hi db 1 db 5 db $20 db $20 db
  screen 24 40 * + 19 + lo db screen 24 40 * + 19 + hi db 0 db 20 db $42 db $5d db
  screen 24 40 * + 19 + lo db screen 24 40 * + 19 + hi db 0 db 10 db $20 db $20 db
  screen 0 40 * + 31 + lo db screen 0 40 * + 31 + hi db 1 db 15 db $42 db $5d db
  screen 0 40 * + 31 + lo db screen 0 40 * + 31 + hi db 1 db 5 db $20 db $20 db
  0 db

l: pf_all_three_text

  $10 db $05 db $12 db $13 db $0f db $0e db $01 db $0c db $20 db $05 db $0c db $05 db $03 db $14 db $12 db $0f db $0e db $09 db $03 db $20 db $14 db $12 db
  $01 db $0e db $13 db $01 db $03 db $14 db $0f db $12 db



l: pf_all_three

  pf_all_three_seq lo lda.#
  z_src lo 0 + sta.z
  pf_all_three_seq hi lda.#
  z_src lo 1 + sta.z

l: @lines

  0 ldy.#
  z_src lda.ziy
  @lines_done beq
  iny
  z_dst lo 0 + sta.z
  z_src lda.ziy
  iny
  z_dst lo 1 + sta.z
  z_src lda.ziy
  iny
  z_temp lo 0 + sta.z
  z_src lda.ziy
  iny
  tax
  z_src lda.ziy
  iny
  z_temp lo 1 + sta.z
  z_src lda.ziy
  iny
  z_temp lo 2 + sta.z

  tya
  clc
  z_src lo 0 + adc.z
  z_src lo 0 + sta.z
  :339 bcc
  z_src lo 1 + inc.z
l: :339

l: @loop1.16

  wait_frame jsr

  0 ldy.#
  z_temp lo 1 + lda.z
  z_dst sta.ziy
  iny
  iny
  z_temp lo 2 + lda.z
  z_dst sta.ziy

  z_temp lo 0 + lda.z
  @up' beq

l: @down'

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :340 bcc
  z_dst lo 1 + inc.z
l: :340
  @next.14 jmp

l: @up'

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :341 bcs
  z_dst lo 1 + dec.z
l: :341

l: @next.14

  dex
  @loop1.16 bne

  @lines jmp

l: @lines_done



  14 ldx.#
  15 ldy.#

  wait_frame jsr

l: @text'

  $a0 lda.#
  screen 18 40 * + 5 + sta.x
  screen 18 40 * + 5 + sta.y

  wait_frame jsr

  pf_all_three_text lda.x
  screen 18 40 * + 5 + sta.x
  pf_all_three_text lda.y
  screen 18 40 * + 5 + sta.y
  dex
  iny
  30 cpy.#
  @text' bne

  32 16 + lda.#
  pf_char_frame_0 sta
  32 16 + lda.#
  pf_char_frame_1 sta
  32 16 + lda.#
  pf_char_frame_2 sta
  0 lda.#
  pf_char_frame_delay sta

  64 17 + 64 + ldx.#

l: @rotate

  txa
  pha

  0 64 * lda.#
  pf_char_glyph sta

  pf_char_frame_0 lda
  pf_unrle_char jsr

  screen 5 40 * + 2 + lo lda.#
  pf_char_pos 0 + sta
  screen 5 40 * + 2 + hi lda.#
  pf_char_pos 1 + sta

  wait_frame jsr

  pf_draw_char jsr

  1 64 * lda.#
  pf_char_glyph sta

  pf_char_frame_1 lda
  pf_unrle_char jsr

  screen 5 40 * + 14 + lo lda.#
  pf_char_pos 0 + sta
  screen 5 40 * + 14 + hi lda.#
  pf_char_pos 1 + sta

  pf_draw_char jsr

  2 64 * lda.#
  pf_char_glyph sta

  pf_char_frame_2 lda
  pf_unrle_char jsr

  screen 5 40 * + 26 + lo lda.#
  pf_char_pos 0 + sta
  screen 5 40 * + 26 + hi lda.#
  pf_char_pos 1 + sta

  pf_draw_char jsr


  pf_char_frame_0 lda
  64 16 + 32 + 16 + cmp.#
  :342 bcs
  pf_char_frame_0 inc
l: :342
  pf_char_frame_delay lda
  16 cmp.#
  :343 bcc
  pf_char_frame_1 lda
  64 16 + 32 + 16 + cmp.#
  :343 bcs
  pf_char_frame_1 inc
l: :343
  pf_char_frame_delay lda
  32 cmp.#
  :344 bcc
  pf_char_frame_2 lda
  64 16 + 32 + 16 + cmp.#
  :344 bcs
  pf_char_frame_2 inc
l: :344

  pf_char_frame_delay lda
  :345 bmi
  pf_char_frame_delay inc
l: :345


  pla
  tax
  dex
  :346 beq
  @rotate jmp

l: :346
  wait_marker jsr  \ Neo6502: was a check_marker loop; this one marks

  e_fade jmp



l: pf_scene_loop

  pf_noise_side lda
  :347 beq
  256 16 + lo lda.#
  pf_char_frame_dx 0 + sta
  256 16 + hi lda.#
  pf_char_frame_dx 1 + sta
  :348 jmp
l: :347
  256 16 + negate lo lda.#
  pf_char_frame_dx 0 + sta
  256 16 + negate hi lda.#
  pf_char_frame_dx 1 + sta
l: :348

  0 lda.#
  pf_char_frame 0 + sta
  32 16 + lda.#
  pf_char_frame 1 + sta

  0 lda.#
  pf_text_pos sta
  pf_text_state sta
  pf_done sta
  39 lda.#
  pf_text_xoff sta

l: @loop.25

  pf_char_frame 1 + lda

  pf_unrle_char jsr

  wait_frame jsr

  pf_draw_text jsr

  pf_draw_char jsr

  pf_noise_side lda
  :349 bne
  pf_picture_noise_left jsr
  :350 jmp
l: :349
  pf_picture_noise_right jsr
l: :350

  pf_char_frame 0 + lda
  clc
  pf_char_frame_dx 0 + adc
  pf_char_frame 0 + sta
  pf_char_frame 1 + lda
  pf_char_frame_dx 1 + adc
  pf_char_frame 1 + sta

  pf_text_state lda
  @loop.25 beq

  check_marker jsr
  :351 beq
  1 lda.#
  pf_done sta
l: :351

  pf_done lda
  @loop.25 beq

  pf_char_frame 1 + lda
  63 and.#
  0 1 + cmp.#
  @loop.25 bne

  rts



l: pf_hide_pic

  25 lda.#
  z_cnt lo sta.z

l: @loop.26

  wait_frame jsr

  0 ldx.#
  36 ldy.#

l: @scroll'

  :noname 24 0 do
  screen 23 40 * + i 40 * - 0 + lda.x
  screen 24 40 * + i 40 * - 0 + sta.x
  screen 23 40 * + i 40 * - 1 + lda.x
  screen 24 40 * + i 40 * - 1 + sta.x
  loop ; execute

  $20 lda.#
  screen 0 + sta.x
  screen 1 + sta.x

  :noname 24 0 do
  screen 1 40 * + i 40 * + 2 + lda.y
  screen 0 40 * + i 40 * + 2 + sta.y
  screen 1 40 * + i 40 * + 3 + lda.y
  screen 0 40 * + i 40 * + 3 + sta.y
  loop ; execute

  $20 lda.#
  screen 24 40 * + 2 + sta.y
  screen 24 40 * + 3 + sta.y

  inx
  inx
  inx
  inx
  dey
  dey
  dey
  dey
  40 cpx.#
  :352 bcs
  @scroll' jmp
l: :352

  z_cnt lo dec.z
  :353 beq
  @loop.26 jmp
l: :353
  rts





l: pf_draw_text

  pf_text_state lda
  :354 beq
  rts
l: :354

  pf_text_off 0 + lda
  z_src lo 0 + sta.z
  pf_text_off 1 + lda
  z_src lo 1 + sta.z

  pf_noise_side lda
  :355 bne
  screen 15 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 15 40 * + hi lda.#
  z_dst lo 1 + sta.z
  :356 jmp
l: :355
  screen 15 40 * + 15 - lo lda.#
  z_dst lo 0 + sta.z
  screen 15 40 * + 15 - hi lda.#
  z_dst lo 1 + sta.z
l: :356

  0 ldx.#

l: @show

  txa
  pf_text_pos cmp
  @skip1 bcs

  tay
  z_src lda.ziy
  z_temp lo sta.z
  txa
  asl.a
  clc
  18 adc.#
  tay
  z_temp lo lda.z
  z_dst sta.ziy

l: @skip1

  inx
  10 cpx.#
  @show bne

  pf_text_pos ldy
  z_src lda.ziy
  pf_text_xoff ldy
  z_dst sta.ziy
  iny
  $20 lda.#
  z_dst sta.ziy

  pf_text_pos lda
  asl.a
  clc
  18 adc.#
  z_temp lo sta.z

  pf_text_xoff lda
  z_temp lo cmp.z
  :357 beq
  :357 bcc
  pf_text_xoff dec
  rts
l: :357

  39 lda.#
  pf_text_xoff sta
  pf_text_pos lda
  9 cmp.#
  :358 bcs
  pf_text_pos inc
  rts
l: :358
  1 lda.#
  pf_text_state sta
  rts



l: pf_draw_char_edge

  pf_char_hgt inc
  pf_char_hgt lda
  33 5 2 * - cmp.#
  :359 bcs
  rts
l: :359
  sec
  33 5 2 * - sbc.#
  lsr.a

  z_temp lo sta.z
  5 lda.#
  sec
  z_temp lo sbc.z

  z_temp lo sta.z
  asl.a
  clc
  z_temp lo adc.z
  tax

  pf_char_pos 0 + lda
  clc
  5 adc.#
  z_dst lo 0 + sta.z
  pf_char_pos 1 + lda
  0 adc.#
  z_dst lo 1 + sta.z

  10 lda.#
  z_cnt lo sta.z

l: @loop.27

  0 ldy.#
  pf_edge_zoom 0 + lda.x
  z_dst sta.ziy
  iny
  pf_edge_zoom 1 + lda.x
  z_dst sta.ziy
  iny
  pf_edge_zoom 2 + lda.x
  z_dst sta.ziy

  txa
  clc
  6 3 * adc.#
  tax

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :360 bcc
  z_dst lo 1 + inc.z
l: :360

  z_cnt lo dec.z
  @loop.27 bne

l: @done.11

  rts



l: pf_show_pic_from_left

  screen 2 40 * + 21 + lo lda.#
  pf_char_pos 0 + sta
  screen 2 40 * + 21 + hi lda.#
  pf_char_pos 1 + sta
  0 lda.#
  pf_char_hgt sta

  33 ldx.#
l: :361
  txa
  pha

  wait_frame jsr

  pf_l_scroll_right jsr
  pf_unrle_column_left jsr
  pf_draw_char_edge jsr
  pf_picture_noise_left jsr

  pla
  tax
  dex
  :361 bne

  rts



l: pf_show_pic_from_right

  screen 2 40 * + 6 + lo lda.#
  pf_char_pos 0 + sta
  screen 2 40 * + 6 + hi lda.#
  pf_char_pos 1 + sta
  0 lda.#
  pf_char_hgt sta

  33 ldx.#
l: :362
  txa
  pha

  wait_frame jsr

  pf_r_scroll_left jsr
  pf_unrle_column_right jsr
  pf_draw_char_edge jsr
  pf_picture_noise_right jsr

  pla
  tax
  dex
  :362 bne

  rts




\ A=animation frame number

z_temp 0 + =: z_pf_src_off
z_temp 1 + =: z_pf_xoff
z_temp 2 + =: z_pf_off
z_temp 3 + =: z_pf_offm

l: pf_unrle_char

  63 and.#
  clc
  pf_char_glyph adc
  tax
  pf_frame_seq_1 lda.x
  pf_flip_flag sta

  asl.a
  tax

  pf_frames_ptr 0 + lda.x
  z_src lo 0 + sta.z
  pf_frames_ptr 1 + lda.x
  z_src lo 1 + sta.z

  pf_flip_flag ldy
  :363 bpl

  pf_tiles_flip lo lda.#
  z_dst lo 0 + sta.z
  pf_tiles_flip hi lda.#
  z_dst lo 1 + sta.z
  0 10 - 255 and lda.#
  pf_xoffx sta
  12 10 * lda.#
  :364 jmp
l: :363
  pf_tiles_normal lo lda.#
  z_dst lo 0 + sta.z
  pf_tiles_normal hi lda.#
  z_dst lo 1 + sta.z
  10 lda.#
  pf_xoffx sta
  0 lda.#
l: :364
  z_pf_xoff lo sta.z

  0 lda.#
  z_pf_src_off lo sta.z
  13 lda.#
  z_cnt lo sta.z

l: @loop1.17

  z_pf_xoff lo lda.z
  z_pf_off lo sta.z
  clc
  10 adc.#
  z_pf_offm lo sta.z

l: @loop2.10

  z_pf_src_off lo ldy.z
  z_src lda.ziy
  iny
  z_pf_src_off lo sty.z

  tay
  $e0 and.#
  @seq bne

  tya
  31 and.#
  tay
  z_dst lda.ziy

  z_pf_off lo ldy.z

  :noname 10 0 do
  pf_flipbuf i + sta.y
  loop ; execute

  @next.15 jmp

l: @seq

  lsr.a
  lsr.a
  lsr.a
  lsr.a
  lsr.a
  tax
  5 cpx.#
  :365 bcc
  inx
l: :365

  tya
  31 and.#
  tay
  z_dst lda.ziy

  z_pf_off lo ldy.z

l: @loop3.4

  pf_flipbuf sta.y
  iny
  dex
  @loop3.4 bne

  z_pf_off lo sty.z

  z_pf_offm lo cpy.z
  @loop2.10 bcc

l: @next.15

  z_pf_xoff lo lda.z
  clc
  pf_xoffx adc
  z_pf_xoff lo sta.z

  z_cnt lo dec.z
  @loop1.17 bne

  rts



l: pf_unrle_column_left

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z
  pf_unrle_column jmp

l: pf_unrle_column_right

  screen 39 + lo lda.#
  z_dst lo 0 + sta.z
  screen 39 + hi lda.#
  z_dst lo 1 + sta.z

l: pf_unrle_column

  pf_rle_src 0 + lda
  z_src lo 0 + sta.z
  pf_rle_src 1 + lda
  z_src lo 1 + sta.z

  0 lda.#
  z_cnt lo sta.z
  z_temp lo sta.z  \ prev byte

l: @loop.28

  0 ldy.#
  z_src lda.ziy
  z_src lo 0 + inc.z
  :366 bne
  z_src lo 1 + inc.z
l: :366
  $60 cmp.#
  @norle bne
  z_src lda.ziy
  z_src lo 0 + inc.z
  :367 bne
  z_src lo 1 + inc.z
l: :367
  tax
  @push jmp

l: @norle

  z_temp lo sta.z
  1 ldx.#

l: @push

l: @push1

  z_temp lo lda.z
  z_dst sta.ziy
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :368 bcc
  z_dst lo 1 + inc.z
l: :368
  z_cnt lo inc.z
  dex
  @push1 bne


  z_cnt lo lda.z
  25 cmp.#
  @loop.28 bcc

  z_src lo 0 + lda.z
  pf_rle_src 0 + sta
  z_src lo 1 + lda.z
  pf_rle_src 1 + sta

  rts



l: pf_scroll_down_row

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :369 bcc
  z_src lo 1 + inc.z
l: :369
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :370 bcc
  z_dst lo 1 + inc.z
l: :370

  rts



l: pf_r_scroll_left

  screen 1 + lo lda.#
  z_src lo 0 + sta.z
  screen 1 + hi lda.#
  z_src lo 1 + sta.z
  screen 0 + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 + hi lda.#
  z_dst lo 1 + sta.z

  25 8 - ldx.#

l: @loop1.18

  40 17 - ldy.#

  \ .repeat 17-1
l: :371
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  40 17 - 17 1 - + cpy.#
  :371 bne
  \ .endrepeat

  pf_scroll_down_row jsr

  dex
  :372 beq
  @loop1.18 jmp
l: :372

  8 ldx.#

l: @loop2.11

  40 33 - ldy.#

  \ .repeat 33-1
l: :373
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  z_src lda.ziy
  z_dst sta.ziy
  iny
  40 33 - 33 1 - + cpy.#
  :373 bne
  \ .endrepeat

  pf_scroll_down_row jsr

  dex
  :374 beq
  @loop2.11 jmp
l: :374

  rts



l: pf_r_scroll_right

  screen 0 + lo lda.#
  z_src lo 0 + sta.z
  screen 0 + hi lda.#
  z_src lo 1 + sta.z
  screen 1 + lo lda.#
  z_dst lo 0 + sta.z
  screen 1 + hi lda.#
  z_dst lo 1 + sta.z

  25 8 - ldx.#

l: @loop1.19

  38 ldy.#

  \ .repeat 17-1
l: :375
  z_src lda.ziy
  z_dst sta.ziy
  dey
  38 17 1 - - cpy.#
  :375 bne
  \ .endrepeat
  $20 lda.#
  z_dst sta.ziy

  pf_scroll_down_row jsr

  dex
  :376 beq
  @loop1.19 jmp
l: :376

  8 ldx.#

l: @loop2.12

  38 ldy.#

  \ .repeat 33-1
l: :377
  z_src lda.ziy
  z_dst sta.ziy
  dey
  38 33 1 - - cpy.#
  :377 bne
  \ .endrepeat
  $20 lda.#
  z_dst sta.ziy

  pf_scroll_down_row jsr

  dex
  :378 beq
  @loop2.12 jmp
l: :378

  rts



l: pf_l_scroll_right

  screen 0 + lo lda.#
  z_src lo 0 + sta.z
  screen 0 + hi lda.#
  z_src lo 1 + sta.z
  screen 1 + lo lda.#
  z_dst lo 0 + sta.z
  screen 1 + hi lda.#
  z_dst lo 1 + sta.z

  25 8 - ldx.#

l: @loop1.20

  17 2 - ldy.#

  :noname 17 1 - 0 do
  z_src lda.ziy
  z_dst sta.ziy
  dey
  loop ; execute

  pf_scroll_down_row jsr

  dex
  :379 beq
  @loop1.20 jmp
l: :379

  8 ldx.#

l: @loop2.13

  33 2 - ldy.#

  :noname 33 1 - 0 do
  z_src lda.ziy
  z_dst sta.ziy
  dey
  loop ; execute

  pf_scroll_down_row jsr

  dex
  :380 beq
  @loop2.13 jmp
l: :380

  rts



l: pf_l_scroll_left

  screen 1 + lo lda.#
  z_src lo 0 + sta.z
  screen 1 + hi lda.#
  z_src lo 1 + sta.z
  screen 0 + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 + hi lda.#
  z_dst lo 1 + sta.z

  25 8 - ldx.#

l: @loop1.21

  0 ldy.#

  :noname 17 1 - 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute
  $20 lda.#
  z_dst sta.ziy

  pf_scroll_down_row jsr

  dex
  :381 beq
  @loop1.21 jmp
l: :381

  8 ldx.#

l: @loop2.14

  0 ldy.#

  :noname 33 1 - 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute
  $20 lda.#
  z_dst sta.ziy

  pf_scroll_down_row jsr

  dex
  :382 beq
  @loop2.14 jmp
l: :382

  rts



l: pf_picture_noise_left

  screen 0 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 0 40 * + hi lda.#
  z_src lo 1 + sta.z
  17 ldy.#
  25 8 - ldx.#
  pf_picture_noise_area jsr

  screen 25 8 - 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 25 8 - 40 * + hi lda.#
  z_src lo 1 + sta.z
  33 ldy.#
  8 ldx.#
  pf_picture_noise_area jsr

  pf_picture_noise_step jmp



l: pf_picture_noise_right

  screen 0 40 * + 40 17 - + lo lda.#
  z_src lo 0 + sta.z
  screen 0 40 * + 40 17 - + hi lda.#
  z_src lo 1 + sta.z
  17 ldy.#
  25 8 - ldx.#
  pf_picture_noise_area jsr

  screen 25 8 - 40 * + 40 33 - + lo lda.#
  z_src lo 0 + sta.z
  screen 25 8 - 40 * + 40 33 - + hi lda.#
  z_src lo 1 + sta.z
  33 ldy.#
  8 ldx.#
  pf_picture_noise_area jsr

  pf_picture_noise_step jmp



l: pf_picture_noise_area

  rand8 jsr

  z_cnt lo sty.z
  z_temp lo stx.z

  pf_noise_off ldy

l: @loop.29

  z_src lda.ziy
  $20 cmp.#
  @skip' beq
  tax
  chr_to_density lda.x
  z_temp lo 1 + sta.z
  frame_cnt eor
  rand_seed_1 eor
  7 and.#
  z_temp lo 1 + eor.z
  2 cmp.#
  :383 bcs
  2 adc.#
l: :383
  tax
  density_to_chr lda.x
  z_src sta.ziy

l: @skip'

  tya
  clc
  pf_noise_step adc.#
  tay
  z_cnt lo cmp.z
  @loop.29 bcc
  sec
  z_cnt lo sbc.z
  tay

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :384 bcc
  z_src lo 1 + inc.z
l: :384

  z_temp lo dec.z
  @loop.29 bne

  rts


l: pf_picture_noise_step

  pf_noise_off inc
  pf_noise_off lda
  pf_noise_step cmp.#
  :385 bcc
  sec
  pf_noise_step sbc.#
l: :385
  pf_noise_off sta

  rts



l: pf_draw_char

  pf_char_pos 0 + lda
  z_dst lo 0 + sta.z
  pf_char_pos 1 + lda
  z_dst lo 1 + sta.z

  0 ldx.#
  0 ldy.#
  clc

l: @loop1.22

  :noname 13 0 do
  pf_flipbuf i 10 * + lda.x
  z_dst sta.ziy
  iny
  loop ; execute

  \ clc
  tya
  40 13 - adc.#
  tay
  :386 bcc
  z_dst lo 1 + inc.z
  clc
l: :386

  inx
  10 cpx.#
  @loop1.22 bne

  rts


l: pf_text
  $20 db $10 db $05 db $12 db $13 db $0f db $0e db $01 db $0c db $20 db
  $05 db $0c db $05 db $03 db $14 db $12 db $0f db $0e db $09 db $03 db
  $14 db $12 db $01 db $0e db $13 db $01 db $03 db $14 db $0f db $12 db

l: pf_edge_zoom  \ 6 frames 3x10 from full height to empty
  $42 db $20 db $5d db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $59 db $20 db $54 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $59 db $20 db $54 db $67 db $20 db $65 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $59 db $20 db $54 db $67 db $20 db $65 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $59 db $20 db $54 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $48 db $20 db $47 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $5d db $20 db $42 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $42 db $20 db $5d db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

  fload petflip.fs
  fload petflip2.fs

l: pf_picture_1
  s" picture_1.bin" incbin
l: pf_picture_2
  s" picture_2.bin" incbin
l: pf_picture_3
  s" picture_3.bin" incbin



l: pf_flipbuf 130 ds

l: pf_char_frame
  0 dw
l: pf_char_frame_dx
  0 dw
l: pf_flip_flag
  0 db
l: pf_xoffx
  0 db
l: pf_rle_src
  0 dw
l: pf_noise_off
  0 db
l: pf_char_pos
  0 dw
l: pf_char_hgt
  0 db
l: pf_text_state
  0 db
l: pf_text_xoff
  0 db
l: pf_text_pos
  0 db
l: pf_text_off
  0 dw
l: pf_noise_side
  0 db
l: pf_char_glyph
  0 db
l: pf_done
  0 db
l: pf_char_frame_0
  0 db
l: pf_char_frame_1
  0 db
l: pf_char_frame_2
  0 db
l: pf_char_frame_delay
  0 db
