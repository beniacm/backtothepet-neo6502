#!/bin/bash
# mix.sh: the board's HDMI picture (board.mkv, from hdmi.sh) with the sound
# sync.py put together from the emulator's run (mix.pcm, 735 samples a
# frame from the board video's first frame) into back2pet-neo6502.mp4.
#
# FAST="from to seconds" plays board frames from..to in that many seconds
# (the build, for CMD="fload b2pbuild.fs"; silent: the demo had not begun).
set -eu
HERE=$(cd $(dirname $0) && pwd)
OUT=${OUT:-$HERE/back2pet-neo6502.mp4}
# The board's 640x480 is the Neo's 320x240 doubled: 4x more (sharp), then
# down to 1440x1080 (4:3 at 1080p) so every pixel comes out the same size.
SCALE="scale=2560:1920:flags=neighbor,scale=1440:1080:flags=area,format=yuv420p"
if [ -z "${FAST:-}" ]; then
  FILTER="[0:v]setpts=PTS-STARTPTS,fps=60,$SCALE[v];[1:a]anull[a]"
else
  read A B S <<< "$FAST"
  X=$(python3 -c "print(round(($B - $A) / 60 / $S))")       # how much faster
  LABEL="drawtext=fontfile=/usr/share/fonts/truetype/dejavu/DejaVuSansMono.ttf:fontsize=30:fontcolor=white:box=1:boxcolor=black@0.6:boxborderw=12:x=w-tw-30:y=h-th-24:text='building on the Neo6502  ${X}x'"
  FILTER="[0:v]setpts=PTS-STARTPTS,fps=60,split=3[v1][v2][v3];
    [v1]trim=end_frame=$A,setpts=PTS-STARTPTS,$SCALE[a1];
    [v2]trim=start_frame=$A:end_frame=$B,setpts=(PTS-STARTPTS)*$S*60/($B-$A),fps=60,$SCALE,$LABEL[a2];
    [v3]trim=start_frame=$B,setpts=PTS-STARTPTS,$SCALE[a3];
    [a1][a2][a3]concat=n=3:v=1:a=0[v];
    [1:a]asplit=2[s1][s3];
    [s1]atrim=end_sample=$((A * 735)),asetpts=PTS-STARTPTS[b1];
    aevalsrc=0:d=$S:s=44100:c=mono[b2];
    [s3]atrim=start_sample=$((B * 735)),asetpts=PTS-STARTPTS[b3];
    [b1][b2][b3]concat=n=3:v=0:a=1[a]"
fi
ffmpeg -hide_banner -loglevel error -y -i $HERE/board.mkv -f s16le -ar 44100 -ac 1 -i $HERE/mix.pcm \
       -filter_complex "$FILTER" -map "[v]" -map "[a]" -c:v libx264 -preset slow -crf 16 -r 60 \
       -c:a aac -b:a 192k -ac 2 -movflags +faststart $OUT
ls -l $OUT
