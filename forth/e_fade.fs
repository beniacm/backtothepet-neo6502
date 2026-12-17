\ e_fade.fs - from e_fade.s by tools/s2fs.py

forward e_fade_init e_fade_frame :21 :20 :23 :22 :25 :24
forward :27 :26 :29 :28 :31 :30 :33 :32
forward :35 :34 :37 :36 :39 :38 :41 :40
forward :43 :42 :45 :44 :47 :46 :49 :48
forward :51 :50 :53 :52 :55 :54 :57 :56
forward :59 :58 :61 :60 :63 :62 :65 :64
forward :67 :66 :69 :68 :70

screen 256 - =: rand_table

l: e_fade

  e_fade_init jsr

  64 lda.#
  z_cnt lo sta.z

l: @fade

  wait_frame jsr
  e_fade_frame jsr
  z_cnt lo dec.z
  @fade bne

  rts



l: e_fade_init

  0 ldx.#

l: @fill

  rand8 jsr
  7 and.#
  4 adc.#
  rand_table sta.x
  inx
  @fill bne

  rts



l: e_fade_frame

  0 ldy.#

l: @loop

\ .repeat 25,I (unrolled)
  screen 0 40 * + ldx.y
  chr_to_density lda.x
  :21 beq
  rand_table sbc.y
  :20 bcs
  0 lda.#
l: :20
  tax
  density_to_chr lda.x
  screen 0 40 * + sta.y
l: :21
  screen 1 40 * + ldx.y
  chr_to_density lda.x
  :23 beq
  rand_table sbc.y
  :22 bcs
  0 lda.#
l: :22
  tax
  density_to_chr lda.x
  screen 1 40 * + sta.y
l: :23
  screen 2 40 * + ldx.y
  chr_to_density lda.x
  :25 beq
  rand_table sbc.y
  :24 bcs
  0 lda.#
l: :24
  tax
  density_to_chr lda.x
  screen 2 40 * + sta.y
l: :25
  screen 3 40 * + ldx.y
  chr_to_density lda.x
  :27 beq
  rand_table sbc.y
  :26 bcs
  0 lda.#
l: :26
  tax
  density_to_chr lda.x
  screen 3 40 * + sta.y
l: :27
  screen 4 40 * + ldx.y
  chr_to_density lda.x
  :29 beq
  rand_table sbc.y
  :28 bcs
  0 lda.#
l: :28
  tax
  density_to_chr lda.x
  screen 4 40 * + sta.y
l: :29
  screen 5 40 * + ldx.y
  chr_to_density lda.x
  :31 beq
  rand_table sbc.y
  :30 bcs
  0 lda.#
l: :30
  tax
  density_to_chr lda.x
  screen 5 40 * + sta.y
l: :31
  screen 6 40 * + ldx.y
  chr_to_density lda.x
  :33 beq
  rand_table sbc.y
  :32 bcs
  0 lda.#
l: :32
  tax
  density_to_chr lda.x
  screen 6 40 * + sta.y
l: :33
  screen 7 40 * + ldx.y
  chr_to_density lda.x
  :35 beq
  rand_table sbc.y
  :34 bcs
  0 lda.#
l: :34
  tax
  density_to_chr lda.x
  screen 7 40 * + sta.y
l: :35
  screen 8 40 * + ldx.y
  chr_to_density lda.x
  :37 beq
  rand_table sbc.y
  :36 bcs
  0 lda.#
l: :36
  tax
  density_to_chr lda.x
  screen 8 40 * + sta.y
l: :37
  screen 9 40 * + ldx.y
  chr_to_density lda.x
  :39 beq
  rand_table sbc.y
  :38 bcs
  0 lda.#
l: :38
  tax
  density_to_chr lda.x
  screen 9 40 * + sta.y
l: :39
  screen 10 40 * + ldx.y
  chr_to_density lda.x
  :41 beq
  rand_table sbc.y
  :40 bcs
  0 lda.#
