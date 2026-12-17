# Back to the PET (shiru8bit, 2023), Neo6502 port.
#
#   make            everything into out/: copy that onto the USB stick
#   make disk       and onto the PC link's disk image (DISK=)
#   make serve      and offer it to the WiFi FETCH (SERVE=)
#
# The PET's character ROM is not included: give your own copy of
# characters-2.901447-10.bin as CHARROM=.

OUT     = out
CHARROM ?= ../../roms/pet/characters-2.901447-10.bin
DISK    ?= ../../neolink/neodisk.img

HIGH2   = e_scroll e_matrix e_timeline
HIGH1   = e_title e_floor e_maze e_checkers e_checkmate
NORMAL  = e_petflip e_waves e_greets e_morph e_bump e_voice e_noise
SCENES  = $(HIGH2) $(HIGH1) $(NORMAL)
MUSIC   = $(foreach n,0 1 2 3 4 5 6 7,$(OUT)/music_$(n).pm2.zx02)

BASESRC = base.s neo.s shared.s zx02-small.s petplayp.s e_fade.s

all: $(OUT)/b2pbase.bin $(SCENES:%=$(OUT)/%.bin) $(MUSIC) $(OUT)/b2pchar.bin $(OUT)/b2p.fs

$(OUT):
	mkdir -p $(OUT)

$(OUT)/b2pbase.bin: $(BASESRC) base.cfg | $(OUT)
	echo '	.include "base.s"' > $(OUT)/b2pbase.s
	ca65 -I . -o $(OUT)/b2pbase.o $(OUT)/b2pbase.s
	ld65 -C base.cfg -o $@ -m $(OUT)/b2pbase.map -Ln $(OUT)/b2pbase.lbl $(OUT)/b2pbase.o

# A scene: the base again (not written out), then the scene
$(OUT)/%.bin: %.s $(BASESRC) scene.cfg res/voice_neo.bin | $(OUT)
	printf '\t.include "base.s"\n.segment "SCENE"\n\t.include "%s.s"\n' $* > $(OUT)/$*_main.s
	ca65 -I . -o $(OUT)/$*.o $(OUT)/$*_main.s
	ld65 -C scene.cfg -D __SCENE__=$(SCENE_$*) -o $@ $(OUT)/$*.o

$(foreach s,$(HIGH2),$(eval SCENE_$(s) = 0x7610))
$(foreach s,$(HIGH1),$(eval SCENE_$(s) = 0x6c00))
$(foreach s,$(NORMAL),$(eval SCENE_$(s) = 0x6450))

# The speech as the PET's CB2 gave it out: e_voice's play loop sent the
# inverse of each bit, except that bit 5's always came out low; up to the
# stop byte, $a1.
res/voice_neo.bin: res/voice.bin
	python3 -c "import sys; d=open(sys.argv[1],'rb').read(); d=d[:d.index(0xa1)]; open(sys.argv[2],'wb').write(bytes((~b) & 0xdf for b in d))" $< $@

$(OUT)/music_%.pm2.zx02: res/music_%.pm2.zx02 | $(OUT)
	cp $< $@

$(OUT)/b2pchar.bin: | $(OUT)
	@test -f "$(CHARROM)" || { echo "Needs the PET character ROM: make CHARROM=path/to/characters-2.901447-10.bin"; exit 1; }
	cp "$(CHARROM)" $@

$(OUT)/b2p.fs: b2p.fs | $(OUT)
	cp $< $@

disk: all
	for f in $(OUT)/*.bin $(OUT)/*.zx02 $(OUT)/b2p.fs; do mcopy -o -i $(DISK) $$f ::; done

clean:
	rm -rf $(OUT) res/voice_neo.bin

.PHONY: all disk clean

# Offer it on the local file server (neo-serve), for the WiFi FETCH
SERVE   ?= ../../neo-serve/files
serve: all
	for f in $(OUT)/*.bin $(OUT)/*.zx02 $(OUT)/b2p.fs b2pget.fs; do ln -sf $(abspath $$f) $(SERVE)/; done
	for f in forth/*.fs res/*.bin res/*.zx02 b2pdev.fs; do ln -sf $(abspath $$f) $(SERVE)/; done
.PHONY: serve
