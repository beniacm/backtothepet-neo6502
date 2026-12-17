\ e_scroll.fs - from e_scroll.s by tools/s2fs.py

forward :83 :85 :86 :87 :88

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_scroll

  0 ldx.#

l: @loop'

  1 ldy.#
  5 cpx.#
  :83 bcs
  8 ldy.#
l: :83

l: :84
  wait_frame jsr
  dey
  :84 bne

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

l: @scroll1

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
  :85 bcc
  z_src lo 1 + inc.z
l: :85

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :86 bcc
  z_dst lo 1 + inc.z
l: :86

  dex
  :87 beq
  @scroll1 jmp
l: :87

  0 ldy.#
  $20 lda.#

l: @clear

  screen 24 40 * + sta.y
  iny
  40 cpy.#
  @clear bne

  pla
  tax
  inx
  25 cpx.#
  :88 beq
  @loop' jmp
l: :88

  rts
