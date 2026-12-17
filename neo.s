;Neo6502 glue: what the PET's kernal, VIA and video gave the demo.
;
;  screen   the firmware's retro screen, PET text mode, reads SCREEN and CHARS
;  sound    the firmware's retro sound: a pattern voice (the VIA's shift
;           register) and a one bit stream (e_voice), see RSD_ below
;  60Hz     the firmware's frame interrupt: the handler counts JIFFY and runs
;           the music player, as the PET's interrupt did
;  speed    the Neo's 6502 is several times faster. wait_frame first waits
;           until the PET would have finished the work done since the last
;           wait, counted in 6502 cycles by the firmware (a PET cycle took a
;           microsecond), plus what the PET's interrupts and unpacking took

NEO_CMD		= $ff00		; API: group, function, error, parameters
NEO_FN		= $ff01
NEO_PARAM	= $ff04
IRQ_VECTOR	= $fffe

;-------------------------------------------------------------------------
; entry points for the orchestrator (b2p.fs), at the start of the base
;-------------------------------------------------------------------------

	jmp b2p_init			;$8400 screen, sound and frame interrupt on
	jmp b2p_done			;$8403 and off again
	jmp b2p_music			;$8406 unpack the music at MUSIC_LOAD and play it
	jmp wait_marker			;$8409
	jmp wait_music_stop		;$840c
	jmp petplay_done		;$840f end of the music; the last scenes make their own sound
	jmp b2p_start			;$8412 after the scroller: character set, seed, player
	jmp b2p_key				;$8415 A = key pressed, or 0
	jmp b2p_unpacked		;$8418 the PET took UNPACK16*16 cycles to unpack the next scene
UNPACK16:	.word 0			;$841b
FRAMES:		.word 0			;$841d frame interrupts since b2p_init (b2p-log)

;-------------------------------------------------------------------------
; registers the firmware reads
;-------------------------------------------------------------------------

RSC_REGS:					;retro screen
	.byte 1					;+0 PET text
	.word SCREEN			;+1 screen
	.word CHARS				;+3 characters
	.word 0					;+5 colour RAM, unused
	.byte 0					;+7 border
	.byte 0,2,0,0			;+8 paper black, +9 ink green
	.byte 1					;+12 console writes here too (Tali, before the demo)
	.byte 2					;+13 console ink

RSD_REGS:					;retro sound
RSD_MODE:		.byte 0		;+0 0 silent, 1 pattern, 2 stream
RSD_PATTERN:	.byte 0		;+1 the VIA shift register
RSD_PTIME:		.word 0		;+2 pattern bit time, us
RSD_SADDR:		.word 0		;+4 stream address
RSD_SLEFT:		.word 0		;+6 stream bytes left: 0 first, then the address
RSD_STIME:		.word 0		;+8 stream bit time, us: the clock runs while non-zero
RSD_CLOCK:		.word 0		;+10 counts stream bits
RSD_VOLUME:		.byte 64	;+12

OLD_IRQ:		.word 0

PET_IRQ_CYCLES = 900		;the PET's kernal interrupt (clock, keyboard), a frame: an estimate
PET_PLAYER:		.byte 0		;the player's timer interrupt is on (petplay_init .. petplay_done)

CYC:			.dword 0	;6502 cycles run, and
USEC:			.dword 0	;microseconds, from the firmware
CYC0:			.dword 0	;the same at pet_mark
USEC0:			.dword 0
STOLEN:			.dword 0	;PET cycles that interrupts and unpacking took
STOLEN0:		.dword 0
BUSY:			.dword 0
TMP4:			.dword 0
IRQ_TMP:		.byte 0		;the interrupt's own

;The player's T1 interrupt (pitches $100 and up) took 86 cycles every
;2*(pitch+1): what that comes to in a frame, by pitch/32

t1_load:
	.repeat 128,I
	.if I < 8
	.word 0
	.else
	.word 716681/(I*32+17)
	.endif
	.endrepeat

;-------------------------------------------------------------------------
; API call: A = group, X = function, parameters already in place
;-------------------------------------------------------------------------

neo_api:

	stx NEO_FN
	sta NEO_CMD
:
	lda NEO_CMD
	bne :-
	rts

;-------------------------------------------------------------------------

