\ e_morph.fs - from e_morph.s by tools/s2fs.py

forward e_morph_intro mo_off e_morph_clear_s e_morph_seq @done.15 e_morph_unrle_m :460 e_morph_blur_m
forward :461 e_morph_invert_m e_morph_anim e_morph_outro e_morph_pre_show e_morph_show e_morph_dec mo_bumps
forward :462 lr_fill_table @next.21 @even char_height :463 e_heart_mask :464
forward @next.22 e_morph_outro_iter :465 :466 :467 :468 :469 :470
forward :471 morph_pic_list mo_bumpm @done.16 :472 :473 :474 :475
forward :476 :477 :479 :478 :481 :480 :483 :482
forward :485 :484 :487 :486 :489 :488 :491 :490
forward :493 :492 :495 :494 :497 :496 :499 :498
forward :501 :500 :503 :502 :505 :504 :507 :506
forward :509 :508 :511 :510 :513 :512 :515 :514
forward :517 :516 :519 :518 :521 :520 :523 :522
forward :525 :524 :527 :526 :528 :529 :530 morph_pic_1
forward morph_pic_2 morph_pic_3 morph_pic_4

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

$40 =: mf_blur
$20 =: mf_invert
$80 =: mf_end



l: e_morph

  e_morph_intro jsr

  0 lda.#
  mo_off sta

  e_morph_clear_s jsr

l: @loop.37

  wait_marker jsr  \ Neo6502: was a check_marker loop; this one marks

  mo_off ldx
  e_morph_seq lda.x
  @done.15 bmi

  pha
  15 and.#
  e_morph_unrle_m jsr
  pla
  pha
  mf_blur and.#
  :460 beq
  e_morph_blur_m jsr
l: :460
  pla
  mf_invert and.#
  :461 beq
  e_morph_invert_m jsr
l: :461

  e_morph_anim jsr

  mo_off inc

  @loop.37 jmp


l: @done.15

  e_morph_outro jmp  \ jsr:rts



l: e_morph_anim

  8 lda.#

l: @morph

  pha

  e_morph_pre_show jsr
  wait_frame jsr

  e_morph_show jsr
  e_morph_dec jsr

  pla
  sec
  1 sbc.#
  @morph bne

  rts



\ fills screen buffer with A

l: e_morph_clear_s

  mo_bumps lo ldx.#
  z_dst lo 0 + stx.z
  mo_bumps hi ldx.#
  z_dst lo 1 + stx.z
  1000 lo ldx.#
  1000 hi ldy.#

  fill_mem jmp  \ jsr:rts



\ fill the screen with the horizontal lines

l: e_morph_intro


  0 ldx.#

l: @fill.2

  z_loop lo stx.z

  txa
  1 and.#
  :462 beq
  wait_frame jsr
l: :462
  screen 24 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 24 40 * + hi lda.#
  z_dst lo 1 + sta.z

  0 ldx.#

l: @fill1'

  lr_fill_table lda.x
  25 2 u/ 8 * 40 + cmp.#
  @next.21 bcs
  lr_fill_table inc.x
  25 2 u/ 8 * cmp.#
  @next.21 bcc
  sec
  25 2 u/ 8 * sbc.#
  z_temp lo sta.z

  txa
  ror.a
  @even bcc

l: @odd

  z_temp lo ldy.z
  char_height 0 + lda
  z_dst sta.ziy
  @next.21 jmp

l: @even

  39 lda.#
  sec
  z_temp lo sbc.z
  tay
  char_height 0 + lda
  z_dst sta.ziy

l: @next.21

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :463 bcs
  z_dst lo 1 + dec.z
l: :463
  inx
  25 cpx.#
  @fill1' bne

  z_loop lo ldx.z
  inx
  25 2 u/ 8 * 40 + cpx.#
  @fill.2 bne

  rts



l: e_morph_outro_src_l

  0 db 0 db 0 db 0 db 0 db

l: e_morph_outro_src_h

  0 db 0 db 0 db 0 db 0 db

