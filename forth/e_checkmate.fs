\ e_checkmate.fs - from e_checkmate.s by tools/s2fs.py

forward cm_sprite_x cm_sprite_y cm_sprite_w cm_sprite_h cm_scene cm_put_sprite_mem checkmate_zoom checkmate_scroll
forward checkmate_my_move checkmate_anim_move checkmate_outro cm_frame cm_zoom_data cm_size cm_color cm_xoff
forward cm_yoff cm_buf_normal cm_buf_invert :311 @draw_normal @draw_invert @next.11 :312
forward :313 :314 :315 :316 :317 :318 :319 :320
forward cm_scroll_text cm_my_move :323 cm_sprite_cnt cm_put_sprite_transp cm_put_sprite cm_fade_fill cm_block_to_id
forward cm_rand_buf :327 cm_fade_table :328 :329 :330 :331 :332
forward cm_pawn_sprite cm_pawn_mask @copy @next.12 :333 :334 :335 :336
forward :337 :338

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_checkmate

  9 lda.#
  cm_sprite_x sta
  13 lda.#
  cm_sprite_y sta
  9 lda.#
  cm_sprite_w sta
  11 lda.#
  cm_sprite_h sta

  cm_scene 13 40 * + 9 + lo lda.#
  z_dst lo 0 + sta.z
  cm_scene 13 40 * + 9 + hi lda.#
  z_dst lo 1 + sta.z

  cm_put_sprite_mem jsr

  wait_marker jsr

  checkmate_zoom jsr

  wait_marker jsr

  checkmate_scroll jsr

  wait_marker jsr

  checkmate_my_move jsr

  wait_marker jsr

  checkmate_anim_move jsr

  wait_marker jsr

  checkmate_outro jmp  \ jsr:rts



l: checkmate_zoom

  0 lda.#
  cm_frame sta

l: @zoom_loop

  \ prepare line buffers

  cm_frame lda
  asl.a
  asl.a
  tax
  cm_zoom_data 0 + lda.x
  cm_size sta
  cm_zoom_data 1 + lda.x
  cm_color sta
  cm_zoom_data 2 + lda.x
  cm_xoff sta
  cm_zoom_data 3 + lda.x
  cm_yoff sta

  0 ldx.#
  cm_color ldy

l: @loop1.11

  tya
  cm_buf_normal sta.x
  $80 eor.#
  cm_buf_invert sta.x

  cm_xoff inc
  cm_xoff lda
  cm_size cmp
  :311 bcc
  0 lda.#
  cm_xoff sta
  tya
  $80 eor.#
  tay
l: :311
  inx
  40 cpx.#
  @loop1.11 bne

  \ display grid frame

  wait_frame jsr
  wait_frame jsr
  wait_frame jsr
  wait_frame jsr

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

  24 ldx.#
  0 lda.#
  cm_color sta

l: @draw

  0 ldy.#
  cm_color lda
  @draw_normal beq
  @draw_invert jmp

l: @draw_normal

  :noname 40 0 do
  cm_buf_normal i + lda
  z_dst sta.ziy
  iny
  loop ; execute

  @next.11 jmp

l: @draw_invert

  :noname 40 0 do
  cm_buf_invert i + lda
  z_dst sta.ziy
  iny
  loop ; execute

l: @next.11


  cm_yoff inc
  cm_yoff lda
  cm_size cmp
  :312 bcc
  0 lda.#
  cm_yoff sta
  cm_color lda
  1 eor.#
  cm_color sta
l: :312

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :313 bcc
  z_dst lo 1 + inc.z
l: :313

  dex
  :314 beq
  @draw jmp
l: :314


  cm_frame inc
  cm_frame lda
  12 cmp.#
  :315 bcs
  @zoom_loop jmp
l: :315

  rts



