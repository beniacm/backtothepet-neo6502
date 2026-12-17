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
\
\ The Neo6502's 6502 is several times faster than the PET's: the base keeps
\ the scenes to the PET's speed (see neo.s), and each scene starts as late
\ as on the PET, which first had to unpack it:

decimal
\ What the PET took to unpack each scene, in 16 cycle units
\ (tools/split.py, from the released back2pet.prg)
 9905 constant e-noise-unpack
22127 constant e-voice-unpack
13623 constant e-bump-unpack
33613 constant e-morph-unpack
17696 constant e-greets-unpack
30628 constant e-waves-unpack
36721 constant e-petflip-unpack
20115 constant e-checkmate-unpack
15068 constant e-checkers-unpack
 8275 constant e-maze-unpack
 5051 constant e-floor-unpack
22416 constant e-title-unpack
12115 constant e-timeline-unpack
 5319 constant e-matrix-unpack
 1114 constant e-scroll-unpack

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

\ When each music part (m) and scene (s) started, in frames: b2p-times
\ prints them, to check one run against another
create b2p-log  40 cells allot   variable b2p-n
: b2p-stamp ( tag -- )
  b2p-n @ 20 < if
    b2p-base 1d + @ swap  b2p-log b2p-n @ 2* cells + 2!  1 b2p-n +!
  else drop then ;
: b2p-times ( -- )
  base @ decimal  b2p-n @ 0 ?do
    b2p-log i 2* cells + 2@ emit u.  i 7 mod 6 = if cr then
  loop cr  base ! ;

: scene ( c-addr u addr unpack -- )
  >r dup >r b2p-load  r> r>
  b2p-base 1b + !  b2p-base 18 + b2p-call   \ the PET's unpacking time
  [char] s b2p-stamp b2p-call ;

create music-name  10 allot
s" music_0.pm2.zx02" music-name swap move
: music ( n -- )                      \ packed, unpacked by the base
  [char] 0 + music-name 6 + c!
  music-name 10 scene-lo b2p-load
  b2p-base 6 + b2p-call  [char] m b2p-stamp ;

: wait-marker ( -- )   b2p-base 9 + b2p-call ;
: wait-stop ( -- )     b2p-base 0c + b2p-call ;
: music-done ( -- )    b2p-base 0f + b2p-call ;

: b2p-start ( -- )
  here scene-lo u> abort" B2P: DICTIONARY TOO BIG"
  s" b2pbase.bin" b2p-base b2p-load
  s" b2pchar.bin" b2p-chars b2p-load
  8000 3e8 bl fill                    \ the PET's screen, blank
  0 b2p-n !
  b2p-base b2p-call  1 b2p-on !       \ PET screen, sound, frame interrupt
  cr ." BACK TO THE PET" cr
  ." BY SHIRU, 2023" cr cr
  ." NEO6502 PORT, TALI FORTH CONDUCTING" cr cr
  ." READY." cr ;

: back-to-the-pet ( -- )
  b2p-start
  s" e_scroll.bin" scene-hi e-scroll-unpack scene     \ scrolls this text away
  b2p-base 12 + b2p-call              \ character set, random seed, player
  0 music
  s" e_matrix.bin" scene-hi e-matrix-unpack scene
  wait-marker
  s" e_timeline.bin" scene-hi e-timeline-unpack scene
  wait-stop
  1 music
  s" e_title.bin" scene-mid e-title-unpack scene
  s" e_floor.bin" scene-mid e-floor-unpack scene
  2 music
  s" e_maze.bin" scene-mid e-maze-unpack scene
  wait-stop
  3 music
  s" e_checkers.bin" scene-mid e-checkers-unpack scene
  s" e_checkmate.bin" scene-mid e-checkmate-unpack scene
  wait-stop
  4 music
  s" e_petflip.bin" scene-lo e-petflip-unpack scene
  s" e_waves.bin" scene-lo e-waves-unpack scene
  wait-stop
  5 music
  s" e_greets.bin" scene-lo e-greets-unpack scene
  wait-stop
  6 music
  s" e_morph.bin" scene-lo e-morph-unpack scene
  wait-stop
  7 music
  wait-marker
  s" e_bump.bin" scene-lo e-bump-unpack scene
  wait-stop
  music-done                          \ the rest make their own sound
  s" e_voice.bin" scene-lo e-voice-unpack scene
  begin key? while key drop repeat    \ keys from before must not end it
  s" e_noise.bin" scene-lo e-noise-unpack scene      \ until a key
  b2p-stop page ;

decimal
