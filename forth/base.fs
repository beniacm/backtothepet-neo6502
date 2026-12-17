\ base.fs - from base.s by tools/s2fs.py

\ Segments: zero page from $a0, the base from $8400
0 =: zeropage  1 =: petplay_zp  2 =: startup  3 =: code  4 =: scene
$a0 false zeropage seg-org   zeropage seg-end false petplay_zp seg-org
$8400 true startup seg-org   startup seg-end true code seg-org

\ Back to the PET, Neo6502 port: the shared base.
\
\ Assembled once as b2pbase.bin (at $8400), and again, without output, by every
\ scene build, so that the scenes link against the same addresses. Anything
\ added here must go in the same place in both: keep it in this file.

  \ .setcpu "65C02"

$0d =: cr'
$8000 =: screen  \ screen memory, as on the PET
$9600 =: chars'  \ PET character ROM: graphics set, then lower case
$6450 =: music_load  \ packed music is loaded here (the scene area) to unpack

zeropage use-seg

l: z_src 2 ds
l: z_dst 2 ds
l: z_loop 1 ds
l: z_cnt 1 ds
l: z_rand 1 ds
l: z_len 2 ds
l: z_temp 8 ds

l: jiffy 1 ds  \ 60Hz, from the frame interrupt (the PET's $99)
l: clk 2 ds  \ get_clock's reading

code use-seg

l: sp_save 1 ds

l: frame_cnt 1 ds

l: rand_seed_1 1 ds
l: rand_seed_2 1 ds


startup use-seg

  fload neo.fs
  fload shared.fs
  fload e_fade.fs
  fload zx02.fs
  fload petplayp.fs
