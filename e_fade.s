RAND_TABLE=SCREEN-256

e_fade:

	jsr e_fade_init

	lda #64
	sta <Z_CNT
	
@fade:

	jsr wait_frame
	jsr e_fade_frame
	dec <Z_CNT
	bne @fade

	rts
	
	
	
e_fade_init:

	ldx #0
	
@fill:

	jsr rand8
	and #7
	adc #4
	sta RAND_TABLE,x
	inx
	bne @fill
	
	rts
	
	
	
e_fade_frame:

	ldy #0
	
@loop:

	.repeat 25,I
	ldx SCREEN+I*40,y
	lda chr_to_density,x
	beq :++
	sbc RAND_TABLE,y
	bcs :+
	lda #0
:
	tax
	lda density_to_chr,x
	sta SCREEN+I*40,y
:
	.endrepeat
	
	iny
	cpy #40
	beq :+
	jmp @loop
:

	rts