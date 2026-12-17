\ e_greets.fs - from e_greets.s by tools/s2fs.py

forward wf_done greets_stars_init greets_text_init greets_intro greets_waveform greets_outro greets_draw_scroll greets_stars_update
forward greets_scroll wf_wave_width wf_wave_shape wf_wave_amp wf_wave_amp_dx wf_wave_frame wf_wave_amp_max wf_frame_cnt
forward :414 :415 :416 @nowave :417 wf_wave_sine :418 :419
forward :420 waveform_calculate :421 :422 :423 :424 waveform_render greets_text_update
forward wf_text_done :425 @fadeout :426 @next.18 @done.14 wf_tile_buf_center wf_tile_buf_top
forward wf_tile_buf_bottom wf_tile_buf_front wf_tile_buf_sx wf_bit_start :428 :429 @find_non_zero_done :430
forward @calc_right_next wf_tile_vert_line @calc_right_done :431 @calc_left_next :433 :432 wf_tile_vert_fill_right
forward wf_tile_vert_fill_left @fill_top_left_done @fill_top_left_next :434 @fill_top_right_done @fill_top_right_next :435 @fill_bottom_left_done
forward @fill_bottom_left_next :436 @fill_bottom_right_done @fill_bottom_right_next :437 wf_star_dx wf_star_x wf_stars_all
forward wf_star_yadr_l wf_star_yadr_h :438 @next.19 @nospawn :439 :440 wf_amp_lines
forward wf_amp_routines_l wf_amp_routines_h :441 wf_render_fill1 :442 greets_list_top :443 greets_list_bottom
forward wf_text_ptr :444 :445 wf_text_len wf_text_pos wf_text_xoff :446 wf_text_pos_cnt
forward :447 :448 wf_text_x wf_text_delay' :449 :450 :451 @next.20
forward :452 wf_text_state @state1 :453 :454 :455 :456 :457
forward :458 :459

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

2 =: wf_text_range
30 =: wf_text_delay


l: e_greets

  0 lda.#
  wf_done sta

  greets_stars_init jsr
  greets_text_init jsr

  greets_intro jsr
  greets_waveform jsr
  greets_outro jmp



l: greets_intro

  0 ldx.#

l: :407
  txa
  pha

  wait_frame jsr

  greets_draw_scroll jsr
  greets_stars_update jsr

  pla
  tax
  inx
  80 cpx.#
  :407 bne

  0 ldx.#

l: :408
  txa
  pha

  wait_frame jsr

  greets_stars_update jsr

  pla
  tax
  inx
  50 cpx.#
  :408 bne

  80 ldx.#

l: :409
  txa
  pha

  wait_frame jsr

  greets_draw_scroll jsr
  greets_stars_update jsr

  pla
  tax
  inx
  120 cpx.#
  :409 bne

  rts



l: greets_outro

  120 ldx.#

l: :410
  txa
  pha

  wait_frame jsr
  greets_draw_scroll jsr
  greets_stars_update jsr

  pla
  tax
  inx
  160 cpx.#
  :410 bne

  0 ldx.#
l: :411
  txa
  pha

  wait_frame jsr

  greets_stars_update jsr

  pla
  tax
  inx
  50 cpx.#
  :411 bne

  160 ldx.#
l: :412
  txa
  pha

  wait_frame jsr
  greets_draw_scroll jsr
  greets_stars_update jsr

  pla
  tax
  inx
  241 cpx.#
  :412 bne

  rts



l: greets_draw_scroll

  0 ldy.#
l: :413
  greets_scroll lda.x
  screen 12 40 * + sta.y
  inx
  iny
  40 cpy.#
  :413 bne

  rts



l: greets_waveform

  8 2 lshift lo lda.#
  wf_wave_width 0 + sta
  8 2 lshift hi lda.#
  wf_wave_width 1 + sta
  0 lda.#
  wf_wave_shape sta
  0 lda.#  \ 0..7
  wf_wave_amp sta
  0 lda.#
  wf_wave_amp_dx sta
  wf_wave_frame sta
  wf_wave_amp_max sta
  wf_frame_cnt sta

l: @scene_loop'

  petplay_get_wave jsr

  lsr.a
  lsr.a
  lsr.a
  lsr.a

  :414 beq
  wf_wave_shape sta
  2 lda.#
  :415 jmp
l: :414
  1 negate lo lda.#
