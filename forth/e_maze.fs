\ e_maze.fs - from e_maze.s by tools/s2fs.py

forward mz_pos_x mz_pos_y mz_row_cnt mz_delay mz_scroll mz_dir mz_rows_all maze_state_0
forward mz_len maze_state_12 maze_state_3 maze_state_4 mz_delay_set mz_rnd_mask maze_state_5678 maze_do_scroll_and_delay
forward :226 :227 :228 :229 :230 @noscroll @next.4 @clip_left
forward @clip_right @clip_common @noscroll' @next.5 @type1 @typenext @clip_left' @clip_right'
forward @clip_common' @done.8 :232 mz_large_tiles :233 :234 mz_xmax @type1'
forward @type0_next :235 :236 :237 @next.7 @type1_next :238 :239
forward :240 :241 @left @noclip @done.9 :242 :243 @next.8
forward :244 @type1.2 @type0_next1 :245 :246 :247 :248 :249
forward :250 :251 :252 @type1_next1 :253 :254 :255 :256
forward :257 :258 :259 :260

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_maze

  0 lda.#
  mz_pos_x sta
  mz_pos_y sta
  mz_row_cnt sta
  mz_delay sta
  mz_scroll sta

  1 lda.#
  mz_dir sta
  6 lda.#
  mz_rows_all sta

  maze_state_0 jsr  \ 1x1 normal speed

  0 lda.#
  mz_row_cnt sta
  12 lda.#
  mz_rows_all sta
  2 lda.#
  mz_dir sta
  mz_len sta

  maze_state_12 jsr  \ 1x1 double and quad speed

  0 lda.#
  mz_row_cnt sta
  12 lda.#
  mz_rows_all sta
  4 lda.#
  mz_dir sta
  mz_len sta

  maze_state_12 jsr

  23 lda.#
  mz_pos_y sta
  0 lda.#
  mz_pos_x sta
  mz_row_cnt sta
  10 lda.#
  mz_rows_all sta
  4 lda.#
  mz_dir sta
  2 lda.#
  mz_len sta
  2 lda.#
  mz_scroll sta

  maze_state_3 jsr  \ 2x2 double speed

  25 6 - lda.#
  mz_pos_y sta
  0 lda.#
  mz_pos_x sta
  mz_row_cnt sta
  mz_dir sta
  4 lda.#
  mz_rows_all sta
  6 lda.#
  mz_scroll sta

  maze_state_4 jsr  \ 4x4 one by one

  0 lda.#
  mz_row_cnt sta
  8 lda.#
  mz_rows_all sta
  2 lda.#
  mz_delay_set sta
  1 lda.#
  mz_rnd_mask sta

  maze_state_5678 jsr  \ 4x4 whole row

  0 lda.#
  mz_row_cnt sta
  8 lda.#
  mz_rows_all sta
  2 lda.#
  mz_delay_set sta
  3 lda.#
  mz_rnd_mask sta

  maze_state_5678 jsr

  0 lda.#
  mz_row_cnt sta
  8 lda.#
  mz_rows_all sta
  0 lda.#
  mz_delay_set sta
  7 lda.#
  mz_rnd_mask sta

  maze_state_5678 jsr

  0 lda.#
  mz_row_cnt sta
  8 lda.#
  mz_rows_all sta
  0 lda.#
  mz_delay_set sta
  15 lda.#
  mz_rnd_mask sta

  maze_state_5678 jsr

  25 lda.#
  mz_scroll sta

  maze_do_scroll_and_delay jmp  \ jsr:rts




l: maze_pos_to_dst

  mz_pos_y ldy
  scr40_table_l lda.y
  z_dst lo 0 + sta.z
  scr40_table_h lda.y
  z_dst lo 1 + sta.z

  rts



l: maze_do_scroll_and_delay

l: @delay'

  mz_delay lda
  :226 beq
  wait_frame jsr
  mz_delay dec
  :226 beq
  @delay' jmp
l: :226

l: @scroll

  mz_scroll lda
  :227 bne
  rts
l: :227

  wait_frame jsr

  screen 1 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 1 40 * + hi lda.#
  z_src lo 1 + sta.z
  screen 0 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 40 * + hi lda.#
  z_dst lo 1 + sta.z

  24 ldx.#

l: @loop.8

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
  :228 bcc
  z_src lo 1 + inc.z
