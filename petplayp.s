;PETCB2 packed music data player (2-byte table, wave/pitch and 4-byte table, delay/wave/pitch)

.define PP_PM1		0
.define PP_PM2		1

; Neo6502: the frame interrupt (neo.s) runs pp_update 60 times a second, and
; the retro sound's pattern voice (RSD_ in neo.s) stands in for the VIA's
; shift register, in both of the PET's ways of driving it.



.segment "PETPLAY_ZP" : zeropage

PP_IRQ_SR:			.res 1
PP_IRQ_SR_COPY:		.res 1
PP_PCR_MASK:		.res 1
PP_SRC:				.res 2
PP_ISRC:			.res 2
PP_TMP:				.res 2



.segment "STARTUP"

;-------------------------------------------------------------------------
; initialize player and timer interrupt handler
;-------------------------------------------------------------------------

petplay_init:

	jsr petplay_charset

	lda #0
	sta PP_ACTIVE

	lda #1					;pattern voice
	sta RSD_MODE
	sta PET_PLAYER			;its timer interrupt took the PET's time

	lda #$ff
	sta <PP_IRQ_SR_COPY

	jmp petplay_stop
	
	
	
petplay_charset:

	ora #$c0
	sta PP_PCR_MASK
	jmp set_charset			;jsr:rts
	
	

petplay_get_pitch:

	lda PP_PITCH+0
	ldx PP_PITCH+1
	rts
	
	
	
petplay_get_wave:

	lda PP_WAVE
	rts
	
	
	
;-------------------------------------------------------------------------
; mute the sound and restore timer interrupt handler
;-------------------------------------------------------------------------

petplay_done:

	lda #0
	sta PP_ACTIVE
	sta RSD_MODE
	sta PET_PLAYER
	
	jmp pp_set_wave		;jsr:rts
	
	
	
;-------------------------------------------------------------------------
; update sound state, to be called 60 times per second
;-------------------------------------------------------------------------

pp_update:
	
	lda PP_ACTIVE
	bne :+
	rts
:

	lda PP_WAIT
	beq @read
	dec PP_WAIT
	beq @read
	rts
	
@read:

	lda PP_MUSIC_PTR+0
	sta <PP_ISRC+0
	lda PP_MUSIC_PTR+1
	sta <PP_ISRC+1
	
	ldy #0
	lda (PP_ISRC),y
	cmp #$fe
	bcc @frame
	beq @marker

@eof:

	sty PP_ACTIVE
	sty PP_WAVE
	jmp @done
	
@marker:

	sta PP_MARKER
	inc PP_MUSIC_PTR+0
	bne @read
	inc PP_MUSIC_PTR+1
	jmp @read

@frame:

.if(PP_PM1)

	tax
	
	iny
	lda (PP_ISRC),y
	sta PP_WAIT
	dey				;Y=0
	
	txa

	sty <PP_ISRC+1
	asl a
	rol <PP_ISRC+1

	clc
	adc PP_TABLE_PTR+0
	sta <PP_ISRC+0
	lda <PP_ISRC+1
	adc PP_TABLE_PTR+1
	sta <PP_ISRC+1

	lda (PP_ISRC),y
	sta PP_PITCH+0
	iny
	lda (PP_ISRC),y
	and #$f0
	sta PP_WAVE
	lda (PP_ISRC),y
	and #$0f
	sta PP_PITCH+1

	lda PP_MUSIC_PTR+0
	clc
	adc #2
	sta PP_MUSIC_PTR+0
	bcc :+
	inc PP_MUSIC_PTR+1
:

.endif

.if(PP_PM2)
	
	sta <PP_ISRC+0
	sty <PP_ISRC+1
	asl a
	rol <PP_ISRC+1
	clc
	adc <PP_ISRC+0
	bcc :+
	inc <PP_ISRC+1
:

	clc
	adc PP_TABLE_PTR+0
	sta <PP_ISRC+0
	lda <PP_ISRC+1
	adc PP_TABLE_PTR+1
	sta <PP_ISRC+1

	lda (PP_ISRC),y
	iny
	sta PP_WAIT
	lda (PP_ISRC),y
	iny
	tax
	and #$0f
	sta PP_PITCH+1
	txa
	and #$f0
	sta PP_WAVE
	lda (PP_ISRC),y
	sta PP_PITCH+0

	inc PP_MUSIC_PTR+0
	bne :+
	inc PP_MUSIC_PTR+1
:

.endif

@done:

	lda PP_WAVE
	jsr pp_set_wave
	ldx PP_PITCH+0
	ldy PP_PITCH+1
	jmp pp_set_pitch	;jsr:rts
	
	
	
;-------------------------------------------------------------------------
; start playing a song, X:A is an absolute pointer to the music data
;-------------------------------------------------------------------------

petplay_start:

	pha
	jsr petplay_stop
	pla
	
	sta <PP_SRC+0
	stx <PP_SRC+1
	
	ldy #0
	clc
	adc	(PP_SRC),y
	sta PP_TABLE_PTR+0
	iny
	txa
	adc (PP_SRC),y
	sta PP_TABLE_PTR+1
	
	lda <PP_SRC+0
	clc
	adc #2
	bcc :+
	inc <PP_SRC+1
:
	sta PP_MUSIC_PTR+0
	lda <PP_SRC+1
	sta PP_MUSIC_PTR+1
	
	lda #1
	sta PP_ACTIVE
	
	rts
	
	
	
;-------------------------------------------------------------------------
; stop playing a song
;-------------------------------------------------------------------------

petplay_stop:

	lda #0
	sta PP_ACTIVE
	sta PP_WAIT
	sta PP_MARKER
	sta PP_WAVE
	sta PP_PITCH+0
	sta PP_PITCH+1
	
	jmp pp_set_wave		;jsr:rts	
	
	

pp_set_wave:

	cmp <PP_IRQ_SR_COPY
	beq :+
	sta <PP_IRQ_SR_COPY
	sta <PP_IRQ_SR
	sta RSD_PATTERN
:

	rts
	


;Y:X 16-bit pitch, a VIA timer period. The PET shifted the pattern out at
;T2's rate for pitches below $100, a bit every 2*(pitch+2) cycles, and from
;T1's interrupt above, a bit every 2*(pitch+1) cycles: at 1MHz, microseconds.

pp_set_pitch:

	stx <PP_TMP+0
	sty <PP_TMP+1
	lda #2					;T2
	cpy #0
	beq :+
	lda #1					;T1
:
	clc
	adc <PP_TMP+0
	sta <PP_TMP+0
	bcc :+
	inc <PP_TMP+1
:
	asl <PP_TMP+0
	rol <PP_TMP+1

	lda <PP_TMP+0
	sta RSD_PTIME+0
	lda <PP_TMP+1
	sta RSD_PTIME+1
	
	rts
	
	
	
;sets non-zero flag if marker has been triggered, the marker gets reset automatically

petplay_is_marker:

	lda PP_MARKER
	beq :+
	lda #0
	sta PP_MARKER
	lda #1
:
	rts
	
	
	
PP_MUSIC_PTR:		.word 0
PP_TABLE_PTR:		.word 0
PP_WAIT:			.byte 0
PP_MARKER:			.byte 0
PP_WAVE:			.byte 0
PP_PITCH:			.word 0
PP_ACTIVE:			.byte 0