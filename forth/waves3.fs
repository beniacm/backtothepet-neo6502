\ waves3.fs - part 3 of 3 of waves.s
l: w_col_routine_235
 $f9 lda.#
 screen 23 40 * + sta.x
 $20 lda.#
 screen 24 40 * + sta.x
 rts

l: w_col_routine_236
 $e2 lda.#
 screen 23 40 * + sta.x
 $20 lda.#
 screen 24 40 * + sta.x
 rts

l: w_col_routine_237
 $78 lda.#
 screen 23 40 * + sta.x
 $20 lda.#
 screen 24 40 * + sta.x
 rts

l: w_col_routine_238
 $77 lda.#
 screen 23 40 * + sta.x
 $20 lda.#
 screen 24 40 * + sta.x
 rts

l: w_col_routine_239
 $63 lda.#
 screen 23 40 * + sta.x
 $20 lda.#
 screen 24 40 * + sta.x
 rts


l: w_sintable
 $15 db $15 db $16 db $16 db $16 db $17 db $17 db $18 db $18 db $19 db $19 db $1a db $1a db $1b db $1b db $1c db
 $1c db $1d db $1d db $1d db $1e db $1e db $1f db $1f db $1f db $20 db $20 db $21 db $21 db $21 db $22 db $22 db
 $22 db $23 db $23 db $23 db $24 db $24 db $24 db $24 db $25 db $25 db $25 db $25 db $26 db $26 db $26 db $26 db
 $26 db $26 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db
 $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $27 db $26 db $26 db $26 db $26 db $26 db
 $25 db $25 db $25 db $25 db $25 db $24 db $24 db $24 db $23 db $23 db $23 db $23 db $22 db $22 db $22 db $21 db
 $21 db $20 db $20 db $20 db $1f db $1f db $1f db $1e db $1e db $1d db $1d db $1c db $1c db $1c db $1b db $1b db
 $1a db $1a db $19 db $19 db $18 db $18 db $17 db $17 db $16 db $16 db $15 db $15 db $14 db $14 db $14 db $14 db
 $13 db $13 db $12 db $12 db $12 db $11 db $11 db $10 db $10 db $0f db $0f db $0e db $0e db $0d db $0d db $0c db
 $0c db $0b db $0b db $0b db $0a db $0a db $09 db $09 db $09 db $08 db $08 db $07 db $07 db $07 db $06 db $06 db
 $06 db $05 db $05 db $05 db $04 db $04 db $04 db $04 db $03 db $03 db $03 db $03 db $02 db $02 db $02 db $02 db
 $02 db $02 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db
 $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $01 db $02 db $02 db $02 db $02 db $02 db
 $03 db $03 db $03 db $03 db $03 db $04 db $04 db $04 db $05 db $05 db $05 db $05 db $06 db $06 db $06 db $07 db
 $07 db $08 db $08 db $08 db $09 db $09 db $09 db $0a db $0a db $0b db $0b db $0c db $0c db $0c db $0d db $0d db
 $0e db $0e db $0f db $0f db $10 db $10 db $11 db $11 db $12 db $12 db $13 db $13 db $14 db $14 db $14 db $14 db
