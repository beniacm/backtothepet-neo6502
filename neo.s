;Neo6502 glue: what the PET's kernal, VIA and video gave the demo.
;
;  screen   the firmware's retro screen, PET text mode, reads SCREEN and CHARS
;  sound    the firmware's retro sound: a pattern voice (the VIA's shift
;           register) and a one bit stream (e_voice), see RSD_ below
;  60Hz     the firmware's frame interrupt: the handler counts JIFFY and runs
;           the music player, as the PET's interrupt did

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