l: :415
  wf_wave_amp_dx sta

  wf_wave_shape lda
  :416 bne
  2 lda.#
  wf_wave_width 1 + sta
  0 lda.#
  wf_wave_width 0 + sta
  @nowave jmp
l: :416
  petplay_get_pitch jsr

  0 cpx.#
  :417 bne
  0 cmp.#
  :417 bne
  2 lda.#
  wf_wave_width 1 + sta
  0 lda.#
  wf_wave_width 0 + sta
  @nowave jmp
l: :417

  z_temp lo stx.z

  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  wf_wave_width 0 + sta
  z_temp lo lda.z
  wf_wave_width 1 + sta

  wf_wave_frame lda
  wf_wave_frame inc
  \ lsr a
  15 and.#
  tax
  wf_wave_width 0 + lda
  clc
  wf_wave_sine adc.x
  wf_wave_width 0 + sta
  :418 bcc
  wf_wave_width 1 + inc
l: :418
  wf_wave_width 1 + lda
  :419 bne
  wf_wave_width 0 + lda
  8 cmp.#
  :419 bcs
  8 lda.#
  wf_wave_width 0 + sta
l: :419

l: @nowave

  wf_frame_cnt lda
  1 and.#
  :420 beq
  waveform_calculate jsr
l: :420

  wf_wave_amp_max lda
  lsr.a
  lsr.a
  z_temp lo sta.z

  wf_wave_amp lda
  clc
  wf_wave_amp_dx adc
  :421 bpl
  0 lda.#
l: :421
  7 cmp.#
  :422 bcc
  7 lda.#
l: :422

  z_temp lo cmp.z
  :423 bcc
  z_temp lo lda.z
l: :423
  wf_wave_amp sta


  wait_frame jsr

  wf_frame_cnt lda
  1 and.#
  :424 beq
  waveform_render jsr
l: :424

  greets_stars_update jsr
  greets_text_update jsr

  wf_frame_cnt inc

  \ jsr check_marker
  \ beq :+
  \ sta wf_done
\ :
  wf_text_done 0 + lda
  :425 beq
  wf_text_done 0 + lda
  :425 beq
  wf_done sta
l: :425

  wf_done lda
  @fadeout bne

l: @fadein

  wf_wave_amp_max lda
  7 4 * cmp.#
  :426 bcs
  wf_wave_amp_max inc
l: :426
  @next.18 jmp

l: @fadeout

  wf_wave_amp_max lda
  @done.14 beq
  wf_wave_amp_max dec

l: @next.18

  @scene_loop' jmp

l: @done.14

  rts



z_temp 4 + =: z_sx  \ word
z_temp 6 + =: z_bit0  \ byte
z_temp 7 + =: z_bit1  \ byte

l: waveform_calculate


  \ reset buffers

  0 ldx.#
l: :427
  $20 lda.#
  wf_tile_buf_center sta.x
  wf_tile_buf_top sta.x
  wf_tile_buf_bottom sta.x
  $00 lda.#
  wf_tile_buf_front sta.x
  $ff lda.#
  wf_tile_buf_sx sta.x
  inx
  40 cpx.#
  :427 bne


  \ find first bit change

l: @find_non_zero

  $01 lda.#
  z_bit0 lo sta.z
  wf_bit_start sta
  $02 lda.#
  z_bit1 lo sta.z

  8 ldx.#

l: @find_non_zero_loop

  wf_wave_shape lda
  z_bit0 lo and.z
  z_temp lo sta.z
  wf_wave_shape lda
  z_bit1 lo and.z
  :428 beq
  z_bit0 lo lda.z
l: :428
  z_temp lo cmp.z
  :429 beq

  z_bit0 lo lda.z
  wf_bit_start sta
  @find_non_zero_done jmp
l: :429

  z_bit0 lo lda.z
  $80 cmp.#
  z_bit0 lo rol.z
  z_bit1 lo lda.z
  $80 cmp.#
  z_bit1 lo rol.z

  dex
  @find_non_zero_loop bne

l: @find_non_zero_done

  \ render wave transitions in the central line, from the center as well

l: @calc_right

  320 2 u/ 2 lshift lo lda.#
  z_sx lo 0 + sta.z
  320 2 u/ 2 lshift hi lda.#
  z_sx lo 1 + sta.z
  wf_bit_start lda
  z_bit0 lo sta.z
  $80 cmp.#
  rol.a
  z_bit1 lo sta.z