l: :40
  tax
  density_to_chr lda.x
  screen 10 40 * + sta.y
l: :41
  screen 11 40 * + ldx.y
  chr_to_density lda.x
  :43 beq
  rand_table sbc.y
  :42 bcs
  0 lda.#
l: :42
  tax
  density_to_chr lda.x
  screen 11 40 * + sta.y
l: :43
  screen 12 40 * + ldx.y
  chr_to_density lda.x
  :45 beq
  rand_table sbc.y
  :44 bcs
  0 lda.#
l: :44
  tax
  density_to_chr lda.x
  screen 12 40 * + sta.y
l: :45
  screen 13 40 * + ldx.y
  chr_to_density lda.x
  :47 beq
  rand_table sbc.y
  :46 bcs
  0 lda.#
l: :46
  tax
  density_to_chr lda.x
  screen 13 40 * + sta.y
l: :47
  screen 14 40 * + ldx.y
  chr_to_density lda.x
  :49 beq
  rand_table sbc.y
  :48 bcs
  0 lda.#
l: :48
  tax
  density_to_chr lda.x
  screen 14 40 * + sta.y
l: :49
  screen 15 40 * + ldx.y
  chr_to_density lda.x
  :51 beq
  rand_table sbc.y
  :50 bcs
  0 lda.#
l: :50
  tax
  density_to_chr lda.x
  screen 15 40 * + sta.y
l: :51
  screen 16 40 * + ldx.y
  chr_to_density lda.x
  :53 beq
  rand_table sbc.y
  :52 bcs
  0 lda.#
l: :52
  tax
  density_to_chr lda.x
  screen 16 40 * + sta.y
l: :53
  screen 17 40 * + ldx.y
  chr_to_density lda.x
  :55 beq
  rand_table sbc.y
  :54 bcs
  0 lda.#
l: :54
  tax
  density_to_chr lda.x
  screen 17 40 * + sta.y
l: :55
  screen 18 40 * + ldx.y
  chr_to_density lda.x
  :57 beq
  rand_table sbc.y
  :56 bcs
  0 lda.#
l: :56
  tax
  density_to_chr lda.x
  screen 18 40 * + sta.y
l: :57
  screen 19 40 * + ldx.y
  chr_to_density lda.x
  :59 beq
  rand_table sbc.y
  :58 bcs
  0 lda.#
l: :58
  tax
  density_to_chr lda.x
  screen 19 40 * + sta.y
l: :59
  screen 20 40 * + ldx.y
  chr_to_density lda.x
  :61 beq
  rand_table sbc.y
  :60 bcs
  0 lda.#
l: :60
  tax
  density_to_chr lda.x
  screen 20 40 * + sta.y
l: :61
  screen 21 40 * + ldx.y
  chr_to_density lda.x
  :63 beq
  rand_table sbc.y
  :62 bcs
  0 lda.#
l: :62
  tax
  density_to_chr lda.x
  screen 21 40 * + sta.y
l: :63
  screen 22 40 * + ldx.y
  chr_to_density lda.x
  :65 beq
  rand_table sbc.y
  :64 bcs
  0 lda.#
l: :64
  tax
  density_to_chr lda.x
  screen 22 40 * + sta.y
l: :65
  screen 23 40 * + ldx.y
  chr_to_density lda.x
  :67 beq
  rand_table sbc.y
  :66 bcs
  0 lda.#
l: :66
  tax
  density_to_chr lda.x
  screen 23 40 * + sta.y
l: :67
  screen 24 40 * + ldx.y
  chr_to_density lda.x
  :69 beq
  rand_table sbc.y
  :68 bcs
  0 lda.#
l: :68
  tax
  density_to_chr lda.x
  screen 24 40 * + sta.y
l: :69
\ .endrepeat

  iny
  40 cpy.#
  :70 beq
  @loop jmp
l: :70

  rts
