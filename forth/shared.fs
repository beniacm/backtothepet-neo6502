\ shared.fs - from shared.s by tools/s2fs.py

forward @2 @3 @5 petplay_is_marker pp_active :18 :19

\ fill a chunk of RAM with a value
\ Z_DST=address, A=value, Y:X=length

l: fill_mem

  z_len lo stx.z
  z_len lo 1 + sty.z
  z_temp lo sta.z

  0 ldx.#

l: @1

  z_len lo 1 + lda.z
  @2 beq
  @3 jsr
  z_len lo 1 + dec.z
  z_dst lo 1 + inc.z
  @1 jmp

l: @2

  z_len lo ldx.z
  @5 beq

l: @3

  0 ldy.#
  z_temp lo lda.z

l: @4

  z_dst sta.ziy
  iny
  dex
  @4 bne

l: @5

  rts



l: clear_screen

  $93 lda.#
  chrout jmp



l: wait_frame

  pet_pace jsr  \ Neo6502: as late as the PET would be here
  jiffy lda.z
l: :15
  jiffy cmp.z
  :15 beq

  frame_cnt inc

  pet_mark jmp  \ jsr:rts



l: wait_frames

  wait_frame jsr
  dex
  wait_frames bne
  rts




\ check_marker:

  \ jmp GETIN		;jsr:rts

l: check_marker

  petplay_is_marker jmp  \ jsr:rts



l: wait_marker
l: :16
  check_marker jsr
  :16 beq
  pet_mark jmp  \ jsr:rts



l: wait_music_stop
l: :17
  pp_active lda
  :17 bne
  pet_mark jmp  \ jsr:rts



l: rand1

  rand_seed_1 lda
  asl.a
  :18 bcc
  $cf eor.#
l: :18
  rand_seed_1 sta
  rts

l: rand2

  rand_seed_2 lda
  asl.a
  :19 bcc
  $d7 eor.#
l: :19
  rand_seed_2 sta
  rts

l: rand8

  rand1 jsr
  rand2 jsr
  rand_seed_1 adc
  rts



l: scr40_table_l

  screen 0 40 * + 255 and db screen 1 40 * + 255 and db screen 2 40 * + 255 and db screen 3 40 * + 255 and db screen 4 40 * + 255 and db screen 5 40 * + 255 and db
  screen 6 40 * + 255 and db screen 7 40 * + 255 and db
  screen 8 40 * + 255 and db screen 9 40 * + 255 and db screen 10 40 * + 255 and db screen 11 40 * + 255 and db screen 12 40 * + 255 and db screen 13 40 * + 255 and db
  screen 14 40 * + 255 and db screen 15 40 * + 255 and db
  screen 16 40 * + 255 and db screen 17 40 * + 255 and db screen 18 40 * + 255 and db screen 19 40 * + 255 and db screen 20 40 * + 255 and db screen 21 40 * + 255 and db
  screen 22 40 * + 255 and db screen 23 40 * + 255 and db
  screen 24 40 * + 255 and db screen 25 40 * + 255 and db screen 26 40 * + 255 and db screen 27 40 * + 255 and db screen 28 40 * + 255 and db screen 29 40 * + 255 and db
  screen 30 40 * + 255 and db screen 31 40 * + 255 and db

l: scr40_table_h

  screen 0 40 * + 256 u/ db screen 1 40 * + 256 u/ db screen 2 40 * + 256 u/ db screen 3 40 * + 256 u/ db screen 4 40 * + 256 u/ db screen 5 40 * + 256 u/ db
  screen 6 40 * + 256 u/ db screen 7 40 * + 256 u/ db
  screen 8 40 * + 256 u/ db screen 9 40 * + 256 u/ db screen 10 40 * + 256 u/ db screen 11 40 * + 256 u/ db screen 12 40 * + 256 u/ db screen 13 40 * + 256 u/ db
  screen 14 40 * + 256 u/ db screen 15 40 * + 256 u/ db
  screen 16 40 * + 256 u/ db screen 17 40 * + 256 u/ db screen 18 40 * + 256 u/ db screen 19 40 * + 256 u/ db screen 20 40 * + 256 u/ db screen 21 40 * + 256 u/ db
  screen 22 40 * + 256 u/ db screen 23 40 * + 256 u/ db
  screen 24 40 * + 256 u/ db screen 25 40 * + 256 u/ db screen 26 40 * + 256 u/ db screen 27 40 * + 256 u/ db screen 28 40 * + 256 u/ db screen 29 40 * + 256 u/ db
  screen 30 40 * + 256 u/ db screen 31 40 * + 256 u/ db

\ index=pixel density (least to most), value=character
\ there are two characters with zero pixels, $20 and $60
\ the tables are set to have $20 as even more empty than $60