l: @calc_right_loop

  wf_wave_shape lda
  z_bit0 lo and.z
  z_temp lo sta.z
  wf_wave_shape lda
  z_bit1 lo and.z
  :430 beq
  z_bit0 lo lda.z
l: :430
  z_temp lo cmp.z
  @calc_right_next beq

l: @calc_right_change

  z_sx lo 1 + lda.z
  z_temp lo sta.z
  z_sx lo 0 + lda.z
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  pha
  7 and.#
  tay
  pla
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  tax

  wf_tile_vert_line lda.y
  wf_tile_buf_center sta.x
  tya
  wf_tile_buf_sx sta.x
  wf_wave_shape lda
  z_bit0 lo and.z
  wf_tile_buf_front sta.x

l: @calc_right_next

  z_bit0 lo lda.z
  $80 cmp.#
  z_bit0 lo rol.z
  z_bit1 lo lda.z
  $80 cmp.#
  z_bit1 lo rol.z

  z_sx lo 0 + lda.z
  clc
  wf_wave_width 0 + adc
  z_sx lo 0 + sta.z
  z_sx lo 1 + lda.z
  wf_wave_width 1 + adc
  z_sx lo 1 + sta.z

  \ lda <Z_SX+1
  320 2 lshift hi cmp.#
  @calc_right_loop bcc
  @calc_right_done bne
  z_sx lo 0 + lda.z
  320 2 lshift lo cmp.#
  @calc_right_loop bcc

l: @calc_right_done

  320 2 u/ 2 lshift lo lda.#
  z_sx lo 0 + sta.z
  320 2 u/ 2 lshift hi lda.#
  z_sx lo 1 + sta.z
  wf_bit_start lda
  z_bit0 lo sta.z
  $80 cmp.#
  rol.a
  z_bit1 lo sta.z

l: @calc_left

  320 2 u/ 2 lshift lo lda.#
  z_sx lo 0 + sta.z
  320 2 u/ 2 lshift hi lda.#
  z_sx lo 1 + sta.z
  wf_bit_start lda
  z_bit0 lo sta.z
  $80 cmp.#
  rol.a
  z_bit1 lo sta.z

l: @calc_left_loop

  wf_wave_shape lda
  z_bit0 lo and.z
  z_temp lo sta.z
  wf_wave_shape lda
  z_bit1 lo and.z
  :431 beq
  z_bit0 lo lda.z
l: :431
  z_temp lo cmp.z
  @calc_left_next beq

l: @calc_left_change

  z_sx lo 1 + lda.z
  z_temp lo sta.z
  z_sx lo 0 + lda.z
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  pha
  7 and.#
  tay
  pla
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  z_temp lo lsr.z
  ror.a
  tax

  wf_tile_vert_line lda.y
  wf_tile_buf_center sta.x
  tya
  wf_tile_buf_sx sta.x
  wf_wave_shape lda
  z_bit0 lo and.z
  wf_tile_buf_front sta.x

l: @calc_left_next

  z_bit0 lo lda.z
  ror.a
  z_bit0 lo ror.z
  z_bit1 lo lda.z
  ror.a
  z_bit1 lo ror.z

  z_sx lo 0 + lda.z
  sec
  wf_wave_width 0 + sbc
  z_sx lo 0 + sta.z
  z_sx lo 1 + lda.z
  wf_wave_width 1 + sbc
  z_sx lo 1 + sta.z
  @calc_left_loop bpl

l: @calc_left_done


  \ render the connected front top/bottom tiles

  0 ldx.#

l: @connect_loop

  wf_tile_buf_center lda.x
  $20 cmp.#
  :433 beq
  wf_tile_buf_front lda.x
  :432 bne
  wf_tile_buf_sx lda.x
  z_temp lo sta.z
  7 eor.#
  tay
  wf_tile_vert_fill_right lda.y
  wf_tile_buf_top sta.x
  z_temp lo ldy.z
  wf_tile_vert_fill_left lda.y
  wf_tile_buf_bottom sta.x
  :433 jmp
l: :432
  wf_tile_buf_sx lda.x
  tay
  pha
  wf_tile_vert_fill_left lda.y
  wf_tile_buf_top sta.x
  pla
  7 eor.#
  tay
  wf_tile_vert_fill_right lda.y
  wf_tile_buf_bottom sta.x
