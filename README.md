# Back to the PET — Neo6502 port

A port of the Commodore PET 4032 demo *Back to the PET* to the Olimex
Neo6502 and Neo6502kbd, run from Tali Forth 2.

The original demo (code, graphics and music) is by **shiru8bit**
(<http://shiru.untergrund.net/>). All of the work this port rests on is
theirs; what follows is only the business of moving it to another machine.

The Neo6502 port is by **beniacm**, written with **Claude Opus 5.5**.

It can also be built on the Neo6502 itself, by Tali Forth: `forth/` has the
demo's sources as Forth for a 65C02 meta assembler written in Forth, and
`fload b2pbuild.fs` assembles all of it (in about five minutes) and runs it.
See *Building on the Neo6502*.

`video/` makes a video of it running on a Neo6502kbd, from power-on to the
demo and back to the Forth prompt: picture from the board's HDMI, sound from
the emulator (the board has no HDMI audio), put in step as described under
*The video*.

## What it needs

- A Neo6502 or Neo6502kbd with a USB stick, and firmware from the
  `usb-serial` branch of <https://github.com/beniacm/neo6502-firmware>: the
  demo uses four things that firmware adds (see *How it maps*).
- Tali Forth 2 for the Neo6502 (`taliforth-neo6502.neo`, v1.3 or later) from
  <https://github.com/beniacm/TaliForth2/releases>, with
  `examples/neo6502/neo-more.fs` from the same repository loaded (the
  example `autoexec.fs` can do that).
- To build: cc65 (`ca65`, `ld65`), GNU make and Python 3.
- **The PET's character ROM, which is not included**: your own copy of
  `characters-2.901447-10.bin` (the PET 4032 business/graphics character
  set, 2KB).

## Building and running

    make CHARROM=path/to/characters-2.901447-10.bin

puts everything into `out/`: the base program, fifteen scenes, eight music
parts, the character set and `b2p.fs`. Copy those onto the stick, start Tali
and type

    fload b2p.fs back-to-the-pet

The demo runs through and ends on its last scene until a key is pressed,
then gives the prompt back. With an ESP32 as WiFi adapter (see Tali's
`examples/neo6502`), `make serve SERVE=folder` offers the files to a file
server and `fetch b2pget.fs fload b2pget.fs` gets them all onto the stick.

## Building on the Neo6502

The same binaries, byte for byte, can be made on the Neo6502 by Tali Forth,
with no PC tools. `forth/asm.fs` is a two-pass 65C02 assembler in Forth, and
Forth is its macro language: a label is a word, an expression is Forth, a
`.repeat` is a `DO LOOP`. `forth/base.fs` and `forth/e_*.fs` are the demo's
ca65 sources turned into Forth by `tools/s2fs.py`, line for line with their
comments; `forth/b2pbuild.fs` assembles the base and each scene in turn,
saves them to the stick, forgets the assembler and runs the demo.

Onto the stick, in one folder, go:

- `forth/*.fs` and `b2p.fs`;
- the data files: `res/*.bin` and `res/music_*.pm2.zx02`;
- `b2pchar.bin`, the character set made from your own ROM
  (`make out/b2pchar.bin CHARROM=...`).

Then, in Tali (with `neo-more.fs` loaded):

    fload b2pbuild.fs

It prints each file and how long it took, about five minutes in all on a
Neo6502kbd, and starts the demo. With the WiFi adapter, `make serve` also
offers these files, and `fetch b2pdev.fs fload b2pdev.fs` gets them all.
Type `-wifi` before `fload b2pbuild.fs`: the build needs the memory that
`wifi.fs` takes, and says so if it is still loaded.

Tali Forth v1.4 (<https://github.com/beniacm/TaliForth2/releases/tag/neo6502-v1.4>)
builds it about twice as fast as v1.3: it reads a number without first
looking for it among the dictionary's words, and the assembler has some
1900 labels. v1.3 builds the same files, more slowly. v1.4 also has the
firmware this demo needs.

To make `forth/` again from the `.s` files:

    python3 tools/s2fs.py tools/taliwords.txt forth

## How it is put together

The PET demo is one program: a base (music player, unpacker, shared code)
and fifteen packed scenes, each unpacked over the last. Here Tali Forth is
the loader: `b2p.fs` loads the base to `$8400`, then each scene and music
part from the stick as its turn comes, and calls into the base through a
jump table at `$8400`. The scenes are the PET sources, assembled for the
addresses the PET used (`$6450`, `$6C00`, `$7610`), with the screen still at
`$8000`.

| Address | What |
|---------|------|
| `$6450`-`$7FFF` | the scene (and the packed music part, while it unpacks) |
| `$8000`-`$83E7` | the PET screen, 40x25 |
| `$8400`-`$94FF` | the base: jump table, player, unpacker, Neo glue |
| `$9600`-`$9DFF` | the character set |
| `$9E00`- | Tali Forth |

Zero page: Tali has `$00`-`$7F`, the demo `$80`-`$EF`.

### How it maps

| PET | Neo6502 |
|-----|---------|
| screen at `$8000`, character ROM | the firmware's PET text screen (graphics 68), drawn from `$8000` with the character set at `$9600` |
| 60Hz jiffy interrupt | a frame interrupt (system 12): the firmware raises the 6502's IRQ every frame |
| CB2 sound from the VIA shift register | retro sound (sound 9): an 8-bit pattern shifted out at a bit time in microseconds |
| VIA timer 1 interrupts toggling CB2 (low notes) | the same pattern register, at the timer's bit time |
| e_voice's 1-bit speech, e_noise's noise | retro sound's stream: bytes from 6502 memory, shifted out at a set rate |
| a 1MHz 6502 | a faster one, held to the PET's speed (below) |

The music player (`petplayp.s`) runs unchanged from the frame interrupt;
only the lines that wrote the VIA now write the retro sound registers.

### Timing

Effects were written for a 1MHz PET, where many of them take most of a frame
or more; the Neo's 6502 is several times faster, so left alone they run ahead
of the music. The firmware counts the cycles the 6502 runs and keeps a
microsecond clock (system 13). `wait_frame` waits until as much time has
passed as the PET would have needed for the cycles run since the last frame,
plus what the PET lost to its own interrupts (the jiffy, and timer 1 at the
rate of the note playing), then for the next frame, as on the PET. Each
scene also starts as late as it would have on the PET, which spent time
unpacking it: `tools/split.py` finds the packed scenes in the original
program and `tools/zx02time.py` counts the unpacker's cycles.

On the board and in the emulator, the pictures stay within a few frames of
each other, and every music part starts within a few frames of the other
(up to 12 by the end). The exception is the end of e_greets, which runs at
the edge of a frame: there they part by up to a second, and meet again when
the next scene waits for the music. A run in an emulator built with its
6502 at 1MHz (`-DCYCLE_RATE=1000000`) keeps the same pace, falling behind by
up to 18 frames, as it also pays for the port's own interrupt code at 1MHz.

### Aspect

The Neo's pixels are square and the PET text screen fills 320x200 of its
320x240. The PET's tube was 4:3 with taller pixels, so the picture here is
about a sixth flatter than on a PET.

## The video

`video/` has what made it:

- `hdmi.sh` captures the board from HDMI (a USB capture card) while the
  PC link (`neolink.py` from the firmware's `pclink/`) resets it and types.
- `record.sh` records the same in the emulator, a frame at a time
  (`record:` option): picture and sound, 735 samples to each frame.
- `b2p-times` lists the frame on which each music part and scene started.
  `sync.py` takes both lists, finds where the demo began in each video
  (`align.py` matches the pictures), and puts each music part of the
  emulator's sound where it started on the board. `mix.sh` encodes it.

For the video of the build: `CMD="fload b2pbuild.fs" LEN=545 ./hdmi.sh`
types that instead, and `FAST="from to seconds" ./mix.sh` plays board
frames *from* to *to* (the build: no sound yet) in that many seconds.

## Files

    b2p.fs              the Forth side: loading, scene order, music parts
    b2pget.fs           fetch every file over WiFi
    b2pdev.fs           fetch the Forth sources and data over WiFi
    forth/asm.fs        the 65C02 meta assembler, in Forth
    forth/b2pbuild.fs   build everything on the Neo6502, then run it
    forth/*.fs          the demo's sources as Forth (made by tools/s2fs.py)
    base.s, base.cfg    the base, at $8400
    neo.s               jump table and the Neo glue: screen, sound, IRQ, pacing
    shared.s            the PET's shared code (wait_frame, markers, ...)
    petplayp.s          the music player
    zx02-small.s        the ZX02 unpacker
    e_*.s, scene.cfg    the fifteen effects, from the PET sources
    res/                graphics, music and speech, from the PET release
    tools/              scene unpack timing, from the original program;
                        s2fs.py, the ca65-to-Forth converter, with the
                        list of Tali's words and of the 65C02 opcodes
    video/              capture, recording and mixing

## Credits

- **shiru8bit**: the original PET demo, and everything that makes it worth
  porting: <http://shiru.untergrund.net/>
- **beniacm**: the Neo6502 port, written with Claude Opus 5.5.
- **Daniel Serpell**: ZX02, the compressor the original used and this still
  unpacks with, itself based on Einar Saukas's ZX0.
- **Scot W. Stevenson, Sam Colwell, Patrick Surry and others**: Tali Forth 2,
  whose assembler's mnemonics `asm.fs` uses.
- **Paul Robson** and Olimex: the Neo6502 and its firmware.
