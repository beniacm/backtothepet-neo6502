\ e_checkers.fs - from e_checkers.s by tools/s2fs.py

forward ch_delay_cnt checkers_clear checkers_intro checkers_state_0 checkers_state_1 checkers_state_2 checkers_state_3 checkers_state_4
forward checkers_state_5 checkers_state_6 checkers_wait_frame_delay checkers_render_horz ch_offsets :264 ch_state_sub ch_state_cnt
forward checkers_render_vert :265 ch_speed @type23 @next.9 :268 :269 :270
forward :271 :272 @type1.3 checkers_splash @next.10 :275 @setspeed :276
forward ch_parallax_speed :277 :278 :279 :280 :281 :282 ch_buf_normal
forward ch_buf_invert ch_buf_time :286 :285 checkers_fill_anim :288 :287 :290
forward :289 :292 :291 :294 :293 :296 :295 :298
forward :297 :300 :299 :302 :301 :304 :303 @render_normal
forward @render_inv @render_next :305 :306 @done.10 checkers_horz :307 :308
forward :309 checkers_vert :310

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_checkers

  0 lda.#
  ch_delay_cnt sta

  checkers_clear jsr

  checkers_intro jsr

  wait_marker jsr

  checkers_state_0 jsr
  checkers_state_1 jsr
  checkers_state_2 jsr
  checkers_state_3 jsr
  checkers_state_4 jsr
  checkers_state_5 jsr
  checkers_state_6 jsr

  checkers_clear jsr
  checkers_wait_frame_delay jsr
  checkers_render_horz jsr

  \ jsr wait_marker
  15 ldx.#
l: :261
  wait_frame jsr
  dex
  :261 bne

  rts



l: checkers_clear

  0 ldx.#
l: :262
  16 3 lshift lda.#
  ch_offsets sta.x
  inx
  0 lda.#
  ch_offsets sta.x
  inx
  20 cpx.#
  :262 bne

  rts



l: checkers_wait_frame_delay

l: :263
  wait_frame jsr

  ch_delay_cnt lda
  :264 beq
  ch_delay_cnt dec
  :263 jmp
l: :264
  rts



l: checkers_state_0

  0 lda.#
  ch_state_sub sta
  ch_state_cnt sta

l: @loop.14

  ch_state_sub lda
  1 and.#
  tax

l: @calc

  ch_offsets lda.x
  clc
  1 3 lshift adc.#
  ch_offsets sta.x
  inx
  inx
  20 cpx.#
  @calc bcc

  checkers_wait_frame_delay jsr
  checkers_render_horz jsr

  ch_state_cnt inc
  ch_state_cnt lda
  32 cmp.#
  @loop.14 bcc

  0 lda.#
  ch_state_cnt sta
  8 lda.#
  ch_delay_cnt sta
  ch_state_sub inc
  ch_state_sub lda
  4 cmp.#
  @loop.14 bcc

  rts



l: checkers_state_1

  0 lda.#
  ch_state_sub sta
  ch_state_cnt sta

l: @loop.15

  ch_state_sub lda
  1 and.#
  tax

l: @calc'

  ch_offsets lda.x
  sec
  1 3 lshift sbc.#
  ch_offsets sta.x
  inx
  inx
  20 cpx.#
  @calc' bcc

  checkers_wait_frame_delay jsr
  checkers_render_horz jsr

  ch_state_cnt inc
  ch_state_cnt lda
  32 cmp.#
  @loop.15 bcc

  0 lda.#
  ch_state_cnt sta
  8 lda.#
  ch_delay_cnt sta
  ch_state_sub inc
  ch_state_sub lda
  4 cmp.#
  @loop.15 bcc

  rts



l: checkers_state_2

  0 lda.#
  ch_state_sub sta
  ch_state_cnt sta