l: w_multable
 $17 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db
 $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db
 $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $16 db $17 db $17 db $17 db $17 db $17 db $17 db $17 db
 $17 db $17 db $17 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db
 $18 db $18 db $18 db $18 db $18 db $18 db $19 db $19 db $19 db $19 db $19 db $19 db $19 db $19 db $19 db $19 db
 $15 db $16 db $16 db $16 db $16 db $16 db $16 db $17 db $17 db $17 db $17 db $17 db $17 db $17 db $18 db $18 db
 $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $19 db $19 db $19 db $19 db $19 db
 $19 db $19 db $1a db $1a db $1a db $1a db $1a db $1a db $14 db $15 db $15 db $15 db $15 db $15 db $16 db $16 db
 $16 db $16 db $16 db $17 db $17 db $17 db $17 db $17 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db $18 db
 $18 db $19 db $19 db $19 db $19 db $19 db $1a db $1a db $1a db $1a db $1a db $1b db $1b db $1b db $1b db $1b db
 $12 db $13 db $13 db $13 db $13 db $14 db $14 db $14 db $14 db $15 db $15 db $15 db $15 db $16 db $16 db $16 db
 $16 db $17 db $17 db $17 db $17 db $17 db $17 db $17 db $18 db $18 db $18 db $18 db $19 db $19 db $19 db $19 db
 $1a db $1a db $1a db $1a db $1b db $1b db $1b db $1b db $11 db $12 db $12 db $12 db $13 db $13 db $13 db $14 db
 $14 db $14 db $14 db $15 db $15 db $15 db $16 db $16 db $16 db $17 db $17 db $17 db $17 db $17 db $17 db $17 db
 $18 db $18 db $18 db $19 db $19 db $19 db $1a db $1a db $1a db $1a db $1b db $1b db $1b db $1c db $1c db $1c db
 $10 db $11 db $11 db $12 db $12 db $12 db $13 db $13 db $13 db $14 db $14 db $14 db $15 db $15 db $15 db $16 db
 $16 db $16 db $17 db $17 db $17 db $17 db $17 db $18 db $18 db $18 db $19 db $19 db $19 db $1a db $1a db $1a db
 $1b db $1b db $1b db $1c db $1c db $1c db $1d db $1d db $0f db $10 db $10 db $11 db $11 db $11 db $12 db $12 db
 $13 db $13 db $13 db $14 db $14 db $15 db $15 db $15 db $16 db $16 db $17 db $17 db $17 db $17 db $17 db $18 db
 $18 db $19 db $19 db $19 db $1a db $1a db $1b db $1b db $1b db $1c db $1c db $1d db $1d db $1d db $1e db $1e db
 $0e db $0f db $0f db $10 db $10 db $11 db $11 db $12 db $12 db $13 db $13 db $13 db $14 db $14 db $15 db $15 db
 $16 db $16 db $17 db $17 db $17 db $17 db $17 db $18 db $18 db $19 db $19 db $1a db $1a db $1b db $1b db $1b db
 $1c db $1c db $1d db $1d db $1e db $1e db $1f db $1f db $0c db $0d db $0d db $0e db $0e db $0f db $0f db $10 db
 $10 db $11 db $11 db $12 db $12 db $13 db $13 db $14 db $14 db $15 db $15 db $16 db $16 db $16 db $17 db $17 db
 $18 db $18 db $19 db $19 db $1a db $1a db $1b db $1b db $1c db $1c db $1d db $1d db $1e db $1e db $1f db $1f db
 $0b db $0c db $0d db $0d db $0e db $0e db $0f db $0f db $10 db $10 db $11 db $12 db $12 db $13 db $13 db $14 db
 $14 db $15 db $15 db $16 db $16 db $16 db $17 db $17 db $18 db $18 db $19 db $19 db $1a db $1a db $1b db $1c db
 $1c db $1d db $1d db $1e db $1e db $1f db $1f db $20 db $0a db $0b db $0c db $0c db $0d db $0d db $0e db $0f db
 $0f db $10 db $10 db $11 db $12 db $12 db $13 db $13 db $14 db $15 db $15 db $16 db $16 db $16 db $17 db $17 db
 $18 db $19 db $19 db $1a db $1a db $1b db $1c db $1c db $1d db $1d db $1e db $1f db $1f db $20 db $20 db $21 db
 $09 db $0a db $0b db $0b db $0c db $0d db $0d db $0e db $0f db $0f db $10 db $11 db $11 db $12 db $13 db $13 db
 $14 db $15 db $15 db $16 db $16 db $16 db $17 db $17 db $18 db $19 db $19 db $1a db $1b db $1b db $1c db $1d db
 $1d db $1e db $1f db $1f db $20 db $21 db $21 db $22 db $08 db $09 db $0a db $0b db $0b db $0c db $0d db $0d db
 $0e db $0f db $0f db $10 db $11 db $12 db $12 db $13 db $14 db $14 db $15 db $16 db $16 db $16 db $17 db $18 db
 $18 db $19 db $1a db $1a db $1b db $1c db $1d db $1d db $1e db $1f db $1f db $20 db $21 db $21 db $22 db $23 db
 $06 db $07 db $08 db $09 db $09 db $0a db $0b db $0c db $0c db $0d db $0e db $0f db $0f db $10 db $11 db $12 db
 $12 db $13 db $14 db $15 db $15 db $15 db $16 db $17 db $18 db $18 db $19 db $1a db $1b db $1b db $1c db $1d db
 $1e db $1e db $1f db $20 db $21 db $21 db $22 db $23 db $05 db $06 db $07 db $08 db $09 db $09 db $0a db $0b db
 $0c db $0d db $0d db $0e db $0f db $10 db $11 db $11 db $12 db $13 db $14 db $15 db $15 db $15 db $16 db $17 db
 $18 db $19 db $19 db $1a db $1b db $1c db $1d db $1d db $1e db $1f db $20 db $21 db $21 db $22 db $23 db $24 db
 $04 db $05 db $06 db $07 db $08 db $09 db $0a db $0a db $0b db $0c db $0d db $0e db $0f db $10 db $10 db $11 db
 $12 db $13 db $14 db $15 db $15 db $15 db $16 db $17 db $18 db $19 db $1a db $1a db $1b db $1c db $1d db $1e db
 $1f db $20 db $20 db $21 db $22 db $23 db $24 db $25 db $03 db $04 db $05 db $06 db $07 db $08 db $09 db $0a db
 $0b db $0c db $0c db $0d db $0e db $0f db $10 db $11 db $12 db $13 db $14 db $15 db $15 db $15 db $16 db $17 db
 $18 db $19 db $1a db $1b db $1c db $1d db $1e db $1e db $1f db $20 db $21 db $22 db $23 db $24 db $25 db $26 db
 $02 db $03 db $04 db $05 db $06 db $07 db $08 db $09 db $0a db $0b db $0c db $0d db $0e db $0f db $10 db $11 db
 $12 db $13 db $14 db $15 db $15 db $15 db $16 db $17 db $18 db $19 db $1a db $1b db $1c db $1d db $1e db $1f db
 $20 db $21 db $22 db $23 db $24 db $25 db $26 db $27 db $00 db $01 db $02 db $03 db $04 db $05 db $06 db $07 db
 $08 db $09 db $0a db $0b db $0c db $0d db $0e db $0f db $10 db $11 db $12 db $13 db $14 db $15 db $16 db $17 db
 $18 db $19 db $1a db $1b db $1c db $1d db $1e db $1f db $20 db $21 db $22 db $23 db $24 db $25 db $26 db $27 db
