\ e_bump.fs - from e_bump.s by tools/s2fs.py

forward bump_ly bump_lyx bump_map_nx bump_map_ny bump_sy :531 :532 bump_sqrt
forward :533 :534 :535 :536 :537 :538 :539 :540
forward :541 :542 :543 :544 :545 :546 :547 :548
forward :549 :550 :551 :552 :553 :554 :555 :556
forward :557 :558 :559 :560 :561 :562 :563 :564
forward :565 :566 :567 :568 :569 :570 :571 :572
forward :573 :574 :575 :576 :577 :578 :579 :580
forward :581 :582 :583 :584 :585 :586 :587 :588
forward :589 :590 :591 :592 :593 :594 :595 :596
forward :597 :598 :599 :600 :601 :602 :603 :604
forward :605 :606 :607 :608 :609 :610 :611 :612
forward :613 :614 @down.2 @next.23 @done.17

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

z_src =: z_src1
z_temp 6 + =: z_src2
z_temp 5 + =: z_vly

l: e_bump

  25 negate lo lda.#
  bump_ly sta
  1 lda.#
  bump_lyx sta

l: @scene_loop.2

  \ jsr wait_frame

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

  bump_map_nx lo lda.#
  z_src1 lo 0 + sta.z
  bump_map_nx hi lda.#
  z_src1 lo 1 + sta.z

  bump_map_ny lo lda.#
  z_src2 lo 0 + sta.z
  bump_map_ny hi lda.#
  z_src2 lo 1 + sta.z

  bump_ly lda
  $ff eor.#
  sec
  0 adc.#
  z_vly lo sta.z

  25 lda.#
  bump_sy sta

l: @loop1.27

  0 ldy.#

\ .repeat 40 (unrolled)

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :531 bpl
  $ff eor.#
  \ adc #0
l: :531
  16 cmp.#
  :532 bcc
  15 1 - lda.#
l: :532
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :533 bpl
  $ff eor.#
  \ adc #0
l: :533
  16 cmp.#
  :534 bcc
  15 1 - lda.#
l: :534
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :535 bpl
  $ff eor.#
  \ adc #0
l: :535
  16 cmp.#
  :536 bcc
  15 1 - lda.#
l: :536
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :537 bpl
  $ff eor.#
  \ adc #0
l: :537
  16 cmp.#
  :538 bcc
  15 1 - lda.#
l: :538
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :539 bpl
  $ff eor.#
  \ adc #0
l: :539
  16 cmp.#
  :540 bcc
  15 1 - lda.#
l: :540
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :541 bpl
  $ff eor.#
  \ adc #0
l: :541
  16 cmp.#
  :542 bcc
  15 1 - lda.#
l: :542
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :543 bpl
  $ff eor.#
  \ adc #0
l: :543
  16 cmp.#
  :544 bcc
  15 1 - lda.#
l: :544
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :545 bpl
  $ff eor.#
  \ adc #0
l: :545
  16 cmp.#
  :546 bcc
  15 1 - lda.#
l: :546
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :547 bpl
  $ff eor.#
  \ adc #0
l: :547
  16 cmp.#
  :548 bcc
  15 1 - lda.#
l: :548
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :549 bpl
  $ff eor.#
  \ adc #0
l: :549
  16 cmp.#
  :550 bcc
  15 1 - lda.#
l: :550
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :551 bpl
  $ff eor.#
  \ adc #0
l: :551
  16 cmp.#
  :552 bcc
  15 1 - lda.#
l: :552
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :553 bpl
  $ff eor.#
  \ adc #0
l: :553
  16 cmp.#
  :554 bcc
  15 1 - lda.#
l: :554
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :555 bpl
  $ff eor.#
  \ adc #0
l: :555
  16 cmp.#
  :556 bcc
  15 1 - lda.#
l: :556
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :557 bpl
  $ff eor.#
  \ adc #0
l: :557
  16 cmp.#
  :558 bcc
  15 1 - lda.#
l: :558
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :559 bpl
  $ff eor.#
  \ adc #0