l: @loop.16

  ch_state_sub lda
  3 and.#
  asl.a
  z_temp lo sta.z

  8 lda.#
  sec
  z_temp lo sbc.z
  tax

  ch_offsets 0 - lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 0 - sta.x
  ch_offsets 1 - lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 1 - sta.x
  ch_offsets 2 - lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 2 - sta.x

  11 lda.#
  clc
  z_temp lo adc.z
  tax

  ch_offsets 0 + lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 0 + sta.x
  ch_offsets 1 + lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 1 + sta.x
  ch_offsets 2 + lda.x
  sec
  2 3 lshift sbc.#
  ch_offsets 2 + sta.x


  checkers_wait_frame_delay jsr
  checkers_render_vert jsr

  ch_state_cnt inc
  ch_state_cnt lda
  16 cmp.#
  @loop.16 bcc

  0 lda.#
  ch_state_cnt sta
  8 lda.#
  ch_delay_cnt sta
  ch_state_sub inc
  ch_state_sub lda
  4 cmp.#
  @loop.16 bcc

  rts



l: checkers_state_3

  0 lda.#
  ch_state_sub sta
  ch_state_cnt sta

l: @loop.17

  ch_state_sub lda
  3 and.#
  asl.a
  z_temp lo sta.z

  1 lda.#
  clc
  z_temp lo adc.z
  tax

  ch_offsets 0 + lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 0 + sta.x
  ch_offsets 1 + lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 1 + sta.x
  ch_offsets 2 + lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 2 + sta.x

  18 lda.#
  sec
  z_temp lo sbc.z
  tax

  ch_offsets 0 - lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 0 - sta.x
  ch_offsets 1 - lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 1 - sta.x
  ch_offsets 2 - lda.x
  clc
  2 3 lshift adc.#
  ch_offsets 2 - sta.x


  checkers_wait_frame_delay jsr
  checkers_render_vert jsr

  ch_state_cnt inc
  ch_state_cnt lda
  16 cmp.#
  @loop.17 bcc

  0 lda.#
  ch_state_cnt sta
  8 lda.#
  ch_delay_cnt sta
  ch_state_sub inc
  ch_state_sub lda
  4 cmp.#
  @loop.17 bcc

  rts



l: checkers_state_4

  0 lda.#
  ch_state_sub sta
  ch_state_cnt sta

l: @loop.18

  2 3 lshift ldx.#
  ch_state_sub lda
  4 cmp.#
  :265 bcc
  4 3 lshift ldx.#
l: :265
  ch_speed stx

  0 ldx.#
  3 and.#
  2 cmp.#
  @type23 bcs

l: @type01

l: :266
  ch_offsets lda.x
  sec
  ch_speed sbc
  ch_offsets sta.x
  inx
  inx
  20 cpx.#
  :266 bcc

  @next.9 jmp

l: @type23

l: :267
  ch_offsets lda.x
  clc
  ch_speed adc
  ch_offsets sta.x
  inx
  inx
  20 cpx.#
  :267 bcc

  @next.9 jmp

l: @next.9


  checkers_wait_frame_delay jsr

  ch_state_sub lda
  ror.a
  :268 bcs
  checkers_render_horz jsr
  :269 jmp
l: :268
  checkers_render_vert jsr
l: :269


  ch_state_cnt inc
  ch_state_cnt lda
  16 cmp.#
  :270 bcs
  @loop.18 jmp
l: :270
  0 lda.#
  ch_state_cnt sta
  ch_state_sub lda
  4 cmp.#
  :271 bcs
  8 lda.#
  ch_delay_cnt sta
l: :271

  ch_state_sub inc
  ch_state_sub lda
  12 cmp.#
  :272 bcs
  @loop.18 jmp
l: :272

  rts



l: checkers_state_5

  0 lda.#
  ch_state_cnt sta
  ch_state_sub sta

l: @loop.19

  ch_state_sub lda
  @type1.3 bne

l: @type0.3

  0 ldx.#
  ch_state_cnt ldy
l: :273
  checkers_splash lda.y
  clc
  16 3 lshift adc.#
  ch_offsets sta.x
  iny
  inx
  checkers_splash lda.y
  ch_offsets sta.x
  iny
  inx
  20 cpx.#
  :273 bcc

  @next.10 jmp

l: @type1.3

  19 ldx.#
  ch_state_cnt ldy
l: :274
  checkers_splash lda.y
  ch_offsets sta.x
  iny
  dex
  checkers_splash lda.y
  clc
  16 3 lshift adc.#
  ch_offsets sta.x
  iny
  dex
  :274 bpl

