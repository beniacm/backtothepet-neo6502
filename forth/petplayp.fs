\ petplayp.fs - from petplayp.s by tools/s2fs.py

forward pp_pm1 pp_pm2 petplay_charset pp_active petplay_stop pp_pitch pp_wave pp_set_wave
forward :74 pp_wait @read pp_music_ptr @frame @marker @done.2 pp_marker
forward :76 pp_table_ptr :77 pp_set_pitch :78 :79 :80 :81
forward :82

\ PETCB2 packed music data player (2-byte table, wave/pitch and 4-byte table, delay/wave/pitch)

0 =: pp_pm1
1 =: pp_pm2

\ Neo6502: the frame interrupt (neo.s) runs pp_update 60 times a second, and
\ the retro sound's pattern voice (RSD_ in neo.s) stands in for the VIA's
\ shift register, in both of the PET's ways of driving it.



petplay_zp use-seg

l: pp_irq_sr 1 ds
l: pp_irq_sr_copy 1 ds
l: pp_pcr_mask 1 ds
l: pp_src 2 ds
l: pp_isrc 2 ds
l: pp_tmp 2 ds



startup use-seg

\ -------------------------------------------------------------------------
\ initialize player and timer interrupt handler
\ -------------------------------------------------------------------------

l: petplay_init

  petplay_charset jsr

  0 lda.#
  pp_active sta

  1 lda.#  \ pattern voice
  rsd_mode sta
  pet_player sta  \ its timer interrupt took the PET's time

  $ff lda.#
  pp_irq_sr_copy lo sta.z

  petplay_stop jmp



l: petplay_charset

  $c0 ora.#
  pp_pcr_mask sta.z
  set_charset jmp  \ jsr:rts



l: petplay_get_pitch

  pp_pitch 0 + lda
  pp_pitch 1 + ldx
  rts



l: petplay_get_wave

  pp_wave lda
  rts



\ -------------------------------------------------------------------------
\ mute the sound and restore timer interrupt handler
\ -------------------------------------------------------------------------

l: petplay_done

  0 lda.#
  pp_active sta
  rsd_mode sta
  pet_player sta

  pp_set_wave jmp  \ jsr:rts



\ -------------------------------------------------------------------------
\ update sound state, to be called 60 times per second
\ -------------------------------------------------------------------------

l: pp_update

  pp_active lda
  :74 bne
  rts
l: :74

  pp_wait lda
  @read beq
  pp_wait dec
  @read beq
  rts

l: @read

  pp_music_ptr 0 + lda
  pp_isrc lo 0 + sta.z
  pp_music_ptr 1 + lda
  pp_isrc lo 1 + sta.z

  0 ldy.#
  pp_isrc lda.ziy
  $fe cmp.#
  @frame bcc
  @marker beq

l: @eof

  pp_active sty
  pp_wave sty
  @done.2 jmp

l: @marker

  pp_marker sta
  pp_music_ptr 0 + inc
  @read bne
  pp_music_ptr 1 + inc
  @read jmp

l: @frame

\ .if(PP_PM1)

  \ (not built) tax

  \ (not built) iny
  \ (not built) lda (PP_ISRC),y
  \ (not built) sta PP_WAIT
  \ (not built) dey				;Y=0

  \ (not built) txa

  \ (not built) sty <PP_ISRC+1
  \ (not built) asl a
  \ (not built) rol <PP_ISRC+1

  \ (not built) clc
  \ (not built) adc PP_TABLE_PTR+0
  \ (not built) sta <PP_ISRC+0
  \ (not built) lda <PP_ISRC+1
  \ (not built) adc PP_TABLE_PTR+1
  \ (not built) sta <PP_ISRC+1

  \ (not built) lda (PP_ISRC),y
  \ (not built) sta PP_PITCH+0
  \ (not built) iny
  \ (not built) lda (PP_ISRC),y
  \ (not built) and #$f0
  \ (not built) sta PP_WAVE
  \ (not built) lda (PP_ISRC),y
  \ (not built) and #$0f
  \ (not built) sta PP_PITCH+1

  \ (not built) lda PP_MUSIC_PTR+0
  \ (not built) clc
  \ (not built) adc #2
  \ (not built) sta PP_MUSIC_PTR+0
  \ (not built) bcc :+
  \ (not built) inc PP_MUSIC_PTR+1