l: checkmate_scroll

  cm_scene 25 40 * + lo lda.#
  z_temp lo 0 + sta.z
  cm_scene 25 40 * + hi lda.#
  z_temp lo 1 + sta.z

  26 lda.#
  z_cnt lo sta.z

l: @loop.24

  wait_frame jsr

  screen 23 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 23 40 * + hi lda.#
  z_dst lo 1 + sta.z
  screen 22 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 22 40 * + hi lda.#
  z_src lo 1 + sta.z

  23 ldx.#

l: @scroll1'

  0 ldy.#

  :noname 40 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute

  z_src lo 0 + lda.z
  sec
  40 sbc.#
  z_src lo 0 + sta.z
  :316 bcs
  z_src lo 1 + dec.z
l: :316

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :317 bcs
  z_dst lo 1 + dec.z
l: :317

  dex
  :318 beq
  @scroll1' jmp
l: :318


  0 ldy.#

  :noname 40 0 do
  z_temp lda.ziy
  screen i + sta
  iny
  loop ; execute

  z_temp lo 0 + lda.z
  sec
  40 sbc.#
  z_temp lo 0 + sta.z
  :319 bcs
  z_temp lo 1 + dec.z
l: :319


  z_cnt lo dec.z
  :320 beq
  @loop.24 jmp
l: :320

  rts



l: checkmate_my_move

  \ clear room for the scroll

  39 ldx.#

l: @clear.2

  wait_frame jsr

  4 ldy.#
l: :321
  $20 lda.#
  screen 10 40 * + sta.x
  screen 11 40 * + sta.x
  screen 12 40 * + sta.x
  screen 13 40 * + sta.x
  screen 14 40 * + sta.x
  dex
  dey
  :321 bne

  txa
  @clear.2 bpl


  \ scroll in

  0 lda.#
  z_cnt lo sta.z

l: @scroll_in

  wait_frame jsr

  cm_scroll_text jsr

  z_cnt lo ldx.z
  cm_my_move 0 40 * + lda.x
  screen 11 40 * + 38 + sta
  cm_my_move 1 40 * + lda.x
  screen 12 40 * + 38 + sta
  cm_my_move 2 40 * + lda.x
  screen 13 40 * + 38 + sta
  inx
  cm_my_move 0 40 * + lda.x
  screen 11 40 * + 39 + sta
  cm_my_move 1 40 * + lda.x
  screen 12 40 * + 39 + sta
  cm_my_move 2 40 * + lda.x
  screen 13 40 * + 39 + sta

  z_cnt lo inc.z
  z_cnt lo inc.z
  z_cnt lo lda.z
  40 cmp.#
  @scroll_in bne


  \ scroll out

  wait_marker jsr

  0 lda.#
  z_cnt lo sta.z

l: @scroll_out

  wait_frame jsr

  cm_scroll_text jsr

  $20 lda.#
  screen 11 40 * + 38 + sta
  screen 12 40 * + 38 + sta
  screen 13 40 * + 38 + sta
  screen 11 40 * + 39 + sta
  screen 12 40 * + 39 + sta
  screen 13 40 * + 39 + sta

  z_cnt lo inc.z
  z_cnt lo inc.z
  z_cnt lo lda.z
  40 cmp.#
  @scroll_out bne


  \ restore

  39 ldx.#

l: @restore

  wait_frame jsr

  4 ldy.#
l: :322
  screen 0 40 * + lda.x
  screen 10 40 * + sta.x
  screen 11 40 * + sta.x
  screen 23 40 * + lda.x
  screen 12 40 * + sta.x
  screen 13 40 * + sta.x
  screen 14 40 * + sta.x
  dex
  dey
  :322 bne

  txa
  @restore bpl

  rts



l: checkmate_anim_move

  \ clean the back for the pawn

  cm_scene 12 40 * + 7 + lo lda.#
  z_dst lo 0 + sta.z
  cm_scene 12 40 * + 7 + hi lda.#
  z_dst lo 1 + sta.z

  13 ldx.#

