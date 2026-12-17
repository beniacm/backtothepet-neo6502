\ e_timeline.fs - from e_timeline.s by tools/s2fs.py

forward timeline_seq tm_src_ptr tm_fetch_byte tm_tag :108 @done.4 :109 tm_put_x
forward tm_put_y :110 :111 tm_put_xr tm_put_yr :112 :113 :114
forward tm_scroll_up' :115 tm_scroll_down' :116 tm_scroll_left' :117 tm_scroll_right' :118
forward tm_xy_to_dst tm_point_flag :119 tm_put_dx tm_put_dy tm_put_line :120 :121
forward :122 :123 tm_text_adr tm_text_len :124 tm_blink' :125 :126
forward tm_tile_first tm_tile_next @loop.5 tm_prev_dir tm_tile_corners tm_blink_buf :128 :129
forward :130 :131 :132 :133 :134 :135 :136 :137
forward :138 :139

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

$00 =: tm_eof
$01 =: tm_pos_abs
$02 =: tm_pos_rel
$03 =: tm_pos_up
$04 =: tm_pos_down
$05 =: tm_pos_left
$06 =: tm_pos_right
$07 =: tm_point
$09 =: tm_text
$0a =: tm_scroll_up
$0b =: tm_scroll_down
$0c =: tm_scroll_left
$0d =: tm_scroll_right
$0e =: tm_pos_store
$0f =: tm_pos_restore
$10 =: tm_delay
$11 =: tm_blink




l: e_timeline

  timeline_seq lo lda.#
  tm_src_ptr 0 + sta
  timeline_seq hi lda.#
  tm_src_ptr 1 + sta

l: @loop.4

  tm_fetch_byte jsr
  tm_tag sta

  tm_eof cmp.#
  :108 bne
  @done.4 jmp
l: :108

  tm_pos_abs cmp.#
  :109 bne

l: @pos_abs

  tm_fetch_byte jsr
  tm_put_x sta
  tm_fetch_byte jsr
  tm_put_y sta
  @loop.4 jmp

l: :109
  tm_pos_rel cmp.#
  :110 bne

l: @pos_rel

  tm_fetch_byte jsr
  clc
  tm_put_x adc
  tm_put_x sta
  tm_fetch_byte jsr
  clc
  tm_put_y adc
  tm_put_y sta
  @loop.4 jmp

l: :110
  tm_pos_store cmp.#
  :111 bne

l: @pos_store

  tm_put_x lda
  tm_put_xr sta
  tm_put_y lda
  tm_put_yr sta
  @loop.4 jmp

l: :111
  tm_pos_restore cmp.#
  :112 bne

l: @pos_restore

  tm_put_xr lda
  tm_put_x sta
  tm_put_yr lda
  tm_put_y sta
  @loop.4 jmp

l: :112
  tm_delay cmp.#
  :113 bne

  tm_fetch_byte jsr
  tax
l: @delay
  wait_frame jsr
  dex
  @delay bne
  @loop.4 jmp

l: :113
  tm_scroll_up cmp.#
  :114 bne

  tm_fetch_byte jsr
  tax
l: @scroll_up
  wait_frame jsr
  tm_scroll_up' jsr
  dex
  @scroll_up bne
  @loop.4 jmp

l: :114
  tm_scroll_down cmp.#
  :115 bne

  tm_fetch_byte jsr
  tax
l: @scroll_down
  wait_frame jsr
  tm_scroll_down' jsr
  dex
  @scroll_down bne
  @loop.4 jmp

l: :115
  tm_scroll_left cmp.#
  :116 bne

  tm_fetch_byte jsr
  tax
l: @scroll_left
  wait_frame jsr
  tm_scroll_left' jsr
  dex
  @scroll_left bne
  @loop.4 jmp

l: :116
  tm_scroll_right cmp.#
  :117 bne

  tm_fetch_byte jsr
  tax
l: @scroll_right
  wait_frame jsr
  tm_scroll_right' jsr
  dex
  @scroll_right bne
  @loop.4 jmp

l: :117
  tm_point cmp.#
  :118 bne

l: @point

  tm_xy_to_dst jsr

  wait_frame jsr

  0 ldy.#
  $51 lda.#
  z_dst sta.ziy

  wait_frame jsr
  wait_frame jsr

  $a0 lda.#
  z_dst sta.ziy

  tm_point_flag sta
  tm_put_x inc
  tm_put_x inc

