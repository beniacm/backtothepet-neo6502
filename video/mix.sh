#!/bin/bash
# mix.sh: the board's HDMI picture (board.mkv, from hdmi.sh) with the sound
# sync.py put together from the emulator's run (mix.pcm, 735 samples a
# frame from the board video's first frame) into back2pet-neo6502.mp4.
set -eu
HERE=$(cd $(dirname $0) && pwd)
# The board's 640x480 is the Neo's 320x240 doubled: 4x more (sharp), then
# down to 1440x1080 (4:3 at 1080p) so every pixel comes out the same size.
ffmpeg -hide_banner -loglevel error -y -i $HERE/board.mkv -f s16le -ar 44100 -ac 1 -i $HERE/mix.pcm \
       -filter_complex "[0:v]setpts=PTS-STARTPTS,fps=60,scale=2560:1920:flags=neighbor,scale=1440:1080:flags=area,format=yuv420p[v]" \
       -map "[v]" -map 1:a -c:v libx264 -preset slow -crf 16 -r 60 \
       -c:a aac -b:a 192k -ac 2 -movflags +faststart $HERE/back2pet-neo6502.mp4
ls -l $HERE/back2pet-neo6502.mp4
