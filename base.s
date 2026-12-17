;Back to the PET, Neo6502 port: the shared base.
;
;Assembled once as b2pbase.bin (at $8400), and again, without output, by every
;scene build, so that the scenes link against the same addresses. Anything
;added here must go in the same place in both: keep it in this file.

	.setcpu "65C02"

CR		= $0d
SCREEN	= $8000			; screen memory, as on the PET
CHARS	= $9600			; PET character ROM: graphics set, then lower case
MUSIC_LOAD = $6450		; packed music is loaded here (the scene area) to unpack

.segment "ZEROPAGE"

Z_SRC:				.res 2
Z_DST:				.res 2
Z_LOOP:				.res 1
Z_CNT:				.res 1
Z_RAND:				.res 1
Z_LEN:				.res 2
Z_TEMP:				.res 8

JIFFY:				.res 1		; 60Hz, from the frame interrupt (the PET's $99)
CLK:				.res 2		; get_clock's reading

.segment "CODE"

SP_SAVE:			.res 1

FRAME_CNT:			.res 1

RAND_SEED_1:		.res 1
RAND_SEED_2:		.res 1


.segment "STARTUP"

	.include "neo.s"
	.include "shared.s"
	.include "zx02-small.s"
	.include "petplayp.s"
