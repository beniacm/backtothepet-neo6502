\ e_voice.fs - from e_voice.s by tools/s2fs.py

forward voice_screen @draw_char @draw_done :615 voice_tone :616 voice_stream_init voice_bit
forward voice_ptr voice_faceanim voice_prevface voice_text_ptr voice_scr_ptr voice_face' voice_face_anim @anim
forward @sound @mute @delchar @play @char @done.18 voice_text voice_data
forward voice_data_end @nodraw voice_face e_voice_play_block :617 :618

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

\ The speech as the PET's CB2 gave it out: e_voice's play loop sent the
\ inverse of each bit, except that bit 5's always came out low; up to the
\ stop byte, $a1. Loaded in both passes: its length is needed in pass 1.

$a1 =: voice_stop_byte

screen 5 40 * + 17 + =: v_face_pos
screen 24 40 * + 2 + =: v_text_pos

0 6 * =: vo_cdnstxz
1 6 * =: vo_ouwr
2 6 * =: vo_aei
3 6 * =: vo_bmp
4 6 * =: vo_idle
5 6 * =: vo_left
6 6 * =: vo_right
7 6 * =: vo_blink
8 6 * =: vo_zoom_5
9 6 * =: vo_zoom_4
10 6 * =: vo_zoom_3
11 6 * =: vo_zoom_2
12 6 * =: vo_zoom_1
13 =: vo_faces_all

$fa =: vf_sound
$fb =: vf_mute
$fc =: vf_delchar
$fd =: vf_char
$fe =: vf_play
$ff =: vf_end



l: e_voice

  voice_screen lo lda.#
  z_src lo 0 + sta.z
  voice_screen hi lda.#
  z_src lo 1 + sta.z

  wait_frame jsr

l: @draw_pic

  0 ldy.#
  z_src lda.ziy
  $fe cmp.#
  @draw_char bcc
  $ff cmp.#
  @draw_done beq

  z_src lo 0 + inc.z
  :615 bne
  z_src lo 1 + inc.z
l: :615

  wait_frame jsr

  rand8 jsr
  $f0 and.#
  rsd_pattern sta
  rand8 jsr
  z_dst lo 0 + eor.z
  $a0 and.#
  voice_tone jsr

  @draw_pic jmp

l: @draw_char

  z_dst lo 1 + sta.z
  iny
  z_src lda.ziy
  iny
  clc
  screen lo adc.#
  z_dst lo 0 + sta.z
  z_dst lo 1 + lda.z
  screen hi adc.#
  z_dst lo 1 + sta.z

  z_src lda.ziy
  0 ldy.#
  z_dst sta.ziy

  z_src lo 0 + lda.z
  clc
  3 adc.#
  z_src lo 0 + sta.z
  :616 bcc
  z_src lo 1 + inc.z
l: :616
  @draw_pic jmp

l: @draw_done

  voice_stream_init jsr

  0 lda.#
  voice_bit sta
  voice_ptr 0 + sta
  voice_ptr 1 + sta
  voice_faceanim sta
  voice_prevface sta
  voice_text_ptr sta
  voice_scr_ptr sta
  vo_idle lda.#
  voice_face' sta

  sei

l: @loop.42

  voice_faceanim ldx
  voice_faceanim inc
  voice_face_anim lda.x
  vf_sound cmp.#
  @anim bcc
  @sound beq
  vf_mute cmp.#
  @mute beq
  vf_delchar cmp.#
  @delchar beq
  vf_play cmp.#
  @play beq
  vf_end cmp.#
  @char bne
  @done.18 jmp

l: @sound

  voice_face' lda
  $0f and.#
  rsd_pattern sta
  voice_face' lda
  lsr.a
  lsr.a
  16 adc.#
  voice_tone jsr

  @loop.42 jmp

l: @mute

  0 lda.#  \ the shift register off: the stream is heard
  rsd_pattern sta
  2 lda.#
  rsd_mode sta

  @loop.42 jmp

l: @delchar

  voice_scr_ptr dec
  voice_scr_ptr ldx
  $20 lda.#
  v_text_pos sta.x

  @loop.42 jmp

l: @char

  voice_text_ptr ldx
  voice_text_ptr inc
  voice_scr_ptr ldy
  voice_scr_ptr inc
  voice_text lda.x
  $20 cmp.#
  @char beq
  v_text_pos sta.y

  @loop.42 jmp

l: @play

  rsd_sleft 0 + stz  \ the firmware plays it, a bit every 159us
  rsd_sleft 1 + stz
  voice_data lo lda.#
  rsd_saddr 0 + sta
  voice_data hi lda.#
  rsd_saddr 1 + sta
  voice_data_end voice_data - lo lda.#
  rsd_sleft 0 + sta
  voice_data_end voice_data - hi lda.#
  rsd_sleft 1 + sta

  @loop.42 jmp