l: :559
  16 cmp.#
  :560 bcc
  15 1 - lda.#
l: :560
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :561 bpl
  $ff eor.#
  \ adc #0
l: :561
  16 cmp.#
  :562 bcc
  15 1 - lda.#
l: :562
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :563 bpl
  $ff eor.#
  \ adc #0
l: :563
  16 cmp.#
  :564 bcc
  15 1 - lda.#
l: :564
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :565 bpl
  $ff eor.#
  \ adc #0
l: :565
  16 cmp.#
  :566 bcc
  15 1 - lda.#
l: :566
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :567 bpl
  $ff eor.#
  \ adc #0
l: :567
  16 cmp.#
  :568 bcc
  15 1 - lda.#
l: :568
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :569 bpl
  $ff eor.#
  \ adc #0
l: :569
  16 cmp.#
  :570 bcc
  15 1 - lda.#
l: :570
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :571 bpl
  $ff eor.#
  \ adc #0
l: :571
  16 cmp.#
  :572 bcc
  15 1 - lda.#
l: :572
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :573 bpl
  $ff eor.#
  \ adc #0
l: :573
  16 cmp.#
  :574 bcc
  15 1 - lda.#
l: :574
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :575 bpl
  $ff eor.#
  \ adc #0
l: :575
  16 cmp.#
  :576 bcc
  15 1 - lda.#
l: :576
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :577 bpl
  $ff eor.#
  \ adc #0
l: :577
  16 cmp.#
  :578 bcc
  15 1 - lda.#
l: :578
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :579 bpl
  $ff eor.#
  \ adc #0
l: :579
  16 cmp.#
  :580 bcc
  15 1 - lda.#
l: :580
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :581 bpl
  $ff eor.#
  \ adc #0
l: :581
  16 cmp.#
  :582 bcc
  15 1 - lda.#
l: :582
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :583 bpl
  $ff eor.#
  \ adc #0
l: :583
  16 cmp.#
  :584 bcc
  15 1 - lda.#
l: :584
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :585 bpl
  $ff eor.#
  \ adc #0
l: :585
  16 cmp.#
  :586 bcc
  15 1 - lda.#
l: :586
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :587 bpl
  $ff eor.#
  \ adc #0
l: :587
  16 cmp.#
  :588 bcc
  15 1 - lda.#
l: :588
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :589 bpl
  $ff eor.#
  \ adc #0
l: :589
  16 cmp.#
  :590 bcc
  15 1 - lda.#
l: :590
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :591 bpl
  $ff eor.#
  \ adc #0
l: :591
  16 cmp.#
  :592 bcc
  15 1 - lda.#
l: :592
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :593 bpl
  $ff eor.#
  \ adc #0
l: :593
  16 cmp.#
  :594 bcc
  15 1 - lda.#
l: :594
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :595 bpl
  $ff eor.#
  \ adc #0
l: :595
  16 cmp.#
  :596 bcc
  15 1 - lda.#
l: :596
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :597 bpl
  $ff eor.#
  \ adc #0
l: :597
  16 cmp.#
  :598 bcc
  15 1 - lda.#
l: :598
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :599 bpl
  $ff eor.#
  \ adc #0
l: :599
  16 cmp.#
  :600 bcc
  15 1 - lda.#
l: :600
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :601 bpl
  $ff eor.#
  \ adc #0
l: :601
  16 cmp.#
  :602 bcc
  15 1 - lda.#
l: :602
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :603 bpl
  $ff eor.#
  \ adc #0
l: :603
  16 cmp.#
  :604 bcc
  15 1 - lda.#
l: :604
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :605 bpl
  $ff eor.#
  \ adc #0
l: :605
  16 cmp.#
  :606 bcc
  15 1 - lda.#
l: :606
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :607 bpl
  $ff eor.#
  \ adc #0
l: :607
  16 cmp.#
  :608 bcc
  15 1 - lda.#
l: :608
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2

  \ sec
  z_src2 lda.ziy
  z_vly lo adc.z
  :609 bpl
  $ff eor.#
  \ adc #0