l: @next.10


  checkers_wait_frame_delay jsr
  checkers_render_vert jsr

  ch_state_cnt lda
  120 cmp.#
  :275 bcs
  ch_state_cnt inc
  @loop.19 jmp
l: :275
  0 lda.#
  ch_state_cnt sta
  ch_state_sub inc
  ch_state_sub lda
  2 cmp.#
  @loop.19 bne

  rts



l: checkers_state_6

  0 lda.#
  ch_state_cnt sta
  ch_state_sub sta

l: @loop.20

  ch_state_cnt lda
  0 6 * ldx.#
  132 cmp.#
  @setspeed bcc
  1 6 * ldx.#
  140 cmp.#
  @setspeed bcc
  2 6 * ldx.#
  148 cmp.#
  @setspeed bcc
  3 6 * ldx.#

l: @setspeed


  ch_state_cnt lda
  5 32 * 2 u/ cmp.#
  :276 bcc
  ch_offsets 0 + lda
  clc
  ch_parallax_speed 0 + adc.x
  ch_offsets 0 + sta
  clc
  16 8 * adc.#
  ch_offsets 11 + sta
l: :276

  ch_state_cnt lda
  4 32 * 2 u/ cmp.#
  :277 bcc
  ch_offsets 1 + lda
  clc
  ch_parallax_speed 1 + adc.x
  ch_offsets 1 + sta
  clc
  16 8 * adc.#
  ch_offsets 10 + sta
l: :277

  ch_state_cnt lda
  3 32 * 2 u/ cmp.#
  :278 bcc
  ch_offsets 2 + lda
  clc
  ch_parallax_speed 2 + adc.x
  ch_offsets 2 + sta
  clc
  16 8 * adc.#
  ch_offsets 9 + sta
l: :278

  ch_state_cnt lda
  2 32 * 2 u/ cmp.#
  :279 bcc
  ch_offsets 3 + lda
  clc
  ch_parallax_speed 3 + adc.x
  ch_offsets 3 + sta
  clc
  16 8 * adc.#
  ch_offsets 8 + sta
l: :279

  ch_state_cnt lda
  1 32 * 2 u/ cmp.#
  :280 bcc
  ch_offsets 4 + lda
  clc
  ch_parallax_speed 4 + adc.x
  ch_offsets 4 + sta
  clc
  16 8 * adc.#
  ch_offsets 7 + sta
l: :280

  ch_offsets 5 + lda
  clc
  ch_parallax_speed 5 + adc.x
  ch_offsets 5 + sta
  clc
  16 8 * adc.#
  ch_offsets 6 + sta


  checkers_wait_frame_delay jsr
  checkers_render_horz jsr

  ch_state_sub inc
  ch_state_sub lda
  1 and.#
  :281 bne
  @loop.20 jmp
l: :281
  ch_state_cnt inc
  ch_state_cnt lda
  312 2 u/ cmp.#
  :282 bcs
  @loop.20 jmp
l: :282

  rts



l: checkers_intro

  $20 lda.#
  0 ldx.#
l: :283
  ch_buf_normal sta.x
  ch_buf_invert sta.x
  inx
  40 cpx.#
  :283 bne

  0 ldx.#
l: :284
  txa
  asl.a
  asl.a
  ch_buf_time sta.x
  inx
  10 cpx.#
  :284 bne


l: @loop.21

  \ prepare buffers

\ .repeat 10,I (unrolled)
  ch_buf_time 0 + lda
  ch_buf_time 0 + inc
  sec
  10 4 * sbc.#
  :286 bmi
  16 cmp.#
  :285 bcc
  15 lda.#
l: :285
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 0 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 0 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 0 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 0 4 * - 1 + sta
l: :286
  ch_buf_time 1 + lda
  ch_buf_time 1 + inc
  sec
  10 4 * sbc.#
  :288 bmi
  16 cmp.#
  :287 bcc
  15 lda.#
l: :287
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 1 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 1 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 1 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 1 4 * - 1 + sta
l: :288
  ch_buf_time 2 + lda
  ch_buf_time 2 + inc
  sec
  10 4 * sbc.#
  :290 bmi
  16 cmp.#
  :289 bcc
  15 lda.#
