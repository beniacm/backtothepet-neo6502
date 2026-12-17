#!/bin/bash
# record.sh: Back to the PET in the Neo6502 emulator, from power-on to the demo
# and back to Tali's prompt, recorded frame by frame (picture and sound in
# step) and made into back2pet-neo6502.mp4 (1440x1080, 4:3 as the Neo's HDMI).
#
# Needs: the emulator (EMU=, neo6502-firmware/bin/neo), Xvfb, ffmpeg,
# python-xlib for drive.py; a storage folder (STORE=) with Tali
# (autoexec.neo), an autoexec.fs that loads neo-more.fs, and the demo (out/*).
# Made for the video's sound; sync.py puts it in step with hdmi.sh's picture.
set -eu
HERE=$(cd $(dirname $0) && pwd)
EMU=${EMU:?the emulator: neo6502-firmware/bin/neo}
DRIVE="python3 $HERE/drive.py"                 # needs python-xlib
STORE=${STORE:?a storage folder: Tali, autoexec.fs, neo-more.fs and out/*}
OUT=${OUT:-$HERE/rec}
export DISPLAY=${XD:-:96}
pgrep -f "Xvfb $DISPLAY " >/dev/null || { Xvfb $DISPLAY -screen 0 1280x1024x24 >/dev/null 2>&1 & sleep 1; }

rm -f $OUT.rgb $OUT.pcm $OUT.mkv
mkfifo $OUT.rgb
ffmpeg -hide_banner -loglevel error -y -f rawvideo -pix_fmt rgb24 -s 320x240 -r 60 \
       -i $OUT.rgb -c:v ffv1 $OUT.mkv &
ff=$!
SDL_AUDIO_DRIVER=dummy $EMU path:$STORE keys record:$OUT > $HERE/emu.log 2>&1 &
emu=$!

sleep 6                                        # power-on, Tali, autoexec
$DRIVE type "fload b2p.fs back-to-the-pet" 90
sleep ${LEN:-235}                              # the demo, and a while of the end
$DRIVE key space
sleep 2
$DRIVE type "2 3 + ." 90                      # back at the prompt
sleep 5
$DRIVE type "page b2p-times" 30                # when the music and scenes started
sleep 2
import -window root $OUT-log.png
kill $emu; wait $ff || true
rm -f $OUT.rgb

# 4x, sharp, in a 1440x1080 frame; the sound beside it
ffmpeg -hide_banner -loglevel error -y -i $OUT.mkv -f s16le -ar 44100 -ac 1 -i $OUT.pcm \
       -vf "scale=1280:960:flags=neighbor,pad=1440:1080:80:60" \
       -c:v libx264 -preset slow -crf 14 -pix_fmt yuv420p -r 60 \
       -c:a aac -b:a 192k -shortest $OUT.mp4
ls -l $OUT.mp4