l: :118
  tm_pos_up cmp.#
  :119 bne

l: @pos_up

  0 lda.#
  tm_put_dx sta
  1 negate lo lda.#
  tm_put_dy sta
  tm_fetch_byte jsr
  tax
  $5d lda.#
  tm_put_line jsr
  @loop.4 jmp

l: :119
  tm_pos_down cmp.#
  :120 bne

l: @pos_down

  0 lda.#
  tm_put_dx sta
  1 lda.#
  tm_put_dy sta
  tm_fetch_byte jsr
  tax
  $5d lda.#
  tm_put_line jsr
  @loop.4 jmp

l: :120
  tm_pos_left cmp.#
  :121 bne

l: @pos_left

  1 negate lo lda.#
  tm_put_dx sta
  0 lda.#
  tm_put_dy sta
  tm_fetch_byte jsr
  tax
  $40 lda.#
  tm_put_line jsr
  @loop.4 jmp

l: :121
  tm_pos_right cmp.#
  :122 bne

l: @pos_right

  1 lda.#
  tm_put_dx sta
  0 lda.#
  tm_put_dy sta
  tm_fetch_byte jsr
  tax
  $40 lda.#
  tm_put_line jsr
  @loop.4 jmp

l: :122
  tm_text cmp.#
  :123 bne

l: @text

  tm_xy_to_dst jsr
  z_dst lo 0 + lda.z
  tm_text_adr 0 + sta
  z_dst lo 1 + lda.z
  tm_text_adr 1 + sta
  0 lda.#
  tm_text_len sta

l: @text_loop

  wait_frame jsr

  tm_fetch_byte jsr
  0 ora.#
  :123 beq

  tm_xy_to_dst jsr
  0 ldy.#
  z_dst sta.ziy

  tm_put_x inc
  tm_text_len inc
  @text_loop jmp

l: :123
  tm_blink cmp.#
  :124 bne

l: @blink

  tm_fetch_byte jsr
  tm_blink' jsr

l: :124
  @loop.4 jmp

l: @done.4

  rts



l: tm_fetch_byte

  tm_src_ptr 0 + lda
  z_src lo 0 + sta.z
  tm_src_ptr 1 + lda
  z_src lo 1 + sta.z

  0 ldy.#
  z_src lda.ziy

  tm_src_ptr 0 + inc
  :125 bne
  tm_src_ptr 1 + inc
l: :125
  rts



l: tm_xy_to_dst

  pha

  tm_put_y ldy
  scr40_table_h lda.y
  z_dst lo 1 + sta.z
  scr40_table_l lda.y
  clc
  tm_put_x adc
  z_dst lo 0 + sta.z
  :126 bcc
  z_dst lo 1 + inc.z
l: :126
  pla

  rts



l: tm_put_line

  tm_tile_first sta
  tm_tile_next sta

  tm_point_flag lda
  @loop.5 bne

  tm_tag lda
  tm_prev_dir cmp
  @loop.5 beq

  sec
  tm_pos_up sbc.#
  asl.a
  asl.a
  z_temp lo sta.z
  tm_prev_dir lda
  sec
  tm_pos_up sbc.#
  z_temp lo ora.z
  tay
  tm_tile_corners lda.y
  tm_tile_first sta

l: @loop.5

  wait_frame jsr

  tm_xy_to_dst jsr
  0 ldy.#
  tm_tile_first lda
  z_dst sta.ziy

  tm_tile_next lda
  tm_tile_first sta

  tm_put_x lda
  clc
  tm_put_dx adc
  tm_put_x sta

  tm_put_y lda
  clc
  tm_put_dy adc
  tm_put_y sta

  dex
  @loop.5 bne

  tm_tag lda
  tm_prev_dir sta

  0 lda.#
  tm_point_flag sta

  rts



l: tm_blink'

  z_cnt lo sta.z

l: @blink_loop_1

  4 ldx.#
l: :127
  wait_frame jsr
  dex
  :127 bne

  tm_text_adr 0 + lda
  z_src lo 0 + sta.z
  tm_text_adr 1 + lda
  z_src lo 1 + sta.z

  tm_text_len ldx
  0 ldy.#

l: @blink_loop_2

  z_src lda.ziy
  pha
  tm_blink_buf lda.y
  z_src sta.ziy
  pla
  tm_blink_buf sta.y
  iny
  dex
  @blink_loop_2 bne

  z_cnt lo dec.z
  @blink_loop_1 bne

  rts



