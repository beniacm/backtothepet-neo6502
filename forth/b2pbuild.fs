\ b2pbuild.fs - Back to the PET, built on the Neo6502 from its Forth
\ sources by asm.fs, then run:   fload b2pbuild.fs
\
\ Builds b2pbase.bin and the fifteen e_*.bin from base.fs, e_*.fs and the
\ data files (res/ in the repository), then forgets the assembler and runs
\ the demo with b2p.fs. To run it again without building:
\   fload b2p.fs back-to-the-pet

marker -b2pbuild
\ wifi.fs takes 8 KB that the labels need: it must be gone first
: b2p-room ( -- )
  s" -wifi" forth-wordlist search-wordlist  dup if nip then
  abort" B2P: wifi.fs is loaded, type -wifi first" ;
b2p-room
fload asm.fs
decimal
asm-wl >order

variable scene-at                         \ where the scene being built runs
\ A scene is written to $8000-$9DFF (free while building, b2pbase.bin
\ being saved by then), so that labels may fill the dictionary up to $8000
$8000 constant scene-buf   variable scene-load   scene-buf scene-load !
scene-buf labels-end !     \ (with wifi.fs still loaded they do not fit: -wifi)
2 constant startup-seg   3 constant code-seg   4 constant scene-seg   \ base.fs's
1 1 api: build-ticks ;in 0 w, ;api

create name-buf  40 allot
: name+ ( c-addr u c-addr2 u2 -- c-addr3 u3 )   \ two strings, one after the other
  2>r  dup >r  name-buf swap move
  r> 2r> rot  2dup + >r  name-buf + swap move  name-buf r> ;
: b2p-save ( from to c-addr u -- )
  2dup type space  2>r over - 2r> file-save abort" B2P: cannot save" ;
: took ( t0 -- )   build-ticks swap - 0 <# # # [char] . hold #s #> type ." s"  here 6 u.r cr ;

: build-base ( -- )
  build-ticks  s" base.fs" assemble
  startup-seg seg-start  code-seg seg-end  s" b2pbase.bin" b2p-save  took ;
: build-scene ( addr c-addr u -- )
  rot scene-at !  build-ticks >r
  s" marker -b2pscene" evaluate              \ its labels go when it is saved
  2dup s" .fs" name+ assemble
  here scene-buf u< 0= abort" B2P: no room for the labels"
  scene-buf  scene-seg seg-end scene-seg seg-start - over +  2swap s" .bin" name+ b2p-save
  s" -b2pscene" evaluate  r> took ;

: b2p-build ( -- )
  build-ticks  cr ." Building Back to the PET" cr
  build-base
  $7610 s" e_scroll" build-scene      $7610 s" e_matrix" build-scene
  $7610 s" e_timeline" build-scene    $6c00 s" e_title" build-scene
  $6c00 s" e_floor" build-scene       $6c00 s" e_maze" build-scene
  $6c00 s" e_checkers" build-scene    $6c00 s" e_checkmate" build-scene
  $6450 s" e_petflip" build-scene     $6450 s" e_waves" build-scene
  $6450 s" e_greets" build-scene      $6450 s" e_morph" build-scene
  $6450 s" e_bump" build-scene        $6450 s" e_voice" build-scene
  $6450 s" e_noise" build-scene
  ." All in " took ;

b2p-build
-b2pbuild
fload b2p.fs
back-to-the-pet