l: @anim

  voice_face' sta
  voice_face' ldx
  voice_prevface cpx
  @nodraw beq

  voice_prevface stx

  0 ldy.#

l: @drawloop

  :noname 8 0 do
  voice_face i vo_faces_all 6 * * + lda.x
  v_face_pos i 40 * + sta.y
  loop ; execute

  inx
  iny
  6 cpy.#
  @drawloop bne

l: @nodraw

  0 ldx.#
  e_voice_play_block jsr
  e_voice_play_block jsr
  32 ldx.#
  e_voice_play_block jsr

  @loop.42 jmp

l: @done.18

  pet_mark jsr  \ Neo6502: the speech kept real time
  cli

  e_fade jsr

  rts



\ Neo6502: the PET played the speech here, a bit every 159 cycles, from
\ the PCR's CB2 bit. The firmware's stream plays it now (the data is turned
\ into what CB2 gave out, see the Makefile), and this only waits while it
\ plays X bits (0 = 256), keeping the face in time with it.

l: e_voice_play_block

  txa
  clc
  pace_at 0 + adc
  pace_at 0 + sta
  :617 bcc
  pace_at 1 + inc
l: :617
  0 cpx.#
  :618 bne
  pace_at 1 + inc
l: :618
  0 lda.#
  pace jmp  \ jsr:rts



\ A = the VIA's T2: the pattern shifted out a bit every 2*(T2+2) us

l: voice_tone

  clc
  2 adc.#
  clk lo 0 + sta.z
  0 lda.#
  rol.a
  clk lo 1 + sta.z
  clk lo 0 + asl.z
  clk lo 1 + rol.z
  clk lo 0 + lda.z
  rsd_ptime 0 + sta
  clk lo 1 + lda.z
  rsd_ptime 1 + sta
  1 lda.#
  rsd_mode sta
  rts



l: voice_stream_init

  rsd_sleft 0 + stz
  rsd_sleft 1 + stz
  159 lo lda.#
  rsd_stime 0 + sta
  159 hi lda.#
  rsd_stime 1 + sta
  0 lda.#
  rsd_pattern sta
  2 lda.#
  rsd_mode sta
  pace_start jmp  \ jsr:rts



l: voice_data

  :noname  s" voice.bin"
    there @ >load file-load s" incbin: no voice.bin" asm-error
    0 begin there @ >load over + c@ $a1 <> while 1+ repeat   ( length )
    there @ >load dup 2 pick + swap ?do  i c@ invert $df and i c!  loop
    there +! ; execute

l: voice_data_end

l: voice_screen

  s" petface.bin" incbin

l: voice_face

  $20 db $20 db $20 db $20 db $20 db $20 db $62 db $62 db $20 db $20 db $62 db $62 db $20 db $20 db $20 db $20 db $20 db $20 db $6c db $62 db $7b db $6c db
  $62 db $7b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $e2 db $e2 db $20 db $20 db $e2 db $e2 db $20 db $20 db $20 db $20 db $20 db $20 db $62 db $62 db $20 db $20 db $62 db $62 db $20 db $20 db $20 db $20 db
  $20 db $20 db $e2 db $e2 db $20 db $20 db $e2 db $e2 db $e2 db $e2 db $20 db $20 db $e2 db $e2 db $e2 db $e2 db $20 db $20 db $e2 db $e2 db $62 db $62 db
  $20 db $20 db $62 db $62 db $6c db $62 db $7b db $6c db $62 db $7b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $a0 db $20 db $20 db $a0 db $20 db $20 db $a0 db $20 db $20 db $a0 db $20 db $20 db $62 db $20 db $20 db $62 db $20 db $20 db $62 db $20 db $20 db
  $62 db $20 db $20 db $a0 db $20 db $20 db $a0 db $20 db $e1 db $61 db $20 db $e1 db $61 db $20 db $20 db $e1 db $61 db $20 db $e1 db $61 db $20 db $62 db
  $7b db $6c db $62 db $20 db $20 db $6c db $7b db $6c db $7b db $20 db $20 db $7c db $7e db $7c db $7e db $20 db $20 db $20 db $7c db $7e db $20 db $20 db
  $20 db $20 db $6c db $7b db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $e2 db $20 db $20 db $e2 db $20 db $20 db $e2 db $20 db $20 db
  $e2 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $7c db $7e db $7c db $7e db $20 db $20 db $20 db $61 db $e1 db $20 db $20 db $20 db $20 db $e1 db $61 db $20 db $20 db
  $20 db $20 db $e1 db $61 db $20 db $20 db $20 db $20 db $e1 db $61 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $6c db $7b db $20 db $20 db
  $20 db $20 db $7c db $7e db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $62 db $62 db $20 db $20 db $20 db $20 db $62 db $62 db $20 db $20 db $20 db $62 db $62 db $62 db $62 db $20 db $20 db $62 db $62 db $62 db
  $62 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $62 db $62 db $20 db $20 db $20 db $20 db $7c db $7e db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $e2 db $62 db $62 db $e2 db $20 db $20 db $20 db $61 db $e1 db $20 db $20 db $20 db $fc db $62 db $62 db $fe db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $a0 db $a0 db $20 db $20 db $20 db $20 db $a0 db $a0 db $20 db $20 db $20 db $20 db $a0 db $a0 db $20 db $20 db $20 db $20 db
  $a0 db $a0 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $e2 db $e2 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db


