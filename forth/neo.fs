\ neo.fs - from neo.s by tools/s2fs.py

forward b2p_init b2p_done b2p_music wait_marker wait_music_stop petplay_done b2p_start b2p_key
forward b2p_unpacked irq_handler pet_mark pp_active :2 :3 @nott1 pp_pitch
forward pp_update comp_data music_data out_adr petplay_stop full_decomp petplay_start chrout
forward petplay_init neo_chrout @charset @done :5 set_charset :6 :7
forward @done' :12 pace_at :14

\ Neo6502 glue: what the PET's kernal, VIA and video gave the demo.
\
\ screen   the firmware's retro screen, PET text mode, reads SCREEN and CHARS
\ sound    the firmware's retro sound: a pattern voice (the VIA's shift
\ register) and a one bit stream (e_voice), see RSD_ below
\ 60Hz     the firmware's frame interrupt: the handler counts JIFFY and runs
\ the music player, as the PET's interrupt did
\ speed    the Neo's 6502 is several times faster. wait_frame first waits
\ until the PET would have finished the work done since the last
\ wait, counted in 6502 cycles by the firmware (a PET cycle took a
\ microsecond), plus what the PET's interrupts and unpacking took

$ff00 =: neo_cmd  \ API: group, function, error, parameters
$ff01 =: neo_fn
$ff04 =: neo_param
$fffe =: irq_vector

\ -------------------------------------------------------------------------
\ entry points for the orchestrator (b2p.fs), at the start of the base
\ -------------------------------------------------------------------------

  b2p_init jmp  \ $8400 screen, sound and frame interrupt on
  b2p_done jmp  \ $8403 and off again
  b2p_music jmp  \ $8406 unpack the music at MUSIC_LOAD and play it
  wait_marker jmp  \ $8409
  wait_music_stop jmp  \ $840c
  petplay_done jmp  \ $840f end of the music; the last scenes make their own sound
  b2p_start jmp  \ $8412 after the scroller: character set, seed, player
  b2p_key jmp  \ $8415 A = key pressed, or 0
  b2p_unpacked jmp  \ $8418 the PET took UNPACK16*16 cycles to unpack the next scene
l: unpack16 0 dw  \ $841b
l: frames' 0 dw  \ $841d frame interrupts since b2p_init (b2p-log)

\ -------------------------------------------------------------------------
\ registers the firmware reads
\ -------------------------------------------------------------------------

l: rsc_regs  \ retro screen
  1 db  \ +0 PET text
  screen dw  \ +1 screen
  chars' dw  \ +3 characters
  0 dw  \ +5 colour RAM, unused
  0 db  \ +7 border
  0 db 2 db 0 db 0 db  \ +8 paper black, +9 ink green
  1 db  \ +12 console writes here too (Tali, before the demo)
  2 db  \ +13 console ink

l: rsd_regs  \ retro sound
l: rsd_mode 0 db  \ +0 0 silent, 1 pattern, 2 stream
l: rsd_pattern 0 db  \ +1 the VIA shift register
l: rsd_ptime 0 dw  \ +2 pattern bit time, us
l: rsd_saddr 0 dw  \ +4 stream address
l: rsd_sleft 0 dw  \ +6 stream bytes left: 0 first, then the address
l: rsd_stime 0 dw  \ +8 stream bit time, us: the clock runs while non-zero
l: rsd_clock 0 dw  \ +10 counts stream bits
l: rsd_volume 64 db  \ +12

l: old_irq 0 dw

900 =: pet_irq_cycles  \ the PET's kernal interrupt (clock, keyboard), a frame: an estimate
l: pet_player 0 db  \ the player's timer interrupt is on (petplay_init .. petplay_done)

l: cyc 0 dd  \ 6502 cycles run, and
l: usec 0 dd  \ microseconds, from the firmware
l: cyc0 0 dd  \ the same at pet_mark
l: usec0 0 dd
l: stolen 0 dd  \ PET cycles that interrupts and unpacking took
l: stolen0 0 dd
l: busy 0 dd
l: tmp4 0 dd
l: irq_tmp 0 db  \ the interrupt's own

\ The player's T1 interrupt (pitches $100 and up) took 86 cycles every
\ 2*(pitch+1): what that comes to in a frame, by pitch/32

l: t1_load
  :noname 128 0 do
  i 8 < if
  0 dw
  else
  716681. i 32 * 17 + um/mod nip dw
  then
  loop ; execute

\ -------------------------------------------------------------------------
\ API call: A = group, X = function, parameters already in place
\ -------------------------------------------------------------------------