l: :228
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :229 bcc
  z_dst lo 1 + inc.z
l: :229

  dex
  :230 beq
  @loop.8 jmp
l: :230

  $20 lda.#
  :noname 40 0 do
  screen 24 40 * + i + sta
  loop ; execute

  mz_scroll dec

  @scroll jmp



l: maze_state_0

l: @loop.9

  maze_do_scroll_and_delay jsr

  wait_frame jsr

  maze_pos_to_dst jsr

  rand8 jsr
  1 and.#
  clc
  $4d adc.#

  mz_pos_x ldy
  z_dst sta.ziy

  mz_pos_x lda
  clc
  mz_dir adc
  mz_pos_x sta
  40 cmp.#
  @loop.9 bcc

  0 lda.#
  mz_pos_x sta

  mz_pos_y lda
  24 cmp.#
  @noscroll bcc
  1 lda.#
  mz_scroll sta
  @next.4 jmp

l: @noscroll

  mz_pos_y inc

l: @next.4

  mz_row_cnt inc
  mz_row_cnt lda
  mz_rows_all cmp
  @loop.9 bcc

  rts



l: maze_state_12

l: @loop.10

  maze_do_scroll_and_delay jsr

  wait_frame jsr

  maze_pos_to_dst jsr

  mz_pos_x ldy
  mz_len ldx
l: :231
  rand8 jsr
  1 and.#
  clc
  $4d adc.#

  z_dst sta.ziy
  iny
  dex
  :231 bne

  mz_pos_x lda
  clc
  mz_dir adc
  mz_pos_x sta
  @clip_left bmi
  40 cmp.#
  @clip_right bcs
  @loop.10 jmp

l: @clip_left

  0 lda.#
  mz_pos_x sta

  @clip_common jmp

l: @clip_right

  40 lda.#
  sec
  mz_dir sbc
  mz_pos_x sta

  @clip_common jmp

l: @clip_common

  mz_dir lda
  $ff eor.#
  clc
  1 adc.#
  mz_dir sta

  mz_pos_y lda
  24 cmp.#
  @noscroll' bcc
  1 lda.#
  mz_scroll sta
  @next.5 jmp

l: @noscroll'

  mz_pos_y inc

l: @next.5

  mz_row_cnt inc
  mz_row_cnt lda
  mz_rows_all cmp
  @loop.10 bcc

l: @done.7

  rts



l: maze_state_3

l: @loop.11

  maze_do_scroll_and_delay jsr

  wait_frame jsr

  maze_pos_to_dst jsr

  mz_pos_x ldy
  mz_len ldx

l: @loopdraw

  tya
  pha

  rand8 jsr
  1 and.#
  @type1 beq

l: @type0

  $4d lda.#
  z_dst sta.ziy
  iny
  $20 lda.#
  z_dst sta.ziy
  tya
  clc
  39 adc.#
  tay
  $20 lda.#
  z_dst sta.ziy
  iny
  $4d lda.#
  z_dst sta.ziy

  @typenext jmp

l: @type1

  $20 lda.#
  z_dst sta.ziy
  iny
  $4e lda.#
  z_dst sta.ziy
  tya
  clc
  39 adc.#
  tay
  $4e lda.#
  z_dst sta.ziy
  iny
  $20 lda.#
  z_dst sta.ziy

l: @typenext

  pla
  tay
  iny
  iny
  dex
  @loopdraw bne

  mz_pos_x lda
  clc
  mz_dir adc
  mz_pos_x sta
  @clip_left' bmi
  40 cmp.#
  @clip_right' bcs
  @loop.11 jmp

l: @clip_left'

  0 lda.#
  mz_pos_x sta

  @clip_common' jmp

l: @clip_right'

  40 lda.#
  sec
  mz_dir sbc
  mz_pos_x sta

  @clip_common' jmp

l: @clip_common'

  mz_dir lda
  $ff eor.#
  clc
  1 adc.#
  mz_dir sta

  2 lda.#
  mz_scroll sta

l: @next.6

  mz_row_cnt inc
  mz_row_cnt lda
  mz_rows_all cmp
  @done.8 bcs
  @loop.11 jmp

l: @done.8

  rts



l: maze_state_4

l: @loop.12

  maze_do_scroll_and_delay jsr

  wait_frame jsr

  maze_pos_to_dst jsr

  z_dst lo 0 + lda.z
  clc
  mz_pos_x adc
  z_dst lo 0 + sta.z
  :232 bcc
  z_dst lo 1 + inc.z