l: :433

  inx
  40 cpx.#
  @connect_loop bne


  \ fill the gaps at the top

  20 ldx.#

l: @fill_top_left1

  40 cpx.#
  @fill_top_left_done bcs

  wf_tile_buf_front lda.x
  @fill_top_left_next bne
  wf_tile_buf_top lda.x
  $20 cmp.#
  @fill_top_left_next beq

  inx

l: @fill_top_left2

  40 cpx.#
  @fill_top_left_done bcs

  wf_tile_buf_top lda.x
  $20 cmp.#
  :434 beq
  inx
  @fill_top_left1 jmp
l: :434
  $a0 lda.#
  wf_tile_buf_top sta.x
  inx
  @fill_top_left2 jmp

l: @fill_top_left_next

  inx
  @fill_top_left1 jmp

l: @fill_top_left_done



  20 ldx.#

l: @fill_top_right1

  txa
  @fill_top_right_done bmi

  wf_tile_buf_front lda.x
  @fill_top_right_next beq
  wf_tile_buf_top lda.x
  $20 cmp.#
  @fill_top_right_next beq

  dex

l: @fill_top_right2

  txa
  @fill_top_right_done bmi

  wf_tile_buf_top lda.x
  $20 cmp.#
  :435 beq
  dex
  @fill_top_right1 jmp
l: :435
  $a0 lda.#
  wf_tile_buf_top sta.x
  dex
  @fill_top_right2 jmp

l: @fill_top_right_next

  dex
  @fill_top_right1 jmp

l: @fill_top_right_done


  \ fill the gaps at the bottom

  20 ldx.#

l: @fill_bottom_left1

  40 cpx.#
  @fill_bottom_left_done bcs

  wf_tile_buf_front lda.x
  @fill_bottom_left_next beq
  wf_tile_buf_bottom lda.x
  $20 cmp.#
  @fill_bottom_left_next beq

  inx

l: @fill_bottom_left2

  40 cpx.#
  @fill_bottom_left_done bcs

  wf_tile_buf_bottom lda.x
  $20 cmp.#
  :436 beq
  inx
  @fill_bottom_left1 jmp
l: :436
  $a0 lda.#
  wf_tile_buf_bottom sta.x
  inx
  @fill_bottom_left2 jmp

l: @fill_bottom_left_next

  inx
  @fill_bottom_left1 jmp

l: @fill_bottom_left_done



  20 ldx.#

l: @fill_bottom_right1

  txa
  @fill_bottom_right_done bmi

  wf_tile_buf_front lda.x
  @fill_bottom_right_next bne
  wf_tile_buf_bottom lda.x
  $20 cmp.#
  @fill_bottom_right_next beq

  dex

l: @fill_bottom_right2

  txa
  @fill_bottom_right_done bmi

  wf_tile_buf_bottom lda.x
  $20 cmp.#
  :437 beq
  dex
  @fill_bottom_right1 jmp
l: :437
  $a0 lda.#
  wf_tile_buf_bottom sta.x
  dex
  @fill_bottom_right2 jmp

l: @fill_bottom_right_next

  dex
  @fill_bottom_right1 jmp

l: @fill_bottom_right_done


  rts



l: greets_star_set_dx

  rand8 jsr
  3 and.#
  z_temp lo sta.z
  txa
  3 and.#
  sec
  z_temp lo adc.z
  1 adc.#
  wf_star_dx sta.x

  rts



l: greets_stars_init

  0 ldx.#

l: @loop.34

  255 lda.#
  wf_star_x sta.x

  greets_star_set_dx jsr

  inx
  wf_stars_all cpx.#
  @loop.34 bne

  rts



l: greets_stars_update

  0 ldx.#

l: @loop.35

  wf_star_yadr_l lda.x
  z_dst lo 0 + sta.z
  wf_star_yadr_h lda.x
  z_dst lo 1 + sta.z

  wf_star_x lda.x  \ erase star
  lsr.a
  lsr.a
  tay
  40 cpy.#
  :438 bcs
  $20 lda.#
  z_dst sta.ziy
l: :438

  wf_star_x lda.x
  sec
  wf_star_dx sbc.x
  wf_star_x sta.x
  @next.19 bcs
  wf_done lda
  @nospawn bne

  greets_star_set_dx jsr
  @next.19 jmp

l: @nospawn

  0 lda.#
  wf_star_dx sta.x