l: density_to_chr
  $20 db $60 db $3a db $2c db $27 db $3b db $2e db $55 db $21 db $4a db $49 db $2f db $2d db $22 db $1c db $70 db
  $4b db $29 db $28 db $6e db $6d db $67 db $65 db $64 db $63 db $5d db $59 db $54 db $52 db $4e db $4d db $48 db
  $47 db $46 db $45 db $44 db $43 db $42 db $40 db $7d db $2b db $72 db $6b db $3f db $1f db $1e db $14 db $09 db
  $73 db $71 db $3d db $19 db $0c db $0a db $5e db $37 db $31 db $1d db $1b db $03 db $25 db $18 db $16 db $0f db
  $7a db $5b db $50 db $4f db $4c db $34 db $0b db $06 db $7e db $7c db $7b db $77 db $74 db $6f db $6c db $6a db
  $68 db $5c db $57 db $56 db $3e db $3c db $15 db $11 db $33 db $26 db $24 db $10 db $07 db $58 db $39 db $36 db
  $35 db $32 db $1a db $13 db $0e db $08 db $04 db $01 db $2a db $38 db $17 db $12 db $0d db $05 db $00 db $30 db
  $23 db $02 db $79 db $78 db $76 db $75 db $5a db $e9 db $df db $d3 db $41 db $ff db $e6 db $e2 db $e1 db $d1 db
  $7f db $66 db $62 db $61 db $51 db $c1 db $53 db $69 db $5f db $da db $f9 db $f8 db $f6 db $f5 db $b0 db $a3 db
  $82 db $b8 db $97 db $92 db $8d db $85 db $80 db $aa db $d8 db $b9 db $b6 db $b5 db $b2 db $9a db $93 db $8e db
  $88 db $84 db $81 db $b3 db $a6 db $a4 db $90 db $87 db $fe db $fc db $fb db $f7 db $f4 db $ef db $ec db $ea db
  $e8 db $dc db $d7 db $d6 db $be db $bc db $95 db $91 db $fa db $db db $d0 db $cf db $cc db $b4 db $8b db $86 db
  $a5 db $98 db $96 db $8f db $de db $b7 db $b1 db $9d db $9b db $83 db $f3 db $f1 db $bd db $99 db $8c db $8a db
  $f2 db $eb db $bf db $9f db $9e db $94 db $89 db $fd db $ab db $ee db $ed db $e7 db $e5 db $e4 db $e3 db $dd db
  $d9 db $d4 db $d2 db $ce db $cd db $c8 db $c7 db $c6 db $c5 db $c4 db $c3 db $c2 db $c0 db $f0 db $cb db $a9 db
  $a8 db $ca db $c9 db $af db $ad db $a2 db $9c db $d5 db $a1 db $bb db $ae db $ac db $a7 db $ba db $e0 db $a0 db

\ index=chr code, value=pixel density

l: chr_to_density
  $6e db $67 db $71 db $3b db $66 db $6d db $47 db $5c db $65 db $2f db $35 db $46 db $34 db $6c db $64 db $3f db
  $5b db $57 db $6b db $63 db $2e db $56 db $3e db $6a db $3d db $33 db $62 db $3a db $0e db $39 db $2d db $2c db
  $00 db $08 db $0d db $70 db $5a db $3c db $59 db $04 db $12 db $11 db $68 db $28 db $03 db $0c db $06 db $0b db
  $6f db $38 db $61 db $58 db $45 db $60 db $5f db $37 db $69 db $5e db $02 db $05 db $55 db $32 db $54 db $2b db
  $26 db $7a db $25 db $24 db $23 db $22 db $21 db $20 db $1f db $0a db $09 db $10 db $44 db $1e db $1d db $43 db
  $42 db $84 db $1c db $86 db $1b db $07 db $53 db $52 db $5d db $1a db $76 db $41 db $51 db $19 db $36 db $88 db
  $01 db $83 db $82 db $18 db $17 db $16 db $81 db $15 db $50 db $87 db $4f db $2a db $4e db $14 db $13 db $4d db
  $0f db $31 db $29 db $30 db $4c db $75 db $74 db $4b db $73 db $72 db $40 db $4a db $49 db $27 db $48 db $80 db
  $96 db $a2 db $90 db $c9 db $a1 db $95 db $bf db $a7 db $a0 db $d6 db $cf db $be db $ce db $94 db $9f db $c3 db
  $a6 db $b7 db $93 db $9e db $d5 db $b6 db $c2 db $92 db $c1 db $cd db $9d db $c8 db $f6 db $c7 db $d4 db $d3 db
  $ff db $f8 db $f5 db $8f db $a5 db $c0 db $a4 db $fc db $f0 db $ef db $97 db $d8 db $fb db $f4 db $fa db $f3 db
  $8e db $c6 db $9c db $a3 db $bd db $9b db $9a db $c5 db $91 db $99 db $fd db $f9 db $b5 db $cc db $b4 db $d2 db
  $ec db $85 db $eb db $ea db $e9 db $e8 db $e7 db $e6 db $e5 db $f2 db $f1 db $ee db $bc db $e4 db $e3 db $bb db
  $ba db $7f db $e2 db $79 db $e1 db $f7 db $b3 db $b2 db $98 db $e0 db $89 db $b9 db $b1 db $df db $c4 db $78 db
  $fe db $7e db $7d db $de db $dd db $dc db $7c db $db db $b0 db $77 db $af db $d1 db $ae db $da db $d9 db $ad db
  $ed db $cb db $d0 db $ca db $ac db $8d db $8c db $ab db $8b db $8a db $b8 db $aa db $a9 db $d7 db $a8 db $7b db

  \ (fload e_fade.fs: done by the file that loads this one)