l: e_morph_delay

  0 db 0 db 0 db 0 db 0 db

l: e_morph_outro_char

  $53 db $5a db $2b db $2e db $20 db

l: e_morph_done

  0 db



l: e_morph_outro

  0 ldx.#
  0 ldy.#

l: @set

  e_heart_mask lo lda.#
  e_morph_outro_src_l sta.x
  e_heart_mask hi lda.#
  e_morph_outro_src_h sta.x
  tya
  e_morph_delay sta.x
  asl.a
  tay
  iny
  inx
  5 cpx.#
  @set bne

l: @frame'

  wait_frame jsr

  0 ldx.#

l: @loop.38

  e_morph_delay lda.x
  :464 beq
  e_morph_delay dec.x
  sec
  @next.22 jmp

l: :464
  e_morph_outro_src_l lda.x
  z_src lo 0 + sta.z
  e_morph_outro_src_h lda.x
  z_src lo 1 + sta.z

  txa
  pha

  e_morph_outro_char lda.x

  e_morph_outro_iter jsr

  0 ldy.#
  :465 bcc
  iny
l: :465
  e_morph_done sty

  pla
  tax

  z_src lo 0 + lda.z
  e_morph_outro_src_l sta.x
  z_src lo 1 + lda.z
  e_morph_outro_src_h sta.x

l: @next.22

  inx
  5 cpx.#
  @loop.38 bne

  e_morph_done lda
  @frame' beq

  rts



l: e_morph_outro_iter

  z_temp lo 4 + sta.z

l: @loop.39

  0 ldy.#
  z_src lda.ziy

  $ff cmp.#
  :466 bne
  sec
  rts
l: :466
  z_src lo 0 + inc.z
  :467 bne
  z_src lo 1 + inc.z
l: :467
  $fe cmp.#
  :468 bne
  clc
  rts
l: :468

  z_temp lo 1 + sta.z

  z_src lda.ziy
  z_src lo 0 + inc.z
  :469 bne
  z_src lo 1 + inc.z
l: :469

  z_temp lo 0 + sta.z
  $3f and.#
  z_temp lo 2 + sta.z

  :noname 6 0 do
  z_temp lo 1 + lsr.z
  z_temp lo 0 + ror.z
  loop ; execute

  z_temp lo 0 + lda.z
  clc
  screen lo adc.#
  z_dst lo 0 + sta.z
  z_temp lo 1 + lda.z
  screen hi adc.#
  z_dst lo 1 + sta.z
  z_dst lo 0 + lda.z
  clc
  z_temp lo 2 + adc.z
  z_dst lo 0 + sta.z
  :470 bcc
  z_dst lo 1 + inc.z
l: :470

  z_temp lo 4 + lda.z
  z_dst sta.ziy

  39 lda.#
  sec
  z_temp lo 2 + sbc.z
  z_temp lo 2 + sta.z

  z_temp lo 0 + lda.z
  clc
  screen lo adc.#
  z_dst lo 0 + sta.z
  z_temp lo 1 + lda.z
  screen hi adc.#
  z_dst lo 1 + sta.z
  z_dst lo 0 + lda.z
  clc
  z_temp lo 2 + adc.z
  z_dst lo 0 + sta.z
  :471 bcc
  z_dst lo 1 + inc.z
l: :471

  z_temp lo 4 + lda.z
  z_dst sta.ziy

  @loop.39 jmp



\ unpack RLE heightmap
\ A=picture number

l: e_morph_unrle_m

  asl.a
  tax
  morph_pic_list 0 + lda.x
  z_src lo 0 + sta.z
  morph_pic_list 1 + lda.x
  z_src lo 1 + sta.z

  mo_bumpm lo lda.#
  z_dst lo 0 + sta.z
  mo_bumpm hi lda.#
  z_dst lo 1 + sta.z

l: @unrle

  0 ldy.#
  z_src lda.ziy
  @done.16 beq
  lsr.a
  lsr.a
  lsr.a
  tax
  z_src lda.ziy
  z_src lo 0 + inc.z
  :472 bne
  z_src lo 1 + inc.z