l: @next.19

  wf_star_x lda.x
  lsr.a  \ draw star
  lsr.a
  tay
  40 cpy.#
  :439 bcs
  $2e lda.#
  z_dst sta.ziy
l: :439

  inx
  wf_stars_all cpx.#
  @loop.35 bne

  rts



l: waveform_render

  screen 5 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 5 40 * + hi lda.#
  z_dst lo 1 + sta.z

  wf_wave_amp lda
  z_temp lo 2 + sta.z

  wf_wave_shape lda
  :440 bne
  z_temp lo 2 + sta.z
l: :440

  z_temp lo 2 + lda.z
  asl.a
  asl.a
  asl.a
  asl.a
  z_temp lo 2 + sta.z

  15 ldx.#

l: waveform_render_loop

  z_temp lo 2 + ldy.z
  z_temp lo 2 + inc.z
  wf_amp_lines lda.y
  tay
  wf_amp_routines_l lda.y
  z_temp lo 0 + sta.z
  wf_amp_routines_h lda.y
  z_temp lo 1 + sta.z

  0 ldy.#
  z_temp jmp.i

l: waveform_render_return

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :441 bcc
  z_dst lo 1 + inc.z
l: :441

  dex
  waveform_render_loop bne

  rts



l: wf_render_empty

  $20 lda.#
  wf_render_fill1 jmp


l: wf_render_fill

  $a0 lda.#

l: wf_render_fill1

  :noname 40 0 do
  z_dst sta.ziy
  iny
  loop ; execute

  waveform_render_return jmp


l: wf_render_center

  :noname 40 0 do
  wf_tile_buf_center i + lda
  z_dst sta.ziy
  iny
  loop ; execute

  waveform_render_return jmp


l: wf_render_top

  :noname 40 0 do
  wf_tile_buf_top i + lda
  z_dst sta.ziy
  iny
  loop ; execute

  waveform_render_return jmp


l: wf_render_bottom

  :noname 40 0 do
  wf_tile_buf_bottom i + lda
  z_dst sta.ziy
  iny
  loop ; execute

  waveform_render_return jmp



\ X=0,1

l: greets_text_next

  0 cpx.#
  :442 bne
  greets_list_top lo lda.#
  z_src lo 0 + sta.z
  greets_list_top hi lda.#
  z_src lo 1 + sta.z
  :443 jmp
l: :442
  greets_list_bottom lo lda.#
  z_src lo 0 + sta.z
  greets_list_bottom hi lda.#
  z_src lo 1 + sta.z
l: :443

  wf_text_ptr lda.x
  tay

l: @loop1.23

  z_src lda.ziy
  1 cmp.#
  :444 bne
  1 lda.#
  wf_text_done sta.x
  rts
l: :444
  $20 1 + cmp.#
  :445 bcs
  iny
  @loop1.23 jmp
l: :445

  tya
  wf_text_ptr sta.x

  0 lda.#
  wf_text_len sta.x
  wf_text_pos sta.x
  3 lda.#
  wf_text_xoff sta.x

l: @loop2.15

  z_src lda.ziy
  $20 cmp.#
  :446 bcc
  iny
  wf_text_len inc.x
  @loop2.15 jmp
l: :446

  wf_text_pos_cnt lda
  15 and.#
  asl.a
  z_temp lo sta.z
  40 lda.#
  sec
  wf_text_len sbc.x
  sec
  3 sbc.#
  sec
  z_temp lo sbc.z
  3 cmp.#
  :447 bpl
  3 lda.#
l: :447
  :448 bcs
  3 lda.#
l: :448
  wf_text_x sta.x

  wf_text_pos_cnt lda
  clc
  5 adc.#
  wf_text_pos_cnt sta

  rts



l: greets_text_init

  64 lda.#
  wf_text_delay' 0 + sta
  128 lda.#
  wf_text_delay' 1 + sta

  0 ldx.#
  greets_text_next jsr
  1 ldx.#
  greets_text_next jmp  \ jsr:rts



l: greets_text_update

  0 ldx.#

l: @loop.36

  0 cpx.#
  :449 bne
  screen 1 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 1 40 * + hi lda.#
  z_dst lo 1 + sta.z
  greets_list_top lo lda.#
  z_src lo 0 + sta.z
  greets_list_top hi lda.#
  z_src lo 1 + sta.z
  :450 jmp