l: @fill1

  $a0 lda.#
  0 ldy.#

l: @fill2

  z_dst sta.ziy
  iny
  13 cpy.#
  @fill2 bne

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :323 bcc
  z_dst lo 1 + inc.z
l: :323
  dex
  @fill1 bne


  12 lda.#
  cm_sprite_cnt sta

l: @move

  wait_frame jsr
  wait_frame jsr

  cm_put_sprite_transp jsr

  cm_sprite_x inc
  cm_sprite_y dec

  cm_sprite_cnt dec

  @move bne

  8 lda.#
  cm_sprite_cnt sta

l: @blink'

  2 ldx.#
  wait_frames jsr
  cm_put_sprite_transp jsr
  2 ldx.#
  wait_frames jsr
  cm_put_sprite jsr

  cm_sprite_cnt dec
  @blink' bne

  4 ldx.#
  wait_frames jsr

  cm_sprite_x inc
  cm_sprite_y dec
  cm_put_sprite jsr

  rts



l: checkmate_outro

  \ prepare reverse table to get brightness id from char code

  0 ldx.#
l: :324
  cm_fade_fill lda.x
  tay
  txa
  cm_block_to_id sta.y
  inx
  16 cmp.#
  :324 bne


  \ prepare random table

  0 ldx.#
l: :325
  rand8 jsr
  $30 and.#
  cm_rand_buf sta.x
  inx
  :325 bne

  0 ldx.#
l: :326
  cm_rand_buf lda.x
  cm_rand_buf 256 + sta.x
  cm_rand_buf 512 + sta.x
  inx
  40 cpx.#
  :326 bne


  0 lda.#
  z_cnt lo sta.z
  z_temp lo 1 + sta.z

l: @loop1.12

  wait_frame jsr
  wait_frame jsr

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

  24 lda.#
  z_temp lo sta.z

  cm_rand_buf hi 1 + lda.#
  z_src lo 1 + sta.z
  rand8 jsr
  63 and.#
  z_src lo 0 + sta.z

l: @loop2.6

  z_temp lo 1 + ldy.z
  iny
  5 cpy.#
  :327 bcc
  0 ldy.#
l: :327
  z_temp lo 1 + sty.z

  :noname 40 5 u/ 0 do

  z_dst lda.ziy
  tax
  cm_block_to_id lda.x
  clc
  z_src adc.ziy
  tax
  cm_fade_table lda.x
  z_dst sta.ziy
  tya
  clc
  5 adc.#
  tay

  loop ; execute

  z_src lo 0 + lda.z
  clc
  111 adc.#
  z_src lo 0 + sta.z

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :328 bcc
  z_dst lo 1 + inc.z
l: :328
  z_temp lo dec.z
  :329 beq
  @loop2.6 jmp
l: :329

  z_cnt lo inc.z
  z_cnt lo lda.z
  64 cmp.#
  :330 beq
  @loop1.12 jmp
l: :330

  rts



l: cm_scroll_text

  screen 11 40 * + 2 + lo lda.#
  z_src lo 0 + sta.z
  screen 11 40 * + 2 + hi lda.#
  z_src lo 1 + sta.z
  screen 11 40 * + 0 + lo lda.#
  z_dst lo 0 + sta.z
  screen 11 40 * + 0 + hi lda.#
  z_dst lo 1 + sta.z

  3 ldx.#

l: @loop1.13

  0 ldy.#

l: @loop2.7

  z_src lda.ziy
  z_dst sta.ziy
  iny
  38 cpy.#
  @loop2.7 bne

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :331 bcc
  z_src lo 1 + inc.z
l: :331
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :332 bcc
  z_dst lo 1 + inc.z
l: :332

  dex
  @loop1.13 bne

  rts



z_temp 4 + =: z_back
z_temp 6 + =: z_mask

