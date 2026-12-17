#!/bin/bash
# hdmi.sh: the same run on the real board over the PC link, captured from its
# HDMI (640x480, 60 frames a second, lossless) into board.mkv
set -u
# Needs the PC link (neolink.py serve, from the firmware's pclink/) with the
# demo on its disk image, and a capture card at $VIDEO.
L="python3 ${NEOLINK:?neolink.py, from neo6502-firmware/pclink}"
VIDEO=${VIDEO:-/dev/video0}
HERE=$(cd $(dirname $0) && pwd)
rm -f $HERE/board.mkv
$L reset > /dev/null                           # power-on, Tali, autoexec
sleep 0.3                                      # the capture card keeps the old picture
ffmpeg -hide_banner -loglevel error -y -f v4l2 -input_format yuyv422 -video_size 640x480 \
       -framerate 60 -i $VIDEO -c:v ffv1 $HERE/board.mkv < /dev/null &
ff=$!                                          # unless it starts after the reset
sleep 9
typeit() { local s="$1" i; for ((i=0; i<${#s}; i++)); do $L type -n "${s:i:1}"; sleep 0.05; done; $L key enter; }
# CMD="fload b2pbuild.fs" LEN=545: build it on the Neo first (about 5 minutes)
typeit "${CMD:-fload b2p.fs back-to-the-pet}"
sleep ${LEN:-235}
$L key space
sleep 2
typeit "2 3 + ."
sleep 5
kill -INT $ff; wait $ff
$L type "page b2p-times"                       # when the music and scenes started
sleep 2
$L shot $HERE/board-log.png > /dev/null
ls -l $HERE/board.mkv