l: :449
  screen 23 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 23 40 * + hi lda.#
  z_dst lo 1 + sta.z
  greets_list_bottom lo lda.#
  z_src lo 0 + sta.z
  greets_list_bottom hi lda.#
  z_src lo 1 + sta.z
l: :450

  wf_text_done lda.x
  :451 beq
  @next.20 jmp
l: :451

  wf_text_delay' lda.x
  :452 beq
  wf_text_delay' dec.x
  @next.20 jmp

l: :452

  wf_text_state lda.x
  @state1 bne

l: @state0

  wf_text_ptr lda.x
  clc
  wf_text_pos adc.x
  tay
  z_src lda.ziy
  $40 cmp.#
  :453 bcc
  $c0 eor.#
l: :453

  pha

  wf_text_x lda.x
  clc
  wf_text_pos adc.x
  clc
  wf_text_xoff adc.x
  tay

  pla
  z_dst sta.ziy
  iny
  $20 lda.#
  z_dst sta.ziy

  wf_text_xoff lda.x
  :454 beq
  wf_text_xoff dec.x
  @next.20 jmp
l: :454

  wf_text_range lda.#
  wf_text_xoff sta.x

  wf_text_pos lda.x
  clc
  1 adc.#
  wf_text_len cmp.x
  :455 bcs
  wf_text_pos inc.x
  @next.20 jmp
l: :455

  1 lda.#
  wf_text_state sta.x
  0 lda.#
  wf_text_pos sta.x
  wf_text_xoff sta.x
  wf_text_delay lda.#
  wf_text_delay' sta.x

  @next.20 jmp

l: @state1

  wf_text_ptr lda.x
  clc
  wf_text_pos adc.x
  tay
  z_src lda.ziy
  $40 cmp.#
  :456 bcc
  $c0 eor.#
l: :456

  pha

  wf_text_x lda.x
  clc
  wf_text_pos adc.x
  clc  \ intentional
  wf_text_xoff sbc.x
  tay

  pla
  z_dst sta.ziy
  iny
  $20 lda.#
  z_dst sta.ziy

  wf_text_xoff lda.x
  wf_text_range cmp.#
  :457 bcs
  wf_text_xoff inc.x
  @next.20 jmp
l: :457

  dey
  $20 lda.#
  z_dst sta.ziy

  0 lda.#
  wf_text_xoff sta.x

  wf_text_pos lda.x
  clc
  1 adc.#
  wf_text_len cmp.x
  :458 bcs
  wf_text_pos inc.x
  @next.20 jmp
l: :458

  0 lda.#
  wf_text_state sta.x
  wf_text_len lda.x
  sec  \ intentional
  wf_text_ptr adc.x
  wf_text_ptr sta.x

  greets_text_next jsr

l: @next.20

  inx
  2 cpx.#
  :459 beq
  @loop.36 jmp
l: :459

  rts



0 =: wf_amp_e
1 =: wf_amp_f
2 =: wf_amp_c
3 =: wf_amp_t
4 =: wf_amp_b

l: wf_amp_routines_l

  wf_render_empty lo db
  wf_render_fill lo db
  wf_render_center lo db
  wf_render_top lo db
  wf_render_bottom lo db

l: wf_amp_routines_h

  wf_render_empty hi db
  wf_render_fill hi db
  wf_render_center hi db
  wf_render_top hi db
  wf_render_bottom hi db

l: wf_amp_lines

  wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_f db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_b db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_e db wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db wf_amp_e db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db wf_amp_e db wf_amp_e db 0 db
  wf_amp_e db wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db wf_amp_e db 0 db
  wf_amp_t db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_c db wf_amp_b db 0 db


l: wf_tile_vert_line $65 db $54 db $47 db $42 db $5d db $48 db $59 db $67 db
l: wf_tile_vert_fill_left $65 db $74 db $75 db $61 db $f6 db $ea db $e7 db $e0 db
l: wf_tile_vert_fill_right $67 db $6a db $76 db $e1 db $f5 db $f4 db $e5 db $e0 db