l: cm_put_sprite_transp

  cm_sprite_y ldx
  scr40_table_l lda.x
  clc
  cm_sprite_x adc
  z_dst lo 0 + sta.z
  scr40_table_h lda.x
  0 adc.#
  z_dst lo 1 + sta.z

  z_dst lo 0 + lda.z
  sec
  screen lo sbc.#
  z_back lo 0 + sta.z
  z_dst lo 1 + lda.z
  screen hi sbc.#
  z_back lo 1 + sta.z

  z_back lo 0 + lda.z
  clc
  cm_scene lo adc.#
  z_back lo 0 + sta.z
  z_back lo 1 + lda.z
  cm_scene hi adc.#
  z_back lo 1 + sta.z

  cm_pawn_sprite lo lda.#
  z_src lo 0 + sta.z
  cm_pawn_sprite hi lda.#
  z_src lo 1 + sta.z

  cm_pawn_mask lo lda.#
  z_mask lo 0 + sta.z
  cm_pawn_mask hi lda.#
  z_mask lo 1 + sta.z

  cm_sprite_h lda
  z_cnt lo sta.z

l: @loop1.14

  0 ldy.#

l: @loop2.8

  z_mask lda.ziy
  $20 cmp.#
  @copy beq

  z_back lda.ziy
  $a0 cmp.#
  @copy beq

  z_dst sta.ziy
  @next.12 jmp

l: @copy

  z_src lda.ziy
  z_dst sta.ziy

l: @next.12

  iny
  cm_sprite_w cpy
  @loop2.8 bne

  z_src lo 0 + lda.z
  clc
  cm_sprite_w adc
  z_src lo 0 + sta.z
  :333 bcc
  z_src lo 1 + inc.z
l: :333
  z_mask lo 0 + lda.z
  clc
  cm_sprite_w adc
  z_mask lo 0 + sta.z
  :334 bcc
  z_mask lo 1 + inc.z
l: :334
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :335 bcc
  z_dst lo 1 + inc.z
l: :335
  z_back lo 0 + lda.z
  clc
  40 adc.#
  z_back lo 0 + sta.z
  :336 bcc
  z_back lo 1 + inc.z
l: :336

  z_cnt lo dec.z
  @loop1.14 bne

  rts



l: cm_put_sprite

  cm_sprite_y ldx
  scr40_table_l lda.x
  clc
  cm_sprite_x adc
  z_dst lo 0 + sta.z
  scr40_table_h lda.x
  0 adc.#
  z_dst lo 1 + sta.z

l: cm_put_sprite_mem

  cm_pawn_sprite lo lda.#
  z_src lo 0 + sta.z
  cm_pawn_sprite hi lda.#
  z_src lo 1 + sta.z

  cm_sprite_h lda
  z_cnt lo sta.z

l: @loop1.15

  0 ldy.#

l: @loop2.9

  z_src lda.ziy
  z_dst sta.ziy

l: @next.13

  iny
  cm_sprite_w cpy
  @loop2.9 bne

  z_src lo 0 + lda.z
  clc
  cm_sprite_w adc
  z_src lo 0 + sta.z
  :337 bcc
  z_src lo 1 + inc.z
l: :337
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :338 bcc
  z_dst lo 1 + inc.z
l: :338

  z_cnt lo dec.z
  @loop1.15 bne

  rts



l: cm_scene

  s" checkmate.bin" incbin

\ grid size, initial color, initial offset X,Y

l: cm_zoom_data

  2 db $20 db 0 db 0 db
  3 db $a0 db 1 db 0 db
  4 db $20 db 0 db 0 db
  5 db $a0 db 0 db 3 db
  6 db $20 db 4 db 0 db
  7 db $a0 db 1 db 2 db
  8 db $a0 db 4 db 4 db
  9 db $a0 db 7 db 6 db
  10 db $20 db 0 db 8 db
  11 db $20 db 2 db 10 db
  12 db $a0 db 4 db 0 db
  13 db $a0 db 6 db 1 db