l: neo_api

  neo_fn stx
  neo_cmd sta
l: :1
  neo_cmd lda
  :1 bne
  rts

\ -------------------------------------------------------------------------

l: b2p_init

  sei

  rsc_regs lo lda.#  \ retro screen
  neo_param 0 + sta
  rsc_regs hi lda.#
  neo_param 1 + sta
  5 lda.#
  68 ldx.#
  neo_api jsr

  rsd_regs lo lda.#  \ retro sound
  neo_param 0 + sta
  rsd_regs hi lda.#
  neo_param 1 + sta
  8 lda.#
  9 ldx.#
  neo_api jsr

  irq_vector 0 + lda  \ frame interrupt
  old_irq 0 + sta
  irq_vector 1 + lda
  old_irq 1 + sta
  irq_handler lo lda.#
  irq_vector 0 + sta
  irq_handler hi lda.#
  irq_vector 1 + sta
  1 lda.#
  neo_param sta
  12 ldx.#
  neo_api jsr

  pet_mark jsr
  cli
  rts

\ -------------------------------------------------------------------------

l: b2p_done

  sei

  neo_param stz  \ frame interrupt off
  1 lda.#
  12 ldx.#
  neo_api jsr
  old_irq 0 + lda
  irq_vector 0 + sta
  old_irq 1 + lda
  irq_vector 1 + sta

  pp_active stz
  rsd_mode stz
  neo_param 0 + stz  \ sound off
  neo_param 1 + stz
  8 lda.#
  9 ldx.#
  neo_api jsr

  neo_param 0 + stz  \ screen off
  neo_param 1 + stz
  5 lda.#
  68 ldx.#
  neo_api jmp

\ -------------------------------------------------------------------------
\ the frame interrupt
\ -------------------------------------------------------------------------

l: irq_handler

  pha
  phx
  phy
  neo_cmd stz  \ acknowledge it
  jiffy inc.z
  frames' 0 + inc
  :2 bne
  frames' 1 + inc
l: :2

  clc  \ what the PET's interrupts took this frame
  stolen 0 + lda
  pet_irq_cycles lo adc.#
  stolen 0 + sta
  stolen 1 + lda
  pet_irq_cycles hi adc.#
  stolen 1 + sta
  :3 bcc
  stolen 2 + inc
  :3 bne
  stolen 3 + inc
l: :3
  pet_player lda
  @nott1 beq
  pp_pitch 1 + lda  \ T1 on: pitch/32 picks the load
  @nott1 beq
  asl.a
  asl.a
  asl.a
  irq_tmp sta
  pp_pitch 0 + lda
  lsr.a
  lsr.a
  lsr.a
  lsr.a
  lsr.a
  irq_tmp ora
  asl.a
  tay
  clc
  stolen 0 + lda
  t1_load adc.y
  stolen 0 + sta
  stolen 1 + lda
  t1_load 1 + adc.y
  stolen 1 + sta
  @nott1 bcc
  stolen 2 + inc
  @nott1 bne
  stolen 3 + inc
l: @nott1

  pp_update jsr
  ply
  plx
  pla
  rti

\ -------------------------------------------------------------------------

l: b2p_music

  music_load lo lda.#
  comp_data 0 + sta
  music_load hi lda.#
  comp_data 1 + sta

  music_data lo lda.#
  out_adr 0 + sta
  music_data hi lda.#
  out_adr 1 + sta

  petplay_stop jsr

  full_decomp jsr

  music_data lo lda.#
  music_data hi ldx.#
  petplay_start jmp  \ jsr:rts

\ -------------------------------------------------------------------------

l: b2p_start

  142 lda.#
  chrout jsr
  139 lda.#
  rand_seed_1 sta

  $0c lda.#  \ graphics character set
  petplay_init jmp  \ jsr:rts

\ -------------------------------------------------------------------------

l: b2p_key

  2 lda.#
  1 ldx.#
  neo_api jsr
  neo_param lda
  rts

\ -------------------------------------------------------------------------
\ the kernal's CHROUT, as far as the demo uses it
\ -------------------------------------------------------------------------

neo_chrout =: chrout

l: neo_chrout

  phx
  phy
  $93 cmp.#  \ clear screen
  @charset bne

  0 ldx.#
  $20 lda.#
l: :4
  screen $000 + sta.x
  screen $100 + sta.x
  screen $200 + sta.x
  screen $2e8 + sta.x
  inx
  :4 bne
  @done bra

l: @charset

  $0c ldx.#  \ 142: graphics set
  142 cmp.#
  :5 beq
  $00 ldx.#  \ 14: lower case
  14 cmp.#
  @done bne