l: :472
  7 and.#

l: @unrle1

  z_dst sta.ziy
  iny
  dex
  @unrle1 bne

  tya
  clc
  z_dst lo 0 + adc.z
  z_dst lo 0 + sta.z
  :473 bcc
  z_dst lo 1 + inc.z
l: :473
  @unrle jmp

l: @done.16

  rts



l: e_morph_pre_show

  :noname 8 0 do
  char_height i + lda
  z_temp i + sta.z
  loop ; execute

  rts



l: e_morph_show

  \ four separate loops to avoid tearing as much as possible

  0 ldx.#

l: @loop1.24

  :noname 50 0 do
  mo_bumps i + ldy.x  \ 4+
  z_temp lo lda.y  \ 4
  screen i + sta.x  \ 5
  loop ; execute

  txa
  clc
  50 adc.#
  tax
  250 cmp.#
  :474 beq  \ 2/3
  @loop1.24 jmp  \ 3
l: :474

  0 ldx.#

l: @loop2.16

  :noname 50 0 do
  mo_bumps 250 + i + ldy.x  \ 4+
  z_temp lo lda.y  \ 4
  screen 250 + i + sta.x  \ 5
  loop ; execute

  txa
  clc
  50 adc.#
  tax
  250 cmp.#
  :475 beq  \ 2/3
  @loop2.16 jmp  \ 3
l: :475

  0 ldx.#

l: @loop3.5

  :noname 50 0 do
  mo_bumps 500 + i + ldy.x  \ 4+
  z_temp lo lda.y  \ 4
  screen 500 + i + sta.x  \ 5
  loop ; execute

  txa
  clc
  50 adc.#
  tax
  250 cmp.#
  :476 beq  \ 2/3
  @loop3.5 jmp  \ 3
l: :476

  0 ldx.#

l: @loop4

  :noname 50 0 do
  mo_bumps 750 + i + ldy.x  \ 4+
  z_temp lo lda.y  \ 4
  screen 750 + i + sta.x  \ 5
  loop ; execute

  txa
  clc
  50 adc.#
  tax
  250 cmp.#
  :477 beq  \ 2/3
  @loop4 jmp  \ 3
l: :477

  rts



l: e_morph_dec

  0 ldx.#

l: @loop.40

\ .repeat 25,I (unrolled)
  mo_bumps 0 40 * + lda.x  \ 4+
  mo_bumpm 0 40 * + cmp.x  \ 4+
  :479 beq  \ 2/3
  :478 bcs  \ 2/3
  mo_bumps 0 40 * + inc.x  \ 7
  :479 bcc  \ 3 bcc because it is shorter than jmp
l: :478
  mo_bumps 0 40 * + dec.x  \ 7
l: :479
  mo_bumps 1 40 * + lda.x  \ 4+
  mo_bumpm 1 40 * + cmp.x  \ 4+
  :481 beq  \ 2/3
  :480 bcs  \ 2/3
  mo_bumps 1 40 * + inc.x  \ 7
  :481 bcc  \ 3 bcc because it is shorter than jmp
l: :480
  mo_bumps 1 40 * + dec.x  \ 7
l: :481
  mo_bumps 2 40 * + lda.x  \ 4+
  mo_bumpm 2 40 * + cmp.x  \ 4+
  :483 beq  \ 2/3
  :482 bcs  \ 2/3
  mo_bumps 2 40 * + inc.x  \ 7
  :483 bcc  \ 3 bcc because it is shorter than jmp
l: :482
  mo_bumps 2 40 * + dec.x  \ 7
l: :483
  mo_bumps 3 40 * + lda.x  \ 4+
  mo_bumpm 3 40 * + cmp.x  \ 4+
  :485 beq  \ 2/3
  :484 bcs  \ 2/3
  mo_bumps 3 40 * + inc.x  \ 7
  :485 bcc  \ 3 bcc because it is shorter than jmp
l: :484
  mo_bumps 3 40 * + dec.x  \ 7
