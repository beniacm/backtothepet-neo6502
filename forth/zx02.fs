\ zx02.fs - from zx02-small.s by tools/s2fs.py

forward get_elias get_byte put_byte dzx0s_new_offset :71 exit' elias_skip1 elias_start
forward :72 :73

\ De-compressor for ZX02 files
\ ----------------------------
\
\ Decompress ZX02 data (6502 optimized format), optimized for minimal size:
\ 130 bytes code, 72.6 cycles/byte in test file.
\
\ Compress with:
\ zx02 input.bin output.zx0
\
\ (c) 2022 DMSC
\ Code under MIT license, see LICENSE file.


$80 =: zp

zp 0 + =: offset
zp 2 + =: zx0_src
zp 4 + =: zx0_dst
zp 6 + =: bitr
zp 7 + =: pntr

            \ Initial values for offset, source, destination and bitr
l: zx0_ini_block
      $00 db $00 db 0 db 0 db 0 db 0 db $80 db
zx0_ini_block 2 + =: comp_data
zx0_ini_block 4 + =: out_adr

\ --------------------------------------------------
\ Decompress ZX0 data (6502 optimized format)

l: full_decomp
              \ Get initialization block
              7 ldy.#

l: copy_init zx0_ini_block 1 - lda.y
              offset 1 - sta.y
              dey
              copy_init bne

\ Decode literal: Ccopy next N bytes from compressed file
\ Elias(length)  byte[1]  byte[2]  ...  byte[N]
l: decode_literal
              get_elias jsr

l: cop0 get_byte jsr
              put_byte jsr
              cop0 bne

              bitr asl.z
              dzx0s_new_offset bcs

\ Copy from last offset (repeat N bytes from last offset)
\ Elias(length)
              get_elias jsr
l: dzx0s_copy
              zx0_dst lda.z
              offset sbc.z  \ C=0 from get_elias
              pntr sta.z
              zx0_dst 1 + lda.z
              offset 1 + sbc.z
              pntr 1 + sta.z

l: cop1
              pntr lda.ziy
              pntr inc.z
              :71 bne
              pntr 1 + inc.z
l: :71 put_byte jsr
              cop1 bne

              bitr asl.z
              decode_literal bcc

\ Copy from new offset (repeat N bytes from new offset)
\ Elias(MSB(offset))  LSB(offset)  Elias(length-1)
l: dzx0s_new_offset
              \ Read elias code for high part of offset
              get_elias jsr
              exit' beq  \ Read a 0, signals the end
              \ Decrease and divide by 2
              dex
              txa
              lsr.a
              offset 1 + sta.z

              \ Get low part of offset, a literal 7 bits
              get_byte jsr

              \ Divide by 2
              ror.a
              offset sta.z

              \ And get the copy length.
              \ Start elias reading with the bit already in carry:
              1 ldx.#
              elias_skip1 jsr

              inx
              dzx0s_copy bcc

\ Read an elias-gamma interlaced code.
\ ------------------------------------
l: get_elias
              \ Initialize return value to #1
              1 ldx.#
              elias_start bne

l: elias_get  \ Read next data bit to result
              bitr asl.z
              rol.a
              tax

l: elias_start
              \ Get one bit
              bitr asl.z
              elias_skip1 bne

              \ Read new bit from stream
              get_byte jsr
              \ sec   ; not needed, C=1 guaranteed from last bit
              rol.a
              bitr sta.z

l: elias_skip1
              txa
              elias_get bcs
              \ Got ending bit, stop reading
              rts

\ ;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;
l: get_byte
              zx0_src lda.ziy
              zx0_src inc.z
              :72 bne
              zx0_src 1 + inc.z
l: :72
l: exit'
              rts

\ ;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;;
l: put_byte
              zx0_dst sta.ziy
              zx0_dst inc.z
              :73 bne
              zx0_dst 1 + inc.z
l: :73 dex
              rts