l: voice_text

  $0f db $0e db $0c db $19 db $20 db $03 db $0f db $0d db $0d db $0f db $04 db $0f db $12 db $05 db $20 db $10 db $05 db $14 db $20 db $0d db $01 db $0b db
  $05 db $13 db $20 db $09 db $14 db $20 db $10 db $01 db $13 db $13 db $01 db $02 db $0c db $05 db
  $10 db $0f db $13 db $13 db $09 db $02 db $0c db $05 db  \ possible

l: voice_face_anim

  vf_sound db vo_zoom_1 db
  vf_sound db vo_zoom_2 db
  vf_sound db vo_zoom_3 db
  vf_sound db vo_zoom_4 db
  vf_sound db vo_zoom_5 db
  vf_mute db
  vo_idle db vo_idle db vo_idle db vo_idle db
  vo_blink db
  vo_idle db vo_idle db vo_idle db vo_idle db
  vo_left db vo_left db vo_left db vo_left db
  vo_idle db vo_idle db vo_idle db vo_idle db
  vo_blink db
  vo_idle db vo_idle db vo_idle db vo_idle db
  vo_right db vo_right db vo_right db vo_right db
  vo_idle db vo_idle db vo_idle db vo_idle db
  vf_play db
  vf_char db vo_ouwr db  \ o
  vf_char db vo_cdnstxz db  \ n
  vf_char db vf_char db vo_cdnstxz db  \ ly
  vo_aei db  \
  vo_idle db
  vf_char db vf_char db vo_cdnstxz db  \ co
  vo_ouwr db  \
  vf_char db vo_bmp db  \ m
  vf_char db vf_char db vo_bmp db  \ mo
  vo_ouwr db  \
  vf_char db vf_char db vo_cdnstxz db  \ do
  vo_ouwr db  \
  vf_char db vf_char db vo_ouwr db  \ re
  vo_ouwr db  \
  vo_idle db
  vf_char db vf_char db vo_bmp db  \ pe
  vo_aei db vo_aei db  \
  vf_char db vo_cdnstxz db  \ t
  vo_idle db
  vf_char db vf_char db vo_bmp db  \ ma
  vo_aei db  \
  vf_char db vo_aei db  \ k
  vf_char db vf_char db vo_cdnstxz db  \ es
  vo_cdnstxz db  \
  vo_idle db
  vf_char db vf_char db vo_aei db  \ it
  vo_cdnstxz db  \
  vo_idle db
  vf_char db vf_char db vo_bmp db  \ po
  vo_aei db  \
  vf_char db vo_cdnstxz db  \ s
  vf_char db vf_char db vo_cdnstxz db  \ si
  vo_aei db  \
  vf_char db vo_bmp db  \ b
  vf_char db vf_char db vo_cdnstxz db  \ le
  vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db
  vo_blink db
  vf_delchar db vf_delchar db vo_idle db vf_delchar db vf_delchar db vo_idle db vf_delchar db vf_delchar db vo_idle db vf_delchar db vf_delchar db vo_idle db
  vo_blink db
  vo_idle db vf_char db vf_char db vo_idle db vf_char db vf_char db vo_idle db vf_char db vf_char db vo_idle db vf_char db vf_char db vo_idle db
  vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db
  vo_blink db
  vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db
  vo_blink db
  vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db vo_idle db
  vf_end db

l: voice_ptr 0 dw
l: voice_bit 0 db
l: voice_cnt 0 db
l: voice_text_ptr 0 db
l: voice_scr_ptr 0 db
l: voice_face' 0 db
l: voice_prevface 0 db
l: voice_faceanim 0 db