l: tm_scroll_up'

  txa
  pha

  screen 0 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 40 * + hi lda.#
  z_dst lo 1 + sta.z
  screen 1 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 1 40 * + hi lda.#
  z_src lo 1 + sta.z

  24 ldx.#

l: @loop1

  0 ldy.#

  :noname 40 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :128 bcc
  z_src lo 1 + inc.z
l: :128

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :129 bcc
  z_dst lo 1 + inc.z
l: :129

  dex
  :130 beq
  @loop1 jmp
l: :130

  0 ldy.#
  $20 lda.#

l: @loop3

  screen 24 40 * + sta.y
  iny
  40 cpy.#
  @loop3 bne

  pla
  tax

  rts



l: tm_scroll_down'

  txa
  pha

  screen 24 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 24 40 * + hi lda.#
  z_dst lo 1 + sta.z
  screen 23 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 23 40 * + hi lda.#
  z_src lo 1 + sta.z

  24 ldx.#

l: @loop1'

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
  :131 bcs
  z_src lo 1 + dec.z
l: :131

  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :132 bcs
  z_dst lo 1 + dec.z
l: :132

  dex
  :133 beq
  @loop1' jmp
l: :133

  0 ldy.#
  $20 lda.#

l: @loop3'

  screen sta.y
  iny
  40 cpy.#
  @loop3' bne

  pla
  tax

  rts



l: tm_scroll_left'

  txa
  pha

  screen 0 + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 + hi lda.#
  z_dst lo 1 + sta.z
  screen 1 + lo lda.#
  z_src lo 0 + sta.z
  screen 1 + hi lda.#
  z_src lo 1 + sta.z

  25 ldx.#

l: @loop1.2

  0 ldy.#

  :noname 39 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute

  $20 lda.#
  z_dst sta.ziy

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :134 bcc
  z_src lo 1 + inc.z
l: :134

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :135 bcc
  z_dst lo 1 + inc.z
l: :135

  dex
  :136 beq
  @loop1.2 jmp
l: :136
  pla
  tax

  rts



l: tm_scroll_right'

  txa
  pha

  screen 0 + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 + hi lda.#
  z_dst lo 1 + sta.z
  screen 1 - lo lda.#
  z_src lo 0 + sta.z
  screen 1 - hi lda.#
  z_src lo 1 + sta.z

  25 ldx.#

l: @loop1.3

  39 ldy.#

  :noname 39 0 do
  z_src lda.ziy
  z_dst sta.ziy
  dey
  loop ; execute

  $20 lda.#
  z_dst sta.ziy

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :137 bcc
  z_src lo 1 + inc.z
l: :137

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :138 bcc
  z_dst lo 1 + inc.z
l: :138

  dex
  :139 beq
  @loop1.3 jmp
l: :139

  pla
  tax

  rts



l: tm_tile_corners

  $5d db $5d db $6d db $7d db
  $5d db $5d db $70 db $6e db
  $6e db $7d db $40 db $40 db
  $70 db $6d db $40 db $40 db