l: :232

  mz_large_tiles lo lda.#
  z_src lo 0 + sta.z
  mz_large_tiles hi lda.#
  z_src lo 1 + sta.z

  rand8 jsr
  1 and.#
  :233 beq
  z_src lo 0 + lda.z
  clc
  6 adc.#
  z_src lo 0 + sta.z
  :233 bcc
  z_src lo 1 + inc.z
l: :233

  6 ldx.#
  mz_pos_x lda
  36 cmp.#
  :234 bcc
  4 ldx.#
l: :234
  mz_xmax stx

  mz_dir lda
  @type1' bne

l: @type0'

  0 lda.#
  z_cnt lo sta.z

l: @type0_1

  0 ldy.#

l: @type0_2

  z_src lda.ziy
  @type0_next beq
  tax

  0 cpy.#
  :235 bne
  z_cnt lo lda.z
  :235 bne
  z_dst lda.ziy
  $e7 cmp.#
  :235 bne
  $5f ldx.#
l: :235
  txa
  z_dst sta.ziy

l: @type0_next

  iny
  mz_xmax cpy
  @type0_2 bne

  z_src lo 0 + lda.z
  clc
  12 adc.#
  z_src lo 0 + sta.z
  :236 bcc
  z_src lo 1 + inc.z
l: :236
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :237 bcc
  z_dst lo 1 + inc.z
l: :237

  z_cnt lo inc.z
  z_cnt lo lda.z
  6 cmp.#
  @type0_1 bne

  @next.7 jmp

l: @type1'

  0 lda.#
  z_cnt lo sta.z

l: @type1_1

  0 ldy.#

l: @type1_2

  z_src lda.ziy
  @type1_next beq
  tax

  3 1 + cpy.#
  :238 bcc
  z_dst lda.ziy
  $20 cmp.#
  @type1_next bne
l: :238

  0 cpy.#
  :239 bne
  z_cnt lo lda.z
  :239 bne
  z_dst lda.ziy
  $e7 cmp.#
  :239 bne
  $5f ldx.#
l: :239
  txa
  z_dst sta.ziy

l: @type1_next

  iny
  mz_xmax cpy
  @type1_2 bne

  z_src lo 0 + lda.z
  clc
  12 adc.#
  z_src lo 0 + sta.z
  :240 bcc
  z_src lo 1 + inc.z
l: :240
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :241 bcc
  z_dst lo 1 + inc.z
l: :241

  z_cnt lo inc.z
  z_cnt lo lda.z
  6 cmp.#
  @type1_1 bne



l: @next.7

  mz_dir lda
  @left bne

l: @right

  mz_pos_x lda
  clc
  4 adc.#
  mz_pos_x sta
  40 cmp.#
  @noclip bcc

  1 lda.#
  mz_dir sta
  36 lda.#
  mz_pos_x sta
  4 lda.#
  mz_scroll sta
  mz_row_cnt inc

  @noclip jmp

l: @left

  mz_pos_x lda
  sec
  4 sbc.#
  mz_pos_x sta

  @noclip bpl

  0 lda.#
  mz_dir sta
  mz_pos_x sta
  4 lda.#
  mz_scroll sta
  mz_row_cnt inc

l: @noclip

  mz_row_cnt lda
  mz_rows_all cmp
  @done.9 bcs

  4 cmp.#
  :242 bcs
  2 lda.#
  mz_delay sta
l: :242
  @loop.12 jmp

l: @done.9

  rts



l: maze_state_5678

l: @loop.13

  maze_do_scroll_and_delay jsr

  0 lda.#
  mz_pos_x sta

l: @looprow

  mz_pos_y ldy
  scr40_table_l lda.y
  clc
  mz_pos_x adc
  z_dst lo 0 + sta.z
  scr40_table_h lda.y
  0 adc.#
  z_dst lo 1 + sta.z

  rand8 jsr
  mz_rnd_mask and.
  2 cmp.#
  :243 bcc
  @next.8 jmp
l: :243

  mz_large_tiles lo ldx.#
  z_src lo 0 + stx.z
  mz_large_tiles hi ldx.#
  z_src lo 1 + stx.z

  1 and.#
  :244 beq
  z_src lo 0 + lda.z
  clc
  6 adc.#
  z_src lo 0 + sta.z
  :244 bcc
  z_src lo 1 + inc.z
