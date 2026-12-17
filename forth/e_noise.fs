\ e_noise.fs - from e_noise.s by tools/s2fs.py

forward noise_ptr noise_step noise_snd_ptr noise_frame :619 noise_buf noise_sound_mask noise_pic
forward noise_tiles :620 :621

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

30 =: noise_frames_per_step

l: e_noise

  0 lda.#
  rsd_pattern sta
  1 lda.#  \ pattern voice: shift register at T2 = 5,
  rsd_mode sta  \ 2*(5+2) us a bit
  14 lda.#
  rsd_ptime 0 + sta
  rsd_ptime 1 + stz
  10 lda.#  \ the stream clock paces the loop, 10us a tick
  rsd_stime 0 + sta
  rsd_stime 1 + stz
  pace_start jsr

  128 lda.#
  noise_ptr sta
  0 lda.#
  noise_step sta
  noise_snd_ptr sta

  sei

l: @scene_loop.3

  0 lda.#
  noise_frame sta

l: @frame_loop

  b2p_key jsr  \ Neo6502: a key ends it
  :619 beq
  rts
l: :619
  101 lda.#  \ the PET took 1008 cycles to fill
  pace jsr

  noise_ptr ldx
  12 ldy.#

l: @fill.3

  rand8 jsr
  15 and.#
  noise_step adc
  noise_buf sta.x
  inx
  dey
  @fill.3 bne

  noise_ptr stx

  \ jsr wait_frame

  rand8 jsr
  z_temp lo sta.z

  0 ldy.#

l: @show'

  :noname 5 0 do

  31 lda.#  \ and 311 to draw eight tiles
  pace jsr
  noise_snd_ptr lda
  15 and.#
  tax
  rand8 jsr
  z_temp lo eor.z
  noise_step eor
  noise_sound_mask and.x
  rsd_pattern sta
  clc

  8 0 do
  z_temp lo ldx.z
  z_temp lo inc.z
  noise_buf lda.x
  noise_pic j 8 * i + 25 * + adc.y
  tax
  noise_tiles lda.x
  screen j 8 * i + 25 * + sta.y
  loop

  loop ; execute

  iny
  25 cpy.#
  :620 beq
  @show' jmp
l: :620


  noise_frame inc
  noise_frame lda
  noise_frames_per_step cmp.#
  :621 bcs
  @frame_loop jmp
l: :621

  noise_step lda
  clc
  16 adc.#
  noise_step sta
  noise_snd_ptr inc

  @scene_loop.3 jmp


l: noise_pic

  s" noise_pic.bin" incbin

l: noise_tiles

  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $20 db $61 db $e1 db $62 db $e2 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $ec db $fb db $fc db $fe db $e0 db
  $20 db $61 db $e1 db $62 db $e2 db $e0 db $e0 db $61 db $e1 db $62 db $e2 db $ec db $fb db $fc db $fe db $e0 db
  $ec db $fb db $fc db $fe db $e0 db $ec db $fb db $fc db $fe db $e0 db $ec db $fb db $fc db $fe db $e0 db $e0 db
  $20 db $61 db $e1 db $62 db $e2 db $e0 db $e0 db $61 db $e1 db $62 db $e2 db $ec db $fb db $fc db $fe db $e0 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $ec db $fb db $fc db $fe db $e0 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $20 db $61 db $e1 db $62 db $e2 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $20 db $61 db $e1 db $62 db $e2 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $61 db $e1 db $62 db $e2 db $20 db $61 db $e1 db $62 db $e2 db
  $20 db $6c db $7b db $7c db $7e db $7f db $ff db $20 db $20 db $20 db $6c db $7b db $7c db $7e db $7f db $ff db

l: noise_sound_mask

  %00000001 db
  %00010001 db
  %01001001 db
  %01010101 db
  %01110101 db
  %01110111 db
  %01111101 db
  %11110101 db
  %11110101 db
  %01111101 db
  %01110111 db
  %01110101 db
  %01010101 db
  %01001001 db
  %00010001 db
  %00000001 db



l: noise_buf 256 ds
l: noise_ptr 0 db
l: noise_step 0 db
l: noise_frame 0 db
l: noise_snd_ptr 0 db