l: :289
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 2 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 2 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 2 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 2 4 * - 1 + sta
l: :290
  ch_buf_time 3 + lda
  ch_buf_time 3 + inc
  sec
  10 4 * sbc.#
  :292 bmi
  16 cmp.#
  :291 bcc
  15 lda.#
l: :291
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 3 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 3 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 3 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 3 4 * - 1 + sta
l: :292
  ch_buf_time 4 + lda
  ch_buf_time 4 + inc
  sec
  10 4 * sbc.#
  :294 bmi
  16 cmp.#
  :293 bcc
  15 lda.#
l: :293
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 4 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 4 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 4 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 4 4 * - 1 + sta
l: :294
  ch_buf_time 5 + lda
  ch_buf_time 5 + inc
  sec
  10 4 * sbc.#
  :296 bmi
  16 cmp.#
  :295 bcc
  15 lda.#
l: :295
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 5 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 5 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 5 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 5 4 * - 1 + sta
l: :296
  ch_buf_time 6 + lda
  ch_buf_time 6 + inc
  sec
  10 4 * sbc.#
  :298 bmi
  16 cmp.#
  :297 bcc
  15 lda.#
l: :297
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 6 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 6 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 6 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 6 4 * - 1 + sta
l: :298
  ch_buf_time 7 + lda
  ch_buf_time 7 + inc
  sec
  10 4 * sbc.#
  :300 bmi
  16 cmp.#
  :299 bcc
  15 lda.#
l: :299
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 7 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 7 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 7 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 7 4 * - 1 + sta
l: :300
  ch_buf_time 8 + lda
  ch_buf_time 8 + inc
  sec
  10 4 * sbc.#
  :302 bmi
  16 cmp.#
  :301 bcc
  15 lda.#
l: :301
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 8 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 8 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 8 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 8 4 * - 1 + sta
l: :302
  ch_buf_time 9 + lda
  ch_buf_time 9 + inc
  sec
  10 4 * sbc.#
  :304 bmi
  16 cmp.#
  :303 bcc
  15 lda.#
l: :303
  asl.a
  asl.a
  tax
  checkers_fill_anim 0 + lda.x
  ch_buf_normal 9 4 * + 0 + sta
  checkers_fill_anim 1 + lda.x
  ch_buf_normal 9 4 * + 1 + sta
  checkers_fill_anim 2 + lda.x
  ch_buf_invert 38 + 9 4 * - 0 + sta
  checkers_fill_anim 3 + lda.x
  ch_buf_invert 38 + 9 4 * - 1 + sta
l: :304
\ .endrepeat

  wait_frame jsr
  wait_frame jsr

  \ display buffers

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

  0 ldx.#

l: @render_loop

  0 ldy.#
  txa
  2 and.#
  @render_normal bne
  @render_inv jmp

l: @render_normal

  :noname 40 0 do
  ch_buf_normal i + lda
  z_dst sta.ziy
  iny
  loop ; execute

  @render_next jmp

l: @render_inv

  :noname 40 0 do
  ch_buf_invert i + lda
  z_dst sta.ziy
  iny
  loop ; execute

l: @render_next

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :305 bcc
  z_dst lo 1 + inc.z
l: :305

  inx
  24 cpx.#
  :306 beq
  @render_loop jmp
l: :306

  ch_buf_time 9 + lda
  9 4 * 10 4 * + 16 + cmp.#
  @done.10 bcs
  @loop.21 jmp

l: @done.10

  rts



z_dst =: z_dst1
z_src =: z_dst2
z_len =: z_dst3
z_temp 2 + =: z_dst4
z_temp 4 + =: z_dst5
z_temp 6 + =: z_dst6

l: checkers_render_horz

  screen lo lda.#
  z_dst lo 0 + sta.z
  clc
  40 adc.#
  z_dst2 lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z
  0 adc.#
  z_dst2 lo 1 + sta.z

  0 lda.#
  z_loop lo sta.z