l: :485
  mo_bumps 4 40 * + lda.x  \ 4+
  mo_bumpm 4 40 * + cmp.x  \ 4+
  :487 beq  \ 2/3
  :486 bcs  \ 2/3
  mo_bumps 4 40 * + inc.x  \ 7
  :487 bcc  \ 3 bcc because it is shorter than jmp
l: :486
  mo_bumps 4 40 * + dec.x  \ 7
l: :487
  mo_bumps 5 40 * + lda.x  \ 4+
  mo_bumpm 5 40 * + cmp.x  \ 4+
  :489 beq  \ 2/3
  :488 bcs  \ 2/3
  mo_bumps 5 40 * + inc.x  \ 7
  :489 bcc  \ 3 bcc because it is shorter than jmp
l: :488
  mo_bumps 5 40 * + dec.x  \ 7
l: :489
  mo_bumps 6 40 * + lda.x  \ 4+
  mo_bumpm 6 40 * + cmp.x  \ 4+
  :491 beq  \ 2/3
  :490 bcs  \ 2/3
  mo_bumps 6 40 * + inc.x  \ 7
  :491 bcc  \ 3 bcc because it is shorter than jmp
l: :490
  mo_bumps 6 40 * + dec.x  \ 7
l: :491
  mo_bumps 7 40 * + lda.x  \ 4+
  mo_bumpm 7 40 * + cmp.x  \ 4+
  :493 beq  \ 2/3
  :492 bcs  \ 2/3
  mo_bumps 7 40 * + inc.x  \ 7
  :493 bcc  \ 3 bcc because it is shorter than jmp
l: :492
  mo_bumps 7 40 * + dec.x  \ 7
l: :493
  mo_bumps 8 40 * + lda.x  \ 4+
  mo_bumpm 8 40 * + cmp.x  \ 4+
  :495 beq  \ 2/3
  :494 bcs  \ 2/3
  mo_bumps 8 40 * + inc.x  \ 7
  :495 bcc  \ 3 bcc because it is shorter than jmp
l: :494
  mo_bumps 8 40 * + dec.x  \ 7
l: :495
  mo_bumps 9 40 * + lda.x  \ 4+
  mo_bumpm 9 40 * + cmp.x  \ 4+
  :497 beq  \ 2/3
  :496 bcs  \ 2/3
  mo_bumps 9 40 * + inc.x  \ 7
  :497 bcc  \ 3 bcc because it is shorter than jmp
l: :496
  mo_bumps 9 40 * + dec.x  \ 7
l: :497
  mo_bumps 10 40 * + lda.x  \ 4+
  mo_bumpm 10 40 * + cmp.x  \ 4+
  :499 beq  \ 2/3
  :498 bcs  \ 2/3
  mo_bumps 10 40 * + inc.x  \ 7
  :499 bcc  \ 3 bcc because it is shorter than jmp
l: :498
  mo_bumps 10 40 * + dec.x  \ 7
l: :499
  mo_bumps 11 40 * + lda.x  \ 4+
  mo_bumpm 11 40 * + cmp.x  \ 4+
  :501 beq  \ 2/3
  :500 bcs  \ 2/3
  mo_bumps 11 40 * + inc.x  \ 7
  :501 bcc  \ 3 bcc because it is shorter than jmp
l: :500
  mo_bumps 11 40 * + dec.x  \ 7
l: :501
  mo_bumps 12 40 * + lda.x  \ 4+
  mo_bumpm 12 40 * + cmp.x  \ 4+
  :503 beq  \ 2/3
  :502 bcs  \ 2/3
  mo_bumps 12 40 * + inc.x  \ 7
  :503 bcc  \ 3 bcc because it is shorter than jmp
l: :502
  mo_bumps 12 40 * + dec.x  \ 7
l: :503
  mo_bumps 13 40 * + lda.x  \ 4+
  mo_bumpm 13 40 * + cmp.x  \ 4+
  :505 beq  \ 2/3
  :504 bcs  \ 2/3
  mo_bumps 13 40 * + inc.x  \ 7
  :505 bcc  \ 3 bcc because it is shorter than jmp
