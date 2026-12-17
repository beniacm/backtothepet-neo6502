\ Back to the PET, by Shiru (2023), on the Neo6502 with Tali Forth as the
\ orchestrator: this file runs the show that the PET's main.s ran, loading
\ each scene from the stick as it comes.
\
\   fload b2p.fs   back-to-the-pet
\
\ A key ends the last scene, which otherwise runs for ever, as on the PET.
\ Needs neo-more.fs (FILE-LOAD), and the firmware's retro screen, retro
\ sound and frame interrupt. The demo's code and screen use $6450-$9DFF,
\ so the dictionary must end below $6450.

hex

8400 constant b2p-base        \ b2pbase.bin: entry points, see neo.s
9600 constant b2p-chars       \ b2pchar.bin: the PET's character ROM
6450 constant scene-lo        \ where the PET's main.s unpacked each scene
6c00 constant scene-mid
7610 constant scene-hi

\ Call 6502 code at addr, keeping Tali's data stack pointer: phx jsr plx rts
create b2p-jsr  da c,  20 c,  0 ,  fa c,  60 c,
: b2p-call ( addr -- )   b2p-jsr 1+ 1+ !  b2p-jsr execute ;

variable b2p-on   0 b2p-on !

: b2p-stop ( -- )
  b2p-on @ if  b2p-base 3 + b2p-call  0 b2p-on !  then ;

: b2p-load ( c-addr u addr -- )
  >r 2dup r> file-load if
    b2p-stop page  type ."  ?" cr  true abort" B2P: CANNOT LOAD"
  then 2drop ;

: scene ( c-addr u addr -- )   dup >r b2p-load  r> b2p-call ;

create music-name  0b allot
s" b2pmus0.bin" music-name swap move
: music ( n -- )                      \ packed, unpacked by the base
  [char] 0 + music-name 6 + c!
  music-name 0b scene-lo b2p-load
  b2p-base 6 + b2p-call ;

: wait-marker ( -- )   b2p-base 9 + b2p-call ;
: wait-stop ( -- )     b2p-base 0c + b2p-call ;
: music-done ( -- )    b2p-base 0f + b2p-call ;

: b2p-start ( -- )
  here scene-lo u> abort" B2P: DICTIONARY TOO BIG"
  s" b2pbase.bin" b2p-base b2p-load
  s" b2pchar.bin" b2p-chars b2p-load
  8000 3e8 bl fill                    \ the PET's screen, blank
  b2p-base b2p-call  1 b2p-on !       \ PET screen, sound, frame interrupt
  cr ." BACK TO THE PET" cr
  ." BY SHIRU, 2023" cr cr
  ." NEO6502 PORT, TALI FORTH CONDUCTING" cr cr
  ." READY." cr ;

: back-to-the-pet ( -- )
  b2p-start
  s" e_scroll.bin" scene-hi scene     \ scrolls this text away
  b2p-base 12 + b2p-call              \ character set, random seed, player
  0 music
  s" e_matrix.bin" scene-hi scene
  wait-marker
  s" e_timeline.bin" scene-hi scene
  wait-stop
  1 music
  s" e_title.bin" scene-mid scene
  s" e_floor.bin" scene-mid scene
  2 music
  s" e_maze.bin" scene-mid scene
  wait-stop
  3 music
  s" e_checkers.bin" scene-mid scene
  s" e_checkmate.bin" scene-mid scene
  wait-stop
  4 music
  s" e_petflip.bin" scene-lo scene
  s" e_waves.bin" scene-lo scene
  wait-stop
  5 music
  s" e_greets.bin" scene-lo scene
  wait-stop
  6 music
  s" e_morph.bin" scene-lo scene
  wait-stop
  7 music
  wait-marker
  s" e_bump.bin" scene-lo scene
  wait-stop
  music-done                          \ the rest make their own sound
  s" e_voice.bin" scene-lo scene
  begin key? while key drop repeat    \ keys from before must not end it
  s" e_noise.bin" scene-lo scene      \ until a key
  b2p-stop page ;

decimal