l: cm_my_move

  $20 db $20 db $20 db $20 db $20 db $20 db $55 db $72 db $6e db $6e db $70 db $20 db $20 db $55 db $72 db $72 db $55 db $49 db $6e db $70 db $70 db $6e db
  $20 db $20 db $55 db $49 db $72 db $49 db $72 db $6e db $72 db $6e db $72 db $49 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $5d db $5d db $5d db $4a db $73 db $20 db $20 db $5d db $5d db $5d db $5d db $5d db $5d db $5d db $6b db $20 db
  $20 db $20 db $5d db $20 db $6b db $49 db $6b db $20 db $6b db $20 db $6b db $4b db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $7d db $71 db $6d db $4a db $4b db $20 db $20 db $7d db $71 db $6d db $4a db $4b db $4a db $7d db $6d db $7d db
  $6e db $20 db $4a db $4b db $7d db $6d db $6d db $7d db $6d db $7d db $71 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

l: cm_pawn_sprite

  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $7e db $62 db $7c db $a0 db $a0 db $a0 db
  $a0 db $a0 db $61 db $ff db $20 db $7f db $e1 db $a0 db $a0 db
  $a0 db $61 db $62 db $fc db $20 db $fe db $62 db $e1 db $a0 db
  $a0 db $61 db $7f db $7b db $20 db $6c db $ff db $e1 db $a0 db
  $a0 db $a0 db $62 db $e1 db $20 db $61 db $62 db $a0 db $a0 db
  $a0 db $ec db $e2 db $ff db $20 db $7f db $e2 db $fb db $a0 db
  $a0 db $6c db $e2 db $20 db $20 db $20 db $e2 db $7b db $a0 db
  $a0 db $7c db $e2 db $e2 db $e2 db $e2 db $e2 db $7e db $a0 db
  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db

l: cm_pawn_mask

  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $a0 db $20 db $a0 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $20 db $20 db $20 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $20 db $20 db $20 db $20 db $20 db $a0 db $a0 db
  $a0 db $a0 db $20 db $20 db $20 db $20 db $20 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $20 db $20 db $20 db $a0 db $a0 db $a0 db
  $a0 db $a0 db $a0 db $20 db $20 db $20 db $a0 db $a0 db $a0 db
  $a0 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $a0 db
  $a0 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $a0 db
  $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db $a0 db



  \ from full fill to empty

l: cm_fade_fill

  $a0 db $fe db $fc db $fb db $ec db $7f db $ff db $61 db $e1 db $62 db $e2 db $7e db $7c db $7b db $6c db $20 db

  \ replace with one of four values from a corresponding column

l: cm_fade_table

  $fe db $62 db $62 db $e2 db $e2 db $7e db $7c db $7e db $7c db $7b db $7e db $20 db $20 db $20 db $20 db $20 db
  $fc db $ff db $7f db $7f db $ff db $7e db $7c db $7e db $7c db $7b db $7e db $20 db $20 db $20 db $20 db $20 db
  $fb db $e1 db $61 db $e1 db $61 db $6c db $7b db $7b db $6c db $6c db $7c db $20 db $20 db $20 db $20 db $20 db
  $ec db $ff db $7f db $7f db $ff db $6c db $7b db $7b db $6c db $6c db $7c db $20 db $20 db $20 db $20 db $20 db





l: cm_frame 0 db
l: cm_size 0 db
l: cm_color 0 db
l: cm_xoff 0 db
l: cm_yoff 0 db
l: cm_sprite_x 0 db
l: cm_sprite_y 0 db
l: cm_sprite_w 0 db
l: cm_sprite_h 0 db
l: cm_sprite_cnt 0 db

l: cm_buf_normal 40 ds
l: cm_buf_invert 40 ds
l: cm_rand_buf 768 ds
l: cm_block_to_id 256 ds
