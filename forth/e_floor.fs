\ e_floor.fs - from e_floor.s by tools/s2fs.py

forward floor_data fl_frame floor_top_flip :219 :220 :221 :222 :223
forward :224 @next.3 fl_done @clip @done.6 :225

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_floor

l: @scene_loop

  wait_frame jsr

  floor_data 10 72 * + lo lda.#
  z_src lo 0 + sta.z
  floor_data 10 72 * + hi lda.#
  z_src lo 1 + sta.z

l: @top_half

  screen lo lda.#
  z_dst lo 0 + sta.z
  screen hi lda.#
  z_dst lo 1 + sta.z

  11 lda.#
  z_cnt lo sta.z

l: @top_loop

  fl_frame ldy

  z_src lda.ziy
  tay
  floor_top_flip lda.y
  0 ldy.#

  :noname 40 0 do
  z_dst sta.ziy
  iny
  loop ; execute

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :219 bcc
  z_dst lo 1 + inc.z
l: :219

  z_src lo 0 + lda.z
  sec
  72 sbc.#
  z_src lo 0 + sta.z
  :220 bcs
  z_src lo 1 + dec.z
l: :220

  z_cnt lo dec.z
  :221 beq
  @top_loop jmp
l: :221

l: @bottom_half

  floor_data lo lda.#
  z_src lo 0 + sta.z
  floor_data hi lda.#
  z_src lo 1 + sta.z

  screen 14 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 14 40 * + hi lda.#
  z_dst lo 1 + sta.z

  11 lda.#
  z_cnt lo sta.z

l: @bottom_loop

  fl_frame ldy

  z_src lda.ziy

  0 ldy.#

  :noname 40 0 do
  z_dst sta.ziy
  iny
  loop ; execute

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :222 bcc
  z_dst lo 1 + inc.z
l: :222

  z_src lo 0 + lda.z
  clc
  72 adc.#
  z_src lo 0 + sta.z
  :223 bcc
  z_src lo 1 + inc.z
l: :223

  z_cnt lo dec.z
  :224 beq
  @bottom_loop jmp
l: :224



  fl_frame inc
  fl_frame lda
  40 cmp.#
  @next.3 bcc
  fl_done ldx
  @clip beq
  72 cmp.#
  @done.6 bcs
  @next.3 jmp

l: @clip

  32 lda.#
  fl_frame sta

l: @next.3

  check_marker jsr
  :225 beq
  fl_done sta
l: :225

  @scene_loop jmp

l: @done.6

  rts



\ 72x11, one frame is 1x11
\ frames 0..31 are intro
\ 32..39 are loop
\ 40..71 are outro

l: floor_data

  $63 db $45 db $44 db $43 db $40 db $46 db $52 db $64 db $63 db $45 db $44 db $43 db $40 db $46 db $52 db $64 db $63 db $45 db $44 db $43 db $40 db $46 db
  $52 db $64 db $63 db $45 db $44 db $43 db $40 db $46 db $52 db $64 db $63 db $45 db $44 db $43 db $40 db $46 db $52 db $64 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db $45 db $43 db $40 db $46 db $64 db $20 db $20 db $63 db $45 db $43 db $40 db $46 db $64 db
  $20 db $20 db $63 db $45 db $43 db $40 db $46 db $64 db $20 db $20 db $63 db $45 db $43 db $40 db $46 db $64 db $20 db $20 db $63 db $45 db $43 db $40 db
  $46 db $64 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db $44 db $40 db $52 db $64 db $20 db $20 db $20 db
  $63 db $44 db $40 db $52 db $64 db $20 db $20 db $20 db $63 db $44 db $40 db $52 db $64 db $20 db $20 db $20 db $63 db $44 db $40 db $52 db $64 db $20 db
  $20 db $20 db $63 db $44 db $40 db $52 db $64 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $44 db $40 db $52 db
  $20 db $20 db $20 db $20 db $20 db $44 db $40 db $52 db $20 db $20 db $20 db $20 db $20 db $44 db $40 db $52 db $20 db $20 db $20 db $20 db $20 db $44 db
  $40 db $52 db $20 db $20 db $20 db $20 db $20 db $44 db $40 db $52 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $45 db $43 db $52 db $20 db $20 db $20 db $20 db $20 db $45 db $43 db $52 db $20 db $20 db $20 db $20 db $20 db $45 db $43 db $52 db $20 db $20 db $20 db
  $20 db $20 db $45 db $43 db $52 db $20 db $20 db $20 db $20 db $20 db $45 db $43 db $52 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db
  $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db
  $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $46 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $52 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $52 db $20 db $20 db $20 db $20 db $20 db
  $20 db $45 db $52 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $52 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $52 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $43 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $43 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $43 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $43 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $43 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $45 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $45 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db $64 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db $64 db $20 db
  $20 db $20 db $20 db $20 db $20 db $63 db $64 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db $64 db $20 db $20 db $20 db $20 db $20 db $20 db $63 db
  $64 db $20 db $20 db $20 db $20 db $20 db

l: floor_top_flip

  $00 db $01 db $02 db $03 db $04 db $05 db $06 db $07 db $08 db $09 db $0a db $0b db $0c db $0d db $0e db $0f db
  $10 db $11 db $12 db $13 db $14 db $15 db $16 db $17 db $18 db $19 db $1a db $1b db $1c db $1d db $1e db $1f db
  $20 db $21 db $22 db $23 db $24 db $25 db $26 db $27 db $28 db $29 db $2a db $2b db $2c db $2d db $2e db $2f db
  $30 db $31 db $32 db $33 db $34 db $35 db $36 db $37 db $38 db $39 db $3a db $3b db $3c db $3d db $3e db $3f db
  $43 db $41 db $42 db $40 db $46 db $52 db $44 db $47 db $48 db $49 db $4a db $4b db $4c db $4d db $4e db $4f db
  $50 db $51 db $45 db $53 db $54 db $55 db $56 db $57 db $58 db $59 db $5a db $5b db $5c db $5d db $5e db $5f db
  $60 db $61 db $62 db $64 db $63 db $65 db $66 db $67 db $68 db $69 db $6a db $6b db $6c db $6d db $6e db $6f db
  $70 db $71 db $72 db $73 db $74 db $75 db $76 db $77 db $78 db $79 db $7a db $7b db $7c db $7d db $7e db $7f db

l: fl_frame
  0 db
l: fl_done
  0 db