l: :609
  16 cmp.#
  :610 bcc
  15 1 - lda.#
l: :610
  \ clc
  z_src1 adc.ziy

  tax
  bump_sqrt lda.x

  z_dst sta.ziy

  iny
  \ cpy #40
  \ bne @loop2
\ .endrepeat

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :611 bcc
  z_dst lo 1 + inc.z
l: :611

  z_src1 lo 0 + lda.z
  clc
  40 adc.#
  z_src1 lo 0 + sta.z
  :612 bcc
  z_src1 lo 1 + inc.z
l: :612

  z_src2 lo 0 + lda.z
  clc
  40 adc.#
  z_src2 lo 0 + sta.z
  :613 bcc
  z_src2 lo 1 + inc.z
l: :613

  z_vly lo inc.z
  bump_sy dec
  :614 beq
  @loop1.27 jmp
l: :614


  bump_ly lda
  clc
  bump_lyx adc
  bump_ly sta

  bump_lyx lda
  @down.2 bpl

l: @up.2

  bump_ly lda
  @next.23 bpl
  25 negate lo cmp.#
  @next.23 bcs
  1 lda.#
  bump_lyx sta

  check_marker jsr
  @done.17 bne

l: @down.2

  bump_ly lda
  @next.23 bmi
  50 cmp.#
  @next.23 bcc
  1 negate lo lda.#
  bump_lyx sta

  check_marker jsr
  @done.17 bne

l: @next.23

  @scene_loop.2 jmp

l: @done.17

  rts



l: bump_map_nx
bump_map_nx 1000 + =: bump_map_ny

  s" bump.bin" incbin

l: bump_sqrt

   $a8 db $d9 db $f2 db $a5 db $e8 db $88 db $82 db $7f db $23 db $35 db $68 db $7a db $73 db $47 db $4b db $20 db
   $d9 db $d9 db $f2 db $a5 db $e8 db $88 db $82 db $7f db $23 db $35 db $68 db $7a db $73 db $47 db $4b db $20 db
   $f2 db $f2 db $f2 db $a5 db $e8 db $88 db $82 db $7f db $23 db $35 db $68 db $7a db $73 db $47 db $4b db $20 db
   $a5 db $a5 db $a5 db $e8 db $88 db $88 db $82 db $7f db $23 db $35 db $68 db $7a db $73 db $47 db $4b db $20 db
   $e8 db $e8 db $e8 db $88 db $88 db $82 db $7f db $23 db $23 db $35 db $68 db $7a db $73 db $47 db $4b db $20 db
   $88 db $88 db $88 db $88 db $82 db $7f db $7f db $23 db $35 db $68 db $7a db $73 db $47 db $47 db $4b db $20 db
   $82 db $82 db $82 db $82 db $7f db $7f db $23 db $35 db $68 db $68 db $7a db $73 db $47 db $4b db $20 db $20 db
   $7f db $7f db $7f db $7f db $23 db $23 db $35 db $35 db $68 db $7a db $73 db $47 db $47 db $4b db $20 db $20 db
   $23 db $23 db $23 db $23 db $23 db $35 db $68 db $68 db $7a db $73 db $73 db $47 db $4b db $20 db $20 db $20 db
   $35 db $35 db $35 db $35 db $35 db $68 db $68 db $7a db $73 db $73 db $47 db $4b db $20 db $20 db $20 db $20 db
   $68 db $68 db $68 db $68 db $68 db $7a db $7a db $73 db $73 db $47 db $4b db $4b db $20 db $20 db $20 db $20 db
   $7a db $7a db $7a db $7a db $7a db $73 db $73 db $47 db $47 db $4b db $4b db $20 db $20 db $20 db $20 db $20 db
   $73 db $73 db $73 db $73 db $73 db $47 db $47 db $47 db $4b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
   $47 db $47 db $47 db $47 db $47 db $47 db $4b db $4b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
   $4b db $4b db $4b db $4b db $4b db $4b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
   $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

l: bump_ly 0 db
l: bump_lyx 0 db
l: bump_sy 0 db