l: timeline_seq

  tm_pos_abs db 10 db 0 db
  tm_pos_down db 10 db
  tm_delay db 25 db
  tm_pos_right db 5 db
  tm_point db
  tm_delay db 25 db
  tm_text db $31 db $39 db $39 db $35 db $20 db $17 db $09 db $0e db $04 db $0f db $17 db $13 db $27 db $39 db $35 db 0 db  \ windows 95
  tm_pos_rel db 1 db 0 db
  tm_pos_right db 5 db
  tm_pos_down db 5 db
  tm_pos_left db 6 db
  tm_pos_rel db 23 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_delay db 25 db
  tm_text db $31 db $39 db $39 db $34 db $20 db $13 db $0f db $0e db $19 db $20 db $10 db $0c db $01 db $19 db $13 db $14 db $01 db $14 db $09 db $0f db $0e db 0 db  \ playstation
  tm_scroll_up db 5 db
  tm_pos_restore db
  tm_pos_rel db 0 db 4 negate lo db
  tm_pos_down db 5 db
  tm_point db
  tm_delay db 25 db
  tm_text db $31 db $39 db $39 db $33 db $20 db $09 db $0e db $14 db $05 db $0c db $20 db $10 db $05 db $0e db $14 db $09 db $15 db $0d db 0 db  \ pentium
  tm_pos_rel db 1 db 0 db
  tm_pos_right db 10 db
  tm_delay db 25 db
  tm_scroll_left db 30 db
  tm_pos_rel db 30 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_delay db 25 db
  tm_text db $31 db $39 db $39 db $32 db $20 db $07 db $12 db $01 db $16 db $09 db $13 db $20 db $15 db $0c db $14 db $12 db $01 db $13 db $0f db $15 db $0e db $04 db 0 db  \ gravis
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_delay db 25 db
  tm_text db $01 db $0d db $09 db $07 db $01 db $20 db $01 db $07 db $01 db 0 db  \ amiga aga
  tm_scroll_up db 15 db
  tm_pos_restore db
  tm_pos_rel db 0 db 14 negate lo db
  tm_pos_down db 5 db
  tm_pos_store db
  tm_point db
  tm_delay db 10 db
  tm_text db $31 db $39 db $39 db $31 db $20 db $03 db $04 db $14 db $16 db 0 db  \ cdtv
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 5 db
  tm_pos_right db 5 db
  tm_point db
  tm_delay db 10 db
  tm_text db $16 db $09 db $12 db $14 db $15 db $01 db $0c db $09 db $14 db $19 db 0 db  \ virtuality
  tm_pos_rel db 1 db 0 db
  tm_delay db 10 db
  tm_scroll_left db 34 db
  tm_pos_rel db 33 negate lo db 0 db
  tm_pos_right db 10 db
  tm_point db
  tm_delay db 10 db
  tm_text db $31 db $39 db $39 db $30 db $20 db $13 db $15 db $10 db $05 db $12 db $20 db $0e db $09 db $0e db $14 db $05 db $0e db $04 db $0f db 0 db  \ snes
  tm_pos_rel db 1 db 0 db
  tm_delay db 10 db
  tm_scroll_up db 15 db
  tm_pos_rel db 0 db 15 negate lo db
  tm_pos_right db 3 db
  tm_pos_down db 5 db
  tm_pos_left db 7 db
  tm_pos_rel db 18 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_delay db 10 db
  tm_text db $31 db $39 db $38 db $39 db $20 db $09 db $0e db $14 db $05 db $0c db $20 db $38 db $30 db $34 db $38 db $36 db 0 db  \ intel 486
  tm_delay db 10 db
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_delay db 10 db
  tm_text db $07 db $01 db $0d db $05 db $20 db $02 db $0f db $19 db 0 db  \ game boy
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_store db
  tm_point db
  tm_text db $13 db $0f db $15 db $0e db $04 db $20 db $02 db $0c db $01 db $13 db $14 db $05 db $12 db 0 db  \ sound blaster
  tm_scroll_up db 10 db
  tm_pos_restore db
  tm_pos_rel db 0 db 9 negate lo db
  tm_pos_down db 3 db
  tm_pos_left db 10 db
  tm_pos_down db 3 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $38 db $20 db $13 db $05 db $07 db $01 db $20 db $07 db $05 db $0e db $05 db $13 db $09 db $13 db 0 db  \ sega
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $37 db $20 db $16 db $07 db $01 db 0 db  \ vga
  tm_scroll_up db 15 db
  tm_pos_restore db
  tm_pos_rel db 0 db 14 negate lo db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_text db $09 db $02 db $0d db $20 db $10 db $13 db $2f db $32 db 0 db  \ ps/2
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_store db
  tm_point db
  tm_text db $01 db $04 db $0c db $09 db $02 db 0 db  \ adlib
  tm_pos_restore db
  tm_scroll_right db 22 db
  tm_pos_rel db 21 db 0 db
  tm_pos_left db 23 db
  tm_pos_down db 4 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $36 db $20 db $04 db $05 db $13 db $0b db $10 db $12 db $0f db $20 db $33 db $38 db $36 db 0 db  \ deskpro 386
  tm_pos_restore db
  tm_scroll_up db 15 db
  tm_pos_rel db 0 db 14 negate lo db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_point db
  tm_text db $1a db $18 db $20 db $13 db $10 db $05 db $03 db $14 db $12 db $15 db $0d db $20 db $31 db $32 db $38 db $0b db 0 db  \ spectrum 128k
  tm_pos_rel db 1 db 0 db
  tm_pos_right db 3 db
  tm_pos_down db 5 db
  tm_pos_left db 10 db
  tm_pos_rel db 17 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $35 db $20 db $01 db $0d db $09 db $07 db $01 db $20 db $31 db $30 db $30 db $30 db 0 db  \ amiga 1000
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_text db $01 db $14 db $01 db $12 db $09 db $20 db $13 db $14 db 0 db  \ atari st
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_scroll_left db 10 db
  tm_pos_rel db 10 negate lo db 0 db
  tm_pos_right db 10 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $34 db $20 db $01 db $0d db $13 db $14 db $12 db $01 db $04 db $20 db $03 db $10 db $03 db 0 db  \ amstrad cpc
  tm_scroll_up db 22 db
  tm_pos_restore db
  tm_pos_rel db 0 db 21 negate lo db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_text db $0d db $01 db $03 db $09 db $0e db $14 db $0f db $13 db $08 db 0 db  \ macintosh
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 2 db
  tm_pos_left db 5 db
  tm_pos_down db 2 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $33 db $20 db $0d db $13 db $18 db 0 db  \ msx
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_text db $06 db $01 db $0d db $09 db $03 db $0f db $0d db 0 db  \ famicom
  tm_scroll_up db 10 db
  tm_pos_restore db
  tm_pos_rel db 0 db 9 negate lo db
  tm_pos_down db 3 db
  tm_pos_rel db 10 negate lo db 1 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $32 db $20 db $03 db $0f db $0d db $0d db $0f db $04 db $0f db $12 db $05 db $20 db $36 db $34 db 0 db  \ c64
  tm_scroll_up db 5 db
  tm_pos_restore db
  tm_pos_rel db 0 db 4 negate lo db
  tm_pos_down db 4 db
  tm_pos_right db 5 db
  tm_pos_store db
  tm_point db
  tm_text db $1a db $18 db $20 db $13 db $10 db $05 db $03 db $14 db $12 db $15 db $0d db 0 db  \ spectrum
  tm_scroll_up db 5 db
  tm_pos_restore db
  tm_pos_rel db 0 db 4 negate lo db
  tm_pos_down db 3 db
  tm_pos_rel db 5 negate lo db 1 db
  tm_point db
  tm_text db $31 db $39 db $38 db $31 db $20 db $13 db $09 db $0e db $03 db $0c db $01 db $09 db $12 db $20 db $1a db $18 db $38 db $31 db 0 db  \ zx81
  tm_pos_rel db 1 db 0 db
  tm_pos_right db 3 db
  tm_pos_down db 5 db
  tm_pos_left db 6 db
  tm_pos_rel db 13 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_text db $09 db $02 db $0d db $20 db $10 db $03 db $20 db $35 db $31 db $35 db $30 db 0 db  \ ibm pc
  tm_pos_restore db
  tm_pos_store db
  tm_pos_rel db 0 db 1 db
  tm_pos_down db 3 db
  tm_scroll_up db 5 db
  tm_pos_restore db
  tm_pos_rel db 5 negate lo db 0 db
  tm_pos_store db
  tm_point db
  tm_text db $31 db $39 db $38 db $30 db $20 db $03 db $0f db $0d db $0d db $0f db $04 db $0f db $12 db $05 db $20 db $16 db $09 db $03 db $2d db $32 db $30 db 0 db  \ vic-20
  tm_pos_restore db
  tm_pos_rel db 0 db 1 db
  tm_pos_store db
  tm_pos_down db 7 db
  tm_scroll_up db 19 db
  tm_pos_restore db
  tm_pos_rel db 0 db 18 negate lo db
  tm_pos_down db 12 db
  tm_point db
  tm_text db $17 db $05 db $20 db $0e db $05 db $05 db $04 db $20 db $14 db $0f db $20 db $07 db $0f db $20 db $04 db $05 db $05 db $10 db $05 db $12 db $2e db $2e db $2e db 0 db  \ deeper
  tm_blink db 16 db
  tm_scroll_up db 15 db
  tm_eof db

l: tm_prev_dir tm_pos_down db
l: tm_blink_buf 40 $20 ds-fill
l: tm_src_ptr 0 dw
l: tm_put_x 0 db
l: tm_put_y 0 db
l: tm_put_xr 0 db
l: tm_put_yr 0 db
l: tm_put_dx 0 db
l: tm_put_dy 0 db
l: tm_put_cnt 0 db
l: tm_delay' 0 db
l: tm_tile_first 0 db
l: tm_tile_next 0 db
l: tm_tag 0 db
l: tm_point_flag 0 db
l: tm_text_adr 0 dw
l: tm_text_len 0 db
