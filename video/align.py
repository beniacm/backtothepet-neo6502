"""align.py emu.mkv board.mkv: how the board's capture lines up with the
emulator's recording, frame by frame.

Both are cut down to the PET screen in 40x25 cells (one per character), so
the two pictures compare however their colours differ. Prints the offset
that matches best over the whole run (board frame = emulator frame + offset)
and then, window by window, the best offset there and how well it matches:
if the offset stays put, one shift of the sound keeps it in sync throughout.
"""
import subprocess
import sys
import numpy as np


def cells(path, crop):
    raw = subprocess.run(['ffmpeg', '-v', 'error', '-i', path, '-vf',
                          '%s,scale=40:25:flags=area,format=gray' % crop,
                          '-f', 'rawvideo', '-'], capture_output=True, check=True).stdout
    v = np.frombuffer(raw, np.uint8).reshape(-1, 25 * 40).astype(np.float32)
    v -= v.mean(axis=1, keepdims=True)                    # per frame: shape, not level
    n = np.linalg.norm(v, axis=1, keepdims=True)
    return v / np.maximum(n, 1e-3), n[:, 0]


def match(a, b, off, lo, hi):
    """Mean similarity of emulator frames lo..hi with board frames + off."""
    i = np.arange(lo, hi)
    j = i + off
    ok = (j >= 0) & (j < len(b))
    if ok.sum() < (hi - lo) // 2:
        return -1
    return float((a[i[ok]] * b[j[ok]]).sum(axis=1).mean())


emu, en = cells(sys.argv[1], 'crop=320:200:0:20')
board, bn = cells(sys.argv[2], 'fps=60,crop=640:400:0:40')   # a frame the card dropped is repeated
print('frames: emulator %d, board %d' % (len(emu), len(board)))

busy = np.where(en > en.max() * 0.2)[0]                   # frames with something on screen
lo, hi = busy[0], min(len(emu), busy[-1])
best = max(range(-3000, 3000, 2), key=lambda o: match(emu, board, o, lo, hi))
best = max(range(best - 3, best + 4), key=lambda o: match(emu, board, o, lo, hi))
print('whole run: offset %d frames (%.3f s), match %.3f' % (best, best / 60, match(emu, board, best, lo, hi)))

W = 600
print(' emulator time   best offset  match   match at whole-run offset')
for s in range(lo, hi - W, W):
    o = max(range(best - 120, best + 121), key=lambda o: match(emu, board, o, s, s + W))
    print('  %6.1f s       %6d       %.3f   %.3f' % (s / 60, o, match(emu, board, o, s, s + W),
                                                    match(emu, board, best, s, s + W)))