l: :504
  mo_bumps 13 40 * + dec.x  \ 7
l: :505
  mo_bumps 14 40 * + lda.x  \ 4+
  mo_bumpm 14 40 * + cmp.x  \ 4+
  :507 beq  \ 2/3
  :506 bcs  \ 2/3
  mo_bumps 14 40 * + inc.x  \ 7
  :507 bcc  \ 3 bcc because it is shorter than jmp
l: :506
  mo_bumps 14 40 * + dec.x  \ 7
l: :507
  mo_bumps 15 40 * + lda.x  \ 4+
  mo_bumpm 15 40 * + cmp.x  \ 4+
  :509 beq  \ 2/3
  :508 bcs  \ 2/3
  mo_bumps 15 40 * + inc.x  \ 7
  :509 bcc  \ 3 bcc because it is shorter than jmp
l: :508
  mo_bumps 15 40 * + dec.x  \ 7
l: :509
  mo_bumps 16 40 * + lda.x  \ 4+
  mo_bumpm 16 40 * + cmp.x  \ 4+
  :511 beq  \ 2/3
  :510 bcs  \ 2/3
  mo_bumps 16 40 * + inc.x  \ 7
  :511 bcc  \ 3 bcc because it is shorter than jmp
l: :510
  mo_bumps 16 40 * + dec.x  \ 7
l: :511
  mo_bumps 17 40 * + lda.x  \ 4+
  mo_bumpm 17 40 * + cmp.x  \ 4+
  :513 beq  \ 2/3
  :512 bcs  \ 2/3
  mo_bumps 17 40 * + inc.x  \ 7
  :513 bcc  \ 3 bcc because it is shorter than jmp
l: :512
  mo_bumps 17 40 * + dec.x  \ 7
l: :513
  mo_bumps 18 40 * + lda.x  \ 4+
  mo_bumpm 18 40 * + cmp.x  \ 4+
  :515 beq  \ 2/3
  :514 bcs  \ 2/3
  mo_bumps 18 40 * + inc.x  \ 7
  :515 bcc  \ 3 bcc because it is shorter than jmp
l: :514
  mo_bumps 18 40 * + dec.x  \ 7
l: :515
  mo_bumps 19 40 * + lda.x  \ 4+
  mo_bumpm 19 40 * + cmp.x  \ 4+
  :517 beq  \ 2/3
  :516 bcs  \ 2/3
  mo_bumps 19 40 * + inc.x  \ 7
  :517 bcc  \ 3 bcc because it is shorter than jmp
l: :516
  mo_bumps 19 40 * + dec.x  \ 7
l: :517
  mo_bumps 20 40 * + lda.x  \ 4+
  mo_bumpm 20 40 * + cmp.x  \ 4+
  :519 beq  \ 2/3
  :518 bcs  \ 2/3
  mo_bumps 20 40 * + inc.x  \ 7
  :519 bcc  \ 3 bcc because it is shorter than jmp
l: :518
  mo_bumps 20 40 * + dec.x  \ 7
l: :519
  mo_bumps 21 40 * + lda.x  \ 4+
  mo_bumpm 21 40 * + cmp.x  \ 4+
  :521 beq  \ 2/3
  :520 bcs  \ 2/3
  mo_bumps 21 40 * + inc.x  \ 7
  :521 bcc  \ 3 bcc because it is shorter than jmp
l: :520
  mo_bumps 21 40 * + dec.x  \ 7
l: :521
  mo_bumps 22 40 * + lda.x  \ 4+
  mo_bumpm 22 40 * + cmp.x  \ 4+
  :523 beq  \ 2/3
  :522 bcs  \ 2/3
  mo_bumps 22 40 * + inc.x  \ 7
  :523 bcc  \ 3 bcc because it is shorter than jmp
l: :522
  mo_bumps 22 40 * + dec.x  \ 7