\ (not built) :

\ .endif

\ .if(PP_PM2)

  pp_isrc lo 0 + sta.z
  pp_isrc lo 1 + sty.z
  asl.a
  pp_isrc lo 1 + rol.z
  clc
  pp_isrc lo 0 + adc.z
  :76 bcc
  pp_isrc lo 1 + inc.z
l: :76

  clc
  pp_table_ptr 0 + adc
  pp_isrc lo 0 + sta.z
  pp_isrc lo 1 + lda.z
  pp_table_ptr 1 + adc
  pp_isrc lo 1 + sta.z

  pp_isrc lda.ziy
  iny
  pp_wait sta
  pp_isrc lda.ziy
  iny
  tax
  $0f and.#
  pp_pitch 1 + sta
  txa
  $f0 and.#
  pp_wave sta
  pp_isrc lda.ziy
  pp_pitch 0 + sta

  pp_music_ptr 0 + inc
  :77 bne
  pp_music_ptr 1 + inc
l: :77

\ .endif

l: @done.2

  pp_wave lda
  pp_set_wave jsr
  pp_pitch 0 + ldx
  pp_pitch 1 + ldy
  pp_set_pitch jmp  \ jsr:rts



\ -------------------------------------------------------------------------
\ start playing a song, X:A is an absolute pointer to the music data
\ -------------------------------------------------------------------------

l: petplay_start

  pha
  petplay_stop jsr
  pla

  pp_src lo 0 + sta.z
  pp_src lo 1 + stx.z

  0 ldy.#
  clc
  pp_src adc.ziy
  pp_table_ptr 0 + sta
  iny
  txa
  pp_src adc.ziy
  pp_table_ptr 1 + sta

  pp_src lo 0 + lda.z
  clc
  2 adc.#
  :78 bcc
  pp_src lo 1 + inc.z
l: :78
  pp_music_ptr 0 + sta
  pp_src lo 1 + lda.z
  pp_music_ptr 1 + sta

  1 lda.#
  pp_active sta

  rts



\ -------------------------------------------------------------------------
\ stop playing a song
\ -------------------------------------------------------------------------

l: petplay_stop

  0 lda.#
  pp_active sta
  pp_wait sta
  pp_marker sta
  pp_wave sta
  pp_pitch 0 + sta
  pp_pitch 1 + sta

  pp_set_wave jmp  \ jsr:rts



l: pp_set_wave

  pp_irq_sr_copy lo cmp.z
  :79 beq
  pp_irq_sr_copy lo sta.z
  pp_irq_sr lo sta.z
  rsd_pattern sta
l: :79

  rts



\ Y:X 16-bit pitch, a VIA timer period. The PET shifted the pattern out at
\ T2's rate for pitches below $100, a bit every 2*(pitch+2) cycles, and from
\ T1's interrupt above, a bit every 2*(pitch+1) cycles: at 1MHz, microseconds.

l: pp_set_pitch

  pp_tmp lo 0 + stx.z
  pp_tmp lo 1 + sty.z
  2 lda.#  \ T2
  0 cpy.#
  :80 beq
  1 lda.#  \ T1
l: :80
  clc
  pp_tmp lo 0 + adc.z
  pp_tmp lo 0 + sta.z
  :81 bcc
  pp_tmp lo 1 + inc.z
l: :81
  pp_tmp lo 0 + asl.z
  pp_tmp lo 1 + rol.z

  pp_tmp lo 0 + lda.z
  rsd_ptime 0 + sta
  pp_tmp lo 1 + lda.z
  rsd_ptime 1 + sta

  rts



\ sets non-zero flag if marker has been triggered, the marker gets reset automatically

l: petplay_is_marker

  pp_marker lda
  :82 beq
  0 lda.#
  pp_marker sta
  1 lda.#
l: :82
  rts



l: pp_music_ptr 0 dw
l: pp_table_ptr 0 dw
l: pp_wait 0 db
l: pp_marker 0 db
l: pp_wave 0 db
l: pp_pitch 0 dw
l: pp_active 0 db
