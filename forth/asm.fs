\ asm.fs - a 65C02 meta assembler for Tali Forth 2
\
\ Forth is the macro language: a label is a word, a constant is a word, a
\ macro is a colon definition, a repeat is a DO LOOP, an expression is
\ Forth. Instructions are in Tali's SAN (Simpler Assembler Notation),
\ operand first:  $8000 sta   z_src lda.ziy   loop bne   $41 lda.#
\
\ Code is assembled for the address THERE, set with ORG or a segment,
\ and written there, or LOADS bytes further on (a segment's load address,
\ SEG-LOAD): build where it runs, or somewhere else to save it to a file.
\ Two passes: a label used before it is defined (declare it with FORWARD)
\ gives THERE in pass 1; pass 2 has them all, writes the bytes, and checks
\ every label lands where pass 1 put it.
\
\   s" game.fs" assemble    both passes over a file
\   l: name   =: name       a label here, a constant from the stack
\   forward a b c           labels used before their definition
\   db dw dd ds ds-fill dstr incbin   bytes, words, longs, room, text, a file
\   start write? n seg-org   segment n: n use-seg, n seg-start, n seg-end,
\                            and a n seg-load to write its bytes at a

decimal
wordlist constant asm-wl                 \ mnemonics and directives
wordlist constant labels-wl              \ the program's labels
get-current  asm-wl set-current  asm-wl >order

variable pass        variable there      variable writing     variable loads
variable seg         create segs  40 cells allot   segs 40 cells erase