l: greets_scroll

  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $65 db $65 db $65 db $65 db $74 db $74 db $74 db $74 db $75 db $75 db $75 db $75 db $61 db $61 db $61 db $61 db $f6 db $f6 db $f6 db $f6 db $ea db $ea db
  $ea db $ea db $e7 db $e7 db $e7 db $e7 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $87 db $e0 db $92 db $a0 db $85 db $a0 db $85 db $a0 db $94 db $a0 db $89 db $a0 db $8e db $a0 db $87 db $a0 db
  $93 db $e0 db $e0 db $e0 db $94 db $e0 db $8f db $e0 db $ae db $e0 db $ae db $e0 db $ae db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $ae db $e0 db $ae db $e0 db $ae db $e0 db $81 db $e0 db $8e db $e0 db $84 db $e0 db $e0 db $e0 db
  $99 db $e0 db $8f db $e0 db $95 db $e0 db $a1 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e5 db $e5 db $e5 db $e5 db $f4 db $f4 db $f4 db $f4 db $f5 db $f5 db
  $f5 db $f5 db $e1 db $e1 db $e1 db $e1 db $76 db $76 db $76 db $76 db $6a db $6a db $6a db $6a db $67 db $67 db $67 db $67 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db



l: greets_list_top

  s" MR287CC" dstr 0 db
  s" CHRV" dstr 0 db
  s" UTZ" dstr 0 db
  s" ATARITUFTY" dstr 0 db
  s" SERGIO ELISONDO" dstr 0 db
  s" VILER" dstr 0 db
  s" REENIGNE" dstr 0 db
  s" CTRIX" dstr 0 db
  s" ELEAZAR GALINDO" dstr 0 db
  s" UTTERCHAOS" dstr 0 db
  s" EINAR SAUKAS" dstr 0 db
  s" JUSTEVGEN" dstr 0 db
  s" ROMAN SOKOLOV" dstr 0 db
  s" KINAMAN" dstr 0 db
  s" JOE VONDAYL" dstr 0 db
  s" NIK-O" dstr 0 db
  1 db


l: greets_list_bottom

  s" ALONE CODER" dstr 0 db
  s" SHURAN33" dstr 0 db
  s" SAVELIJ" dstr 0 db
  s" XXL" dstr 0 db
  s" DIMKAM" dstr 0 db
  s" THE 8-BIT GUY" dstr 0 db
  s" TRIXTER" dstr 0 db
  s" PINWIZZ" dstr 0 db
  s" KLAXER" dstr 0 db
  s" PHOENIX" dstr 0 db
  s" TRONIX286" dstr 0 db
  s" DENIS GRACHEV" dstr 0 db
  s" PETER SOVIETOV" dstr 0 db
  s" ROMAN MINDLIN" dstr 0 db
  s" DR.BARS" dstr 0 db
  1 db



l: wf_text_state 0 db 0 db
l: wf_text_x 0 db 0 db
l: wf_text_len 0 db 0 db
l: wf_text_pos 0 db 0 db
l: wf_text_xoff 0 db 0 db
l: wf_text_ptr 0 db 0 db
l: wf_text_delay' 0 db 0 db
l: wf_text_done 0 db 0 db

l: wf_text_pos_cnt 0 db



8 =: wf_stars_all

l: wf_star_yadr_l

  screen 0 40 * + lo db
  screen 2 40 * + lo db
  screen 3 40 * + lo db
  screen 4 40 * + lo db
  screen 20 40 * + lo db
  screen 21 40 * + lo db
  screen 22 40 * + lo db
  screen 24 40 * + lo db

l: wf_star_yadr_h

  screen 0 40 * + hi db
  screen 2 40 * + hi db
  screen 3 40 * + hi db
  screen 4 40 * + hi db
  screen 20 40 * + hi db
  screen 21 40 * + hi db
  screen 22 40 * + hi db
  screen 24 40 * + hi db

l: wf_wave_sine 0 db 0 db 0 db 0 db 1 db 1 db 2 db 2 db 3 db 3 db 3 db 3 db 2 db 2 db 1 db 1 db

l: wf_wave_width 0 dw
l: wf_wave_shape 0 db
l: wf_wave_amp 0 db
l: wf_wave_amp_dx 0 db
l: wf_bit_start 0 db
l: wf_wave_frame 0 db
l: wf_wave_amp_max 0 db
l: wf_done 0 db
l: wf_frame_cnt 0 db

l: wf_tile_buf_center 40 ds
l: wf_tile_buf_top 40 ds
l: wf_tile_buf_bottom 40 ds
l: wf_tile_buf_sx 40 ds
l: wf_tile_buf_front 40 ds

l: wf_star_x 10 ds
l: wf_star_dx 10 ds