b2p_init:

	sei

	lda #<RSC_REGS			;retro screen
	sta NEO_PARAM+0
	lda #>RSC_REGS
	sta NEO_PARAM+1
	lda #5
	ldx #68
	jsr neo_api

	lda #<RSD_REGS			;retro sound
	sta NEO_PARAM+0
	lda #>RSD_REGS
	sta NEO_PARAM+1
	lda #8
	ldx #9
	jsr neo_api

	lda IRQ_VECTOR+0		;frame interrupt
	sta OLD_IRQ+0
	lda IRQ_VECTOR+1
	sta OLD_IRQ+1
	lda #<irq_handler
	sta IRQ_VECTOR+0
	lda #>irq_handler
	sta IRQ_VECTOR+1
	lda #1
	sta NEO_PARAM
	ldx #12
	jsr neo_api

	jsr pet_mark
	cli
	rts

;-------------------------------------------------------------------------

b2p_done:

	sei

	stz NEO_PARAM			;frame interrupt off
	lda #1
	ldx #12
	jsr neo_api
	lda OLD_IRQ+0
	sta IRQ_VECTOR+0
	lda OLD_IRQ+1
	sta IRQ_VECTOR+1

	stz PP_ACTIVE
	stz RSD_MODE
	stz NEO_PARAM+0			;sound off
	stz NEO_PARAM+1
	lda #8
	ldx #9
	jsr neo_api

	stz NEO_PARAM+0			;screen off
	stz NEO_PARAM+1
	lda #5
	ldx #68
	jmp neo_api

;-------------------------------------------------------------------------
; the frame interrupt
;-------------------------------------------------------------------------

irq_handler:

	pha
	phx
	phy
	stz NEO_CMD				;acknowledge it
	inc JIFFY
	inc FRAMES+0
	bne :+
	inc FRAMES+1
:

	clc						;what the PET's interrupts took this frame
	lda STOLEN+0
	adc #<PET_IRQ_CYCLES
	sta STOLEN+0
	lda STOLEN+1
	adc #>PET_IRQ_CYCLES
	sta STOLEN+1
	bcc :+
	inc STOLEN+2
	bne :+
	inc STOLEN+3
:
	lda PET_PLAYER
	beq @nott1
	lda PP_PITCH+1			;T1 on: pitch/32 picks the load
	beq @nott1
	asl a
	asl a
	asl a
	sta IRQ_TMP
	lda PP_PITCH+0
	lsr a
	lsr a
	lsr a
	lsr a
	lsr a
	ora IRQ_TMP
	asl a
	tay
	clc
	lda STOLEN+0
	adc t1_load,y
	sta STOLEN+0
	lda STOLEN+1
	adc t1_load+1,y
	sta STOLEN+1
	bcc @nott1
	inc STOLEN+2
	bne @nott1
	inc STOLEN+3
@nott1:

	jsr pp_update
	ply
	plx
	pla
	rti

;-------------------------------------------------------------------------

b2p_music:

	lda #<MUSIC_LOAD
	sta comp_data+0
	lda #>MUSIC_LOAD
	sta comp_data+1

	lda #<music_data
	sta out_adr+0
	lda #>music_data
	sta out_adr+1

	jsr petplay_stop

	jsr full_decomp

	lda #<music_data
	ldx #>music_data
	jmp petplay_start		;jsr:rts

;-------------------------------------------------------------------------

b2p_start:

	lda #142
	jsr CHROUT
	lda #139
	sta RAND_SEED_1

	lda #$0c				;graphics character set
	jmp petplay_init		;jsr:rts

;-------------------------------------------------------------------------

b2p_key:

	lda #2
	ldx #1
	jsr neo_api
	lda NEO_PARAM
	rts

;-------------------------------------------------------------------------
; the kernal's CHROUT, as far as the demo uses it
;-------------------------------------------------------------------------

CHROUT = neo_chrout

neo_chrout:

	phx
	phy
	cmp #$93				;clear screen
	bne @charset

	ldx #0
	lda #$20
:
	sta SCREEN+$000,x
	sta SCREEN+$100,x
	sta SCREEN+$200,x
	sta SCREEN+$2e8,x
	inx
	bne :-
	bra @done