l: @loop.22

  z_loop lo ldx.z
  ch_offsets lda.x
  lsr.a
  lsr.a
  lsr.a
  31 and.#
  asl.a
  asl.a
  tax

  0 ldy.#

  :noname 10 0 do
  checkers_horz 0 + lda.x
  z_dst sta.ziy
  z_dst2 sta.ziy
  iny
  checkers_horz 1 + lda.x
  z_dst sta.ziy
  z_dst2 sta.ziy
  iny
  checkers_horz 2 + lda.x
  z_dst sta.ziy
  z_dst2 sta.ziy
  iny
  checkers_horz 3 + lda.x
  z_dst sta.ziy
  z_dst2 sta.ziy
  iny
  loop ; execute

  z_dst lo 0 + lda.z
  clc
  40 2 * adc.#
  z_dst lo 0 + sta.z
  :307 bcc
  z_dst lo 1 + inc.z
l: :307
  z_dst2 lo 0 + lda.z
  clc
  40 2 * adc.#
  z_dst2 lo 0 + sta.z
  :308 bcc
  z_dst2 lo 1 + inc.z
l: :308

  z_loop lo inc.z
  z_loop lo lda.z
  12 cmp.#
  :309 bcs
  @loop.22 jmp
l: :309

  rts



l: checkers_render_vert

  0 lda.#
  z_loop lo sta.z

l: @loop.23

  screen 0 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst1 lo 0 + sta.z
  screen 0 40 * + hi lda.#
  0 adc.#
  z_dst1 lo 1 + sta.z

  screen 4 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst2 lo 0 + sta.z
  screen 4 40 * + hi lda.#
  0 adc.#
  z_dst2 lo 1 + sta.z

  screen 8 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst3 lo 0 + sta.z
  screen 8 40 * + hi lda.#
  0 adc.#
  z_dst3 lo 1 + sta.z

  screen 12 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst4 lo 0 + sta.z
  screen 12 40 * + hi lda.#
  0 adc.#
  z_dst4 lo 1 + sta.z

  screen 16 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst5 lo 0 + sta.z
  screen 16 40 * + hi lda.#
  0 adc.#
  z_dst5 lo 1 + sta.z

  screen 20 40 * + lo lda.#
  clc
  z_loop lo adc.z
  z_dst6 lo 0 + sta.z
  screen 20 40 * + hi lda.#
  0 adc.#
  z_dst6 lo 1 + sta.z

  z_loop lo lda.z
  lsr.a
  tax
  ch_offsets lda.x
  lsr.a
  lsr.a
  lsr.a
  31 and.#
  tax

  checkers_vert 0 32 * + lda.x
  0 40 * ldy.#
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  iny
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  checkers_vert 1 32 * + lda.x
  1 40 * ldy.#
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  iny
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  checkers_vert 2 32 * + lda.x
  2 40 * ldy.#
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  iny
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  checkers_vert 3 32 * + lda.x
  3 40 * ldy.#
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy
  iny
  z_dst1 sta.ziy
  z_dst2 sta.ziy
  z_dst3 sta.ziy
  z_dst4 sta.ziy
  z_dst5 sta.ziy
  z_dst6 sta.ziy

  z_loop lo lda.z
  clc
  2 adc.#
  z_loop lo sta.z
  40 cmp.#
  :310 bcs
  @loop.23 jmp
l: :310

  rts



l: checkers_fill_anim

  $65 db $20 db $20 db $67 db
  $74 db $20 db $20 db $6a db
  $75 db $20 db $20 db $76 db
  $61 db $20 db $20 db $e1 db
  $f6 db $20 db $20 db $f5 db
  $ea db $20 db $20 db $f4 db
  $e7 db $20 db $20 db $e5 db
  $e0 db $20 db $20 db $e0 db
  $e0 db $65 db $67 db $e0 db
  $e0 db $74 db $6a db $e0 db
  $e0 db $75 db $76 db $e0 db
  $e0 db $61 db $e1 db $e0 db
  $e0 db $f6 db $f5 db $e0 db
  $e0 db $ea db $f4 db $e0 db
  $e0 db $e7 db $e5 db $e0 db
  $e0 db $e0 db $e0 db $e0 db