l: :244

  mz_pos_x lda
  36 cmp.#
  @type1.2 bcs

l: @type0.2

  0 lda.#
  z_cnt lo sta.z

l: @type0_1'

  0 ldy.#

  z_src lda.ziy
  @type0_next1 beq
  tax

  0 cpy.#
  :245 bne
  z_cnt lo lda.z
  :245 bne
  z_dst lda.ziy
  $e7 cmp.#
  :245 bne
  $5f ldx.#
l: :245
  txa
  z_dst sta.ziy

l: @type0_next1

  iny

\ .repeat 5 (unrolled)
  z_src lda.ziy
  :246 beq
  z_dst sta.ziy
l: :246
  iny
  z_src lda.ziy
  :247 beq
  z_dst sta.ziy
l: :247
  iny
  z_src lda.ziy
  :248 beq
  z_dst sta.ziy
l: :248
  iny
  z_src lda.ziy
  :249 beq
  z_dst sta.ziy
l: :249
  iny
  z_src lda.ziy
  :250 beq
  z_dst sta.ziy
l: :250
  iny
\ .endrepeat

  z_src lo 0 + lda.z
  clc
  12 adc.#
  z_src lo 0 + sta.z
  :251 bcc
  z_src lo 1 + inc.z
l: :251
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :252 bcc
  z_dst lo 1 + inc.z
l: :252

  z_cnt lo inc.z
  z_cnt lo lda.z
  6 cmp.#
  @type0_1' bne

  @next.8 jmp



l: @type1.2

  0 lda.#
  z_cnt lo sta.z

l: @type1_1'

  0 ldy.#

  z_src lda.ziy
  @type1_next1 beq
  tax

  0 cpy.#
  :253 bne
  z_cnt lo lda.z
  :253 bne
  z_dst lda.ziy
  $e7 cmp.#
  :253 bne
  $5f ldx.#
l: :253
  txa
  z_dst sta.ziy

l: @type1_next1

  iny

\ .repeat 3 (unrolled)
  z_src lda.ziy
  :254 beq
  z_dst sta.ziy
l: :254
  iny
  z_src lda.ziy
  :255 beq
  z_dst sta.ziy
l: :255
  iny
  z_src lda.ziy
  :256 beq
  z_dst sta.ziy
l: :256
  iny
\ .endrepeat

  z_src lo 0 + lda.z
  clc
  12 adc.#
  z_src lo 0 + sta.z
  :257 bcc
  z_src lo 1 + inc.z
l: :257
  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :258 bcc
  z_dst lo 1 + inc.z
l: :258

  z_cnt lo inc.z
  z_cnt lo lda.z
  6 cmp.#
  @type1_1' bne



l: @next.8

  mz_pos_x lda
  clc
  4 adc.#
  mz_pos_x sta

  40 cmp.#
  :259 bcs
  @looprow jmp
l: :259

  4 lda.#
  mz_scroll sta

  mz_delay_set lda
  mz_delay sta

  mz_row_cnt inc
  mz_row_cnt lda
  mz_rows_all cmp
  :260 beq
  @loop.13 jmp
l: :260

  rts



l: mz_large_tiles

  $4d db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $e9 db $00 db $00 db
  $65 db $4d db $00 db $00 db $00 db $00 db $00 db $00 db $e9 db $e7 db $00 db $00 db
  $4d db $65 db $4d db $00 db $00 db $00 db $00 db $e9 db $e7 db $69 db $00 db $00 db
  $00 db $4d db $65 db $4d db $00 db $00 db $e9 db $e7 db $69 db $00 db $00 db $00 db
  $00 db $00 db $4d db $65 db $65 db $00 db $e7 db $69 db $00 db $00 db $00 db $00 db
  $00 db $00 db $00 db $4d db $65 db $00 db $69 db $00 db $00 db $00 db $00 db $00 db

l: mz_pos_x 0 db
l: mz_pos_y 0 db
l: mz_dir 0 db
l: mz_len 0 db
l: mz_row_cnt 0 db
l: mz_rows_all 0 db
l: mz_scroll 0 db
l: mz_delay 0 db
l: mz_delay_set 0 db
l: mz_xmax 0 db
l: mz_rnd_mask 0 db