: >load ( a -- a' )   loads @ + ;          \ where the byte for THERE goes
: tc, ( c -- )
  pass @ 2 = writing @ and if there @ >load c! else drop then  1 there +! ;
: tw, ( u -- )   dup tc,  8 rshift tc, ;
: org ( a -- )   there !  true writing !  0 loads ! ;
: lo ( u -- c )   $ff and ;
: hi ( u -- c )   8 rshift $ff and ;
: u/ ( u1 u2 -- u3 )   >r 0 r> um/mod nip ;     \ as ca65 divides: unsigned
\ The words expressions use, found here first: before the labels
\ (ASM-ALIAS makes a name with only asm-wl in the search order: no
\ "redefined" for a name Forth has too)
: asm-alias ( xt "name" -- )
  get-order  asm-wl 1 set-order  create  dup 1+ pick ,  set-order drop
  does> @ execute ;
' + asm-alias +   ' - asm-alias -   ' * asm-alias *   ' @ asm-alias @
' and asm-alias and   ' or asm-alias or   ' xor asm-alias xor
' lshift asm-alias lshift   ' rshift asm-alias rshift
' negate asm-alias negate   ' invert asm-alias invert

\ Segments 0-7: start, address now, end (in the pass before), written?,
\ and where its bytes go (the load address less the start)
: seg>a ( n -- a )   5 cells * segs + ;
: seg-org ( start write? n -- )
  seg>a >r  r@ 3 cells + !  dup r@ !  r@ cell+ !  0 r> 4 cells + ! ;
: seg-load ( a n -- )   tuck seg>a @ -  swap seg>a 4 cells + ! ;
: use-seg ( n -- )
  there @ seg @ seg>a cell+ !  dup seg !
  seg>a dup cell+ @ there !  dup 3 cells + @ writing !  4 cells + @ loads ! ;
: seg-start ( n -- a )   seg>a @ ;
: seg-end ( n -- a )   seg>a 2 cells + @ ;
: seg-close ( -- )
  there @ seg @ seg>a cell+ !
  8 0 do  i seg>a cell+ @  i seg>a 2 cells + !  loop ;

\ Labels: a word that gives its value, defined in some pass or not yet, and
\ where it is in its segment (a segment may start elsewhere in pass 2)
: asm-error ( flag c-addr u -- )
  rot if  cr source type cr  type  abort  else 2drop then ;
: lab@ ( pfa -- u )
  dup cell+ @ if @ exit then  drop
  pass @ 1 = if there @ exit then
  true s" undefined label" asm-error ;
\ Labels must stay below LABELS-END: e.g. where a segment's bytes are written
variable labels-end   $ffff labels-end !
: lab-new ( "name" -- pfa )
  here 40 + labels-end @ u> abort" asm: no room for more labels"
  create here 0 , 0 , 0 ,  does> lab@ ;
: lab-find ( "name" -- pfa )
  >in @ parse-name labels-wl search-wordlist
  if nip >body else >in ! lab-new then ;
: lab! ( u pfa -- )   tuck !  pass @ swap cell+ ! ;
: l: ( "name" -- )
  lab-find  dup cell+ @ pass @ =  s" label defined twice" asm-error
  there @ seg @ seg-start -  over 2 cells +   ( pfa offset a )
  pass @ 2 = if  2dup @ <>  s" phase error: moved since pass 1" asm-error  then
  !  there @ swap lab! ;
: =: ( u "name" -- )   lab-find lab! ;
: (forward) ( "name ..." -- )
  begin >in @ parse-name dup while
    labels-wl search-wordlist if 2drop else >in ! lab-new drop then
  repeat 2drop drop ;
' (forward) asm-alias forward       \ (Tali has a FORWARD too)

\ Data
: db ( c -- )   tc, ;
: dw ( u -- )   tw, ;
: dd ( u -- )   tw, 0 tw, ;
: ds ( n -- )
  pass @ 2 = writing @ and if there @ >load over 0 fill then  there +! ;
: ds-fill ( n c -- )
  pass @ 2 = writing @ and if there @ >load 2 pick rot fill else drop then  there +! ;
: dstr ( c-addr u -- )   0 ?do  dup c@ tc, 1+  loop drop ;
: incbin ( c-addr u -- )
  2dup file-stat  s" incbin: no such file" asm-error  2drop >r
  pass @ 2 = if there @ >load file-load s" incbin: cannot load" asm-error else 2drop then
  r> there +! ;

\ Instructions: opcode, then the operand bytes
: op1 ( c "name" -- )   create c,  does> c@ tc, ;
: op2 ( c "name" -- )   create c,  does> c@ tc, tc, ;
: op3 ( c "name" -- )   create c,  does> c@ tc, tw, ;
: opb ( c "name" -- )   create c,  does> c@ tc,
  there @ 1+ -  dup -128 128 within 0=  pass @ 2 = and
  s" branch out of range" asm-error  tc, ;
$6d op3 adc  $69 op2 adc.#  $7d op3 adc.x  $79 op3 adc.y
$65 op2 adc.z  $72 op2 adc.zi  $71 op2 adc.ziy  $75 op2 adc.zx
$61 op2 adc.zxi  $2d op3 and.  $29 op2 and.#  $3d op3 and.x
$39 op3 and.y  $25 op2 and.z  $32 op2 and.zi  $31 op2 and.ziy
$35 op2 and.zx  $21 op2 and.zxi  $0e op3 asl  $0a op1 asl.a
$1e op3 asl.x  $06 op2 asl.z  $16 op2 asl.zx  $90 opb bcc
$b0 opb bcs  $f0 opb beq  $30 opb bmi  $d0 opb bne
$10 opb bpl  $80 opb bra  $50 opb bvc  $70 opb bvs
$2c op3 bit  $89 op2 bit.#  $3c op3 bit.x  $24 op2 bit.z
$34 op2 bit.zx  $00 op2 brk  $18 op1 clc  $d8 op1 cld
$58 op1 cli  $b8 op1 clv  $cd op3 cmp  $c9 op2 cmp.#
$dd op3 cmp.x  $d9 op3 cmp.y  $c5 op2 cmp.z  $d2 op2 cmp.zi
$d1 op2 cmp.ziy  $d5 op2 cmp.zx  $c1 op2 cmp.zxi  $ec op3 cpx
$e0 op2 cpx.#  $e4 op2 cpx.z  $cc op3 cpy  $c0 op2 cpy.#
$c4 op2 cpy.z  $ce op3 dec  $3a op1 dec.a  $de op3 dec.x
$c6 op2 dec.z  $d6 op2 dec.zx  $ca op1 dex  $88 op1 dey
$4d op3 eor  $49 op2 eor.#  $5d op3 eor.x  $59 op3 eor.y
$45 op2 eor.z  $52 op2 eor.zi  $51 op2 eor.ziy  $55 op2 eor.zx
$41 op2 eor.zxi  $ee op3 inc  $1a op1 inc.a  $fe op3 inc.x
$e6 op2 inc.z  $f6 op2 inc.zx  $e8 op1 inx  $c8 op1 iny
$4c op3 jmp  $6c op3 jmp.i  $7c op3 jmp.xi  $20 op3 jsr
$ad op3 lda  $a9 op2 lda.#  $bd op3 lda.x  $b9 op3 lda.y
$a5 op2 lda.z  $b2 op2 lda.zi  $b1 op2 lda.ziy  $b5 op2 lda.zx
$a1 op2 lda.zxi  $ae op3 ldx  $a2 op2 ldx.#  $be op3 ldx.y
$a6 op2 ldx.z  $b6 op2 ldx.zy  $ac op3 ldy  $a0 op2 ldy.#
$bc op3 ldy.x  $a4 op2 ldy.z  $b4 op2 ldy.zx  $4e op3 lsr
$4a op1 lsr.a  $5e op3 lsr.x  $46 op2 lsr.z  $56 op2 lsr.zx
$ea op1 nop  $0d op3 ora  $09 op2 ora.#  $1d op3 ora.x
$19 op3 ora.y  $05 op2 ora.z  $12 op2 ora.zi  $11 op2 ora.ziy
$15 op2 ora.zx  $01 op2 ora.zxi  $48 op1 pha  $08 op1 php
$da op1 phx  $5a op1 phy  $68 op1 pla  $28 op1 plp
$fa op1 plx  $7a op1 ply  $2e op3 rol  $2a op1 rol.a
$3e op3 rol.x  $26 op2 rol.z  $36 op2 rol.zx  $6e op3 ror
$6a op1 ror.a  $7e op3 ror.x  $66 op2 ror.z  $76 op2 ror.zx
$40 op1 rti  $60 op1 rts  $ed op3 sbc  $e9 op2 sbc.#
$fd op3 sbc.x  $f9 op3 sbc.y  $e5 op2 sbc.z  $f2 op2 sbc.zi
$f1 op2 sbc.ziy  $f5 op2 sbc.zx  $e1 op2 sbc.zxi  $38 op1 sec
$f8 op1 sed  $78 op1 sei  $8d op3 sta  $9d op3 sta.x
$99 op3 sta.y  $85 op2 sta.z  $92 op2 sta.zi  $91 op2 sta.ziy
$95 op2 sta.zx  $81 op2 sta.zxi  $8e op3 stx  $86 op2 stx.z
$96 op2 stx.zy  $8c op3 sty  $84 op2 sty.z  $94 op2 sty.zx
$9c op3 stz  $9e op3 stz.x  $64 op2 stz.z  $74 op2 stz.zx
$aa op1 tax  $a8 op1 tay  $1c op3 trb  $14 op2 trb.z
$0c op3 tsb  $04 op2 tsb.z  $ba op1 tsx  $8a op1 txa
$9a op1 txs  $98 op1 tya

set-current

\ Assembling: ASM-ON and ASM-OFF put the wordlists in front and back;
\ ASSEMBLE runs both passes over a file (labels go to LABELS-WL)
: asm-on ( -- )
  get-order  labels-wl swap  asm-wl swap  2 + set-order  labels-wl set-current ;
: asm-off ( -- )   previous previous  forth-wordlist set-current ;
create asm-cmd  64 allot
: asm-pass ( c-addr u n -- )
  pass !  7 seg !
  s" fload " asm-cmd swap cmove  dup >r  asm-cmd 6 + swap cmove
  asm-cmd r> 6 + evaluate  seg-close ;
: assemble ( c-addr u -- )
  asm-on  2dup 1 asm-pass  2 asm-pass  asm-off ;
previous