l: checkers_horz

  $e0 db $e0 db $20 db $20 db
  $e0 db $e7 db $20 db $67 db
  $e0 db $ea db $20 db $6a db
  $e0 db $f6 db $20 db $76 db
  $e0 db $61 db $20 db $e1 db
  $e0 db $75 db $20 db $f5 db
  $e0 db $74 db $20 db $f4 db
  $e0 db $65 db $20 db $e5 db
  $e0 db $20 db $20 db $e0 db
  $e7 db $20 db $67 db $e0 db
  $ea db $20 db $6a db $e0 db
  $f6 db $20 db $76 db $e0 db
  $61 db $20 db $e1 db $e0 db
  $75 db $20 db $f5 db $e0 db
  $74 db $20 db $f4 db $e0 db
  $65 db $20 db $e5 db $e0 db
  $20 db $20 db $e0 db $e0 db
  $20 db $67 db $e0 db $e7 db
  $20 db $6a db $e0 db $ea db
  $20 db $76 db $e0 db $f6 db
  $20 db $e1 db $e0 db $61 db
  $20 db $f5 db $e0 db $75 db
  $20 db $f4 db $e0 db $74 db
  $20 db $e5 db $e0 db $65 db
  $20 db $e0 db $e0 db $20 db
  $67 db $e0 db $e7 db $20 db
  $6a db $e0 db $ea db $20 db
  $76 db $e0 db $f6 db $20 db
  $e1 db $e0 db $61 db $20 db
  $f5 db $e0 db $75 db $20 db
  $f4 db $e0 db $74 db $20 db
  $e5 db $e0 db $65 db $20 db

l: checkers_vert

  $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e4 db $ef db $f9 db $e2 db $78 db $77 db $63 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $64 db $6f db $79 db $62 db $f8 db $f7 db $e3 db
  $e0 db $e4 db $ef db $f9 db $e2 db $78 db $77 db $63 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $64 db $6f db $79 db $62 db $f8 db
  $f7 db $e3 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $64 db $6f db $79 db $62 db $f8 db $f7 db $e3 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db
  $e0 db $e0 db $e0 db $e4 db $ef db $f9 db $e2 db $78 db $77 db $63 db
  $20 db $64 db $6f db $79 db $62 db $f8 db $f7 db $e3 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e0 db $e4 db $ef db $f9 db $e2 db $78 db
  $77 db $63 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

l: checkers_splash

  $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db
  $00 db $00 db $00 db $00 db $00 db $12 db $25 db $36 db $47 db $56 db $64 db $72 db $7d db $87 db $90 db $97 db
  $9c db $a0 db $a2 db $a2 db $a1 db $9e db $9a db $94 db $8d db $85 db $7b db $71 db $66 db $5a db $4e db $41 db
  $34 db $27 db $19 db $0c db $00 db $f4 db $e8 db $dd db $d2 db $c9 db $c0 db $b8 db $b1 db $ab db $a7 db $a3 db
  $a0 db $9f db $9e db $9f db $a1 db $a3 db $a6 db $ab db $af db $b5 db $bb db $c1 db $c8 db $cf db $d7 db $de db
  $e5 db $ec db $f3 db $fa db $00 db $05 db $0b db $10 db $15 db $18 db $1c db $1f db $21 db $22 db $23 db $23 db
  $23 db $23 db $21 db $20 db $1e db $1c db $19 db $17 db $14 db $11 db $0f db $0c db $09 db $07 db $05 db $03 db
  $02 db $01 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db
  $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db
  $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db

l: ch_parallax_speed

  7 4 * db 6 4 * db 5 4 * db 4 4 * db 3 4 * db 2 4 * db
  7 3 * db 6 3 * db 5 3 * db 4 3 * db 3 3 * db 2 3 * db
  7 2 * db 6 2 * db 5 2 * db 4 2 * db 3 2 * db 2 2 * db
  7 1 * db 6 1 * db 5 1 * db 4 1 * db 3 1 * db 2 1 * db

l: ch_buf_time 10 ds
l: ch_buf_normal 40 ds
l: ch_buf_invert 40 ds
l: ch_offsets 20 ds

l: ch_cnt 0 db
l: ch_off 0 db
l: ch_state_cnt 0 db
l: ch_state_sub 0 db
l: ch_delay_cnt 0 db
l: ch_speed 0 db