l: :523
  mo_bumps 23 40 * + lda.x  \ 4+
  mo_bumpm 23 40 * + cmp.x  \ 4+
  :525 beq  \ 2/3
  :524 bcs  \ 2/3
  mo_bumps 23 40 * + inc.x  \ 7
  :525 bcc  \ 3 bcc because it is shorter than jmp
l: :524
  mo_bumps 23 40 * + dec.x  \ 7
l: :525
  mo_bumps 24 40 * + lda.x  \ 4+
  mo_bumpm 24 40 * + cmp.x  \ 4+
  :527 beq  \ 2/3
  :526 bcs  \ 2/3
  mo_bumps 24 40 * + inc.x  \ 7
  :527 bcc  \ 3 bcc because it is shorter than jmp
l: :526
  mo_bumps 24 40 * + dec.x  \ 7
l: :527
\ .endrepeat

  inx  \ 2
  40 cpx.#  \ 2
  :528 beq  \ 2/3
  @loop.40 jmp  \ 3
l: :528
  rts



l: e_morph_blur_m

  mo_bumpm lo lda.#
  z_src lo 0 + sta.z
  mo_bumpm hi lda.#
  z_src lo 1 + sta.z

  25 2 - lda.#
  z_cnt lo sta.z

l: @loop1.25

  40 2 - ldx.#
  0 ldy.#

l: @loop2.17

  tya
  pha

  z_src lda.ziy
  iny
  clc
  z_src adc.ziy
  iny
  z_src adc.ziy
  z_temp lo sta.z
  tya
  clc
  40 adc.#
  tay
  z_temp lo lda.z
  clc
  z_src adc.ziy
  dey
  z_temp lo 1 + sty.z
  dey
  z_src adc.ziy
  z_temp lo sta.z
  tya
  clc
  40 adc.#
  tay
  z_temp lo lda.z
  clc
  z_src adc.ziy
  iny
  z_src adc.ziy
  iny
  z_src adc.ziy

  lsr.a
  lsr.a
  lsr.a
  z_temp lo 1 + ldy.z
  z_src sta.ziy

  pla
  tay
  iny

  dex
  @loop2.17 bne

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :529 bcc
  z_src lo 1 + inc.z
l: :529

  z_cnt lo dec.z
  @loop1.25 bne

  rts



l: e_morph_invert_m

  mo_bumpm lo lda.#
  z_dst lo 0 + sta.z
  mo_bumpm hi lda.#
  z_dst lo 1 + sta.z

  25 ldx.#
l: @loop.41
  0 ldy.#
l: @loop1.26
  z_dst lda.ziy
  $07 eor.#
  z_dst sta.ziy
  iny
  40 cpy.#
  @loop1.26 bne

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :530 bcc
  z_dst lo 1 + inc.z
l: :530
  dex
  @loop.41 bne

  rts



l: char_height
  $64 db $52 db $46 db $40 db $43 db $44 db $45 db $63 db

l: lr_fill_table
  :noname 25 2 u/ 1 + 0 do
  25 2 u/ 8 * i 8 * - db 25 2 u/ 8 * i 8 * - db
  loop ; execute

l: morph_pic_list
  morph_pic_1 dw
  morph_pic_2 dw
  morph_pic_3 dw
  morph_pic_4 dw

l: morph_pic_1
  s" morph_1.bin" incbin
l: morph_pic_2
  s" morph_2.bin" incbin
l: morph_pic_3
  s" morph_3.bin" incbin
l: morph_pic_4
  s" morph_4.bin" incbin

l: e_morph_seq
  0 mf_blur or db 0 mf_blur or mf_invert or db 0 db 0 mf_invert or db
  1 mf_blur or db 1 mf_blur or mf_invert or db 1 db 1 mf_invert or db
  2 mf_blur or db 2 mf_blur or mf_invert or db 2 db 2 mf_invert or db
  3 mf_blur or db 3 mf_blur or mf_invert or db 3 db 3 mf_invert or db
  mf_end db

l: e_heart_mask
  s" heartsh.bin" incbin



l: mo_bumps 1000 ds
l: mo_bumpm 1000 ds
l: mo_off 0 db