l: :5
  txa
  set_charset jsr

l: @done

  ply
  plx
  rts

\ A = the PET's VIA PCR value: $0c graphics, otherwise lower case

l: set_charset

  $0e and.#
  $0c cmp.#
  :6 bne
  chars' hi lda.#
  :7 bra
l: :6
  chars' $400 + hi lda.#
l: :7
  rsc_regs 4 + sta
  rts

\ -------------------------------------------------------------------------
\ the PET's speed
\ -------------------------------------------------------------------------

\ CYC and USEC from the firmware. Keeps X and Y.

l: pet_read

  phx
  1 lda.#
  13 ldx.#
  neo_api jsr
  7 ldx.#
l: :8
  neo_param lda.x
  cyc sta.x
  dex
  :8 bpl
  plx
  rts

\ Now the PET would be waiting for something that happens in real time (a
\ frame, the music): work from here on is counted. Keeps A, X and Y.

l: pet_mark

  pha
  phx
  pet_read jsr
  7 ldx.#
l: :9
  cyc lda.x
  cyc0 sta.x
  dex
  :9 bpl
  php
  sei
  3 ldx.#
l: :10
  stolen lda.x
  stolen0 sta.x
  dex
  :10 bpl
  plp
  plx
  pla
  rts

\ Wait until the PET would have done the work since pet_mark: as many
\ microseconds as cycles were run, plus what interrupts and unpacking took on
\ the PET. Keeps X and Y.

l: pet_pace

  phx
  pet_read jsr
  sec
  :noname 4 0 do
  cyc i + lda
  cyc0 i + sbc
  busy i + sta
  loop ; execute
  php
  sei
  sec
  :noname 4 0 do
  stolen i + lda
  stolen0 i + sbc
  tmp4 i + sta
  loop ; execute
  plp
  clc
  :noname 4 0 do
  busy i + lda
  tmp4 i + adc
  busy i + sta
  loop ; execute
l: @wait
  sec  \ USEC - USEC0 >= BUSY?
  :noname 4 0 do
  usec i + lda
  usec0 i + sbc
  tmp4 i + sta
  loop ; execute
  sec
  :noname 4 0 do
  tmp4 i + lda
  busy i + sbc
  loop ; execute
  @done' bcs
  pet_read jsr
  @wait bra
l: @done'
  plx
  rts

\ The next scene took UNPACK16*16 cycles to unpack on the PET.

l: b2p_unpacked

  php
  sei
  unpack16 0 + lda
  tmp4 0 + sta
  unpack16 1 + lda
  tmp4 1 + sta
  tmp4 2 + stz
  4 ldx.#  \ *16
l: :11
  tmp4 0 + asl
  tmp4 1 + rol
  tmp4 2 + rol
  dex
  :11 bne
  clc
  stolen 0 + lda
  tmp4 0 + adc
  stolen 0 + sta
  stolen 1 + lda
  tmp4 1 + adc
  stolen 1 + sta
  stolen 2 + lda
  tmp4 2 + adc
  stolen 2 + sta
  :12 bcc
  stolen 3 + inc
l: :12
  plp
  rts

\ -------------------------------------------------------------------------
\ the stream clock, for keeping time finer than a frame
\ -------------------------------------------------------------------------

\ CLK = RSD_CLOCK, read so that a carry between the bytes is not missed

l: get_clock

  rsd_clock 1 + lda
  clk 1 + sta.z
  rsd_clock 0 + lda
  clk 0 + sta.z
  rsd_clock 1 + lda
  clk 1 + cmp.z
  get_clock bne
  rts

\ wait until the clock reaches PACE_AT, then move PACE_AT on by A ticks.
\ Keeps a loop to the PET's speed: PACE_AT goes up by exactly what each pass
\ took there, so the average is right however the passes vary.

l: pace

  pha
l: :13
  get_clock jsr
  sec
  clk 0 + lda.z
  pace_at 0 + sbc
  clk 1 + lda.z
  pace_at 1 + sbc
  :13 bmi
  pla
  clc
  pace_at 0 + adc
  pace_at 0 + sta
  :14 bcc
  pace_at 1 + inc
l: :14
  rts

\ start pacing from now

l: pace_start

  get_clock jsr
  clk 0 + lda.z
  pace_at 0 + sta
  clk 1 + lda.z
  pace_at 1 + sta
  rts

l: pace_at 0 dw

\ -------------------------------------------------------------------------

l: music_data

  \ .export music_data
  1470 ds