@charset:

	ldx #$0c				;142: graphics set
	cmp #142
	beq :+
	ldx #$00				;14: lower case
	cmp #14
	bne @done
:
	txa
	jsr set_charset

@done:

	ply
	plx
	rts

;A = the PET's VIA PCR value: $0c graphics, otherwise lower case

set_charset:

	and #$0e
	cmp #$0c
	bne :+
	lda #>CHARS
	bra :++
:
	lda #>(CHARS+$400)
:
	sta RSC_REGS+4
	rts

;-------------------------------------------------------------------------
; the PET's speed
;-------------------------------------------------------------------------

;CYC and USEC from the firmware. Keeps X and Y.

pet_read:

	phx
	lda #1
	ldx #13
	jsr neo_api
	ldx #7
:
	lda NEO_PARAM,x
	sta CYC,x
	dex
	bpl :-
	plx
	rts

;Now the PET would be waiting for something that happens in real time (a
;frame, the music): work from here on is counted. Keeps A, X and Y.

pet_mark:

	pha
	phx
	jsr pet_read
	ldx #7
:
	lda CYC,x
	sta CYC0,x
	dex
	bpl :-
	php
	sei
	ldx #3
:
	lda STOLEN,x
	sta STOLEN0,x
	dex
	bpl :-
	plp
	plx
	pla
	rts

;Wait until the PET would have done the work since pet_mark: as many
;microseconds as cycles were run, plus what interrupts and unpacking took on
;the PET. Keeps X and Y.

pet_pace:

	phx
	jsr pet_read
	sec
	.repeat 4,I
	lda CYC+I
	sbc CYC0+I
	sta BUSY+I
	.endrepeat
	php
	sei
	sec
	.repeat 4,I
	lda STOLEN+I
	sbc STOLEN0+I
	sta TMP4+I
	.endrepeat
	plp
	clc
	.repeat 4,I
	lda BUSY+I
	adc TMP4+I
	sta BUSY+I
	.endrepeat
@wait:
	sec						;USEC - USEC0 >= BUSY?
	.repeat 4,I
	lda USEC+I
	sbc USEC0+I
	sta TMP4+I
	.endrepeat
	sec
	.repeat 4,I
	lda TMP4+I
	sbc BUSY+I
	.endrepeat
	bcs @done
	jsr pet_read
	bra @wait
@done:
	plx
	rts

;The next scene took UNPACK16*16 cycles to unpack on the PET.

b2p_unpacked:

	php
	sei
	lda UNPACK16+0
	sta TMP4+0
	lda UNPACK16+1
	sta TMP4+1
	stz TMP4+2
	ldx #4					;*16
:
	asl TMP4+0
	rol TMP4+1
	rol TMP4+2
	dex
	bne :-
	clc
	lda STOLEN+0
	adc TMP4+0
	sta STOLEN+0
	lda STOLEN+1
	adc TMP4+1
	sta STOLEN+1
	lda STOLEN+2
	adc TMP4+2
	sta STOLEN+2
	bcc :+
	inc STOLEN+3
:
	plp
	rts

;-------------------------------------------------------------------------
; the stream clock, for keeping time finer than a frame
;-------------------------------------------------------------------------

;CLK = RSD_CLOCK, read so that a carry between the bytes is not missed

get_clock:

	lda RSD_CLOCK+1
	sta CLK+1
	lda RSD_CLOCK+0
	sta CLK+0
	lda RSD_CLOCK+1
	cmp CLK+1
	bne get_clock
	rts

;wait until the clock reaches PACE_AT, then move PACE_AT on by A ticks.
;Keeps a loop to the PET's speed: PACE_AT goes up by exactly what each pass
;took there, so the average is right however the passes vary.

pace:

	pha
:
	jsr get_clock
	sec
	lda CLK+0
	sbc PACE_AT+0
	lda CLK+1
	sbc PACE_AT+1
	bmi :-
	pla
	clc
	adc PACE_AT+0
	sta PACE_AT+0
	bcc :+
	inc PACE_AT+1
:
	rts

;start pacing from now

pace_start:

	jsr get_clock
	lda CLK+0
	sta PACE_AT+0
	lda CLK+1
	sta PACE_AT+1
	rts

PACE_AT:	.word 0

;-------------------------------------------------------------------------

music_data:

	.export music_data
	.res 1470,0
