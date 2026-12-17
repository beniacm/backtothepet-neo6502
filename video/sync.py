"""sync.py: where each sound of the emulator's run goes in the board's video.

Both runs log, in frame interrupts since the demo began, when each music
part (m) and scene (s) started (b2p-times; written to emu.log and board.log
as copied from the screen). The emulator's recording has one frame and 735
samples per frame interrupt, so its sound is cut at those events and each
piece is put at the same event in the board's video. Each piece keeps its
sound on its own frames; the cuts come where the music had stopped.

Where the demo began in each video:
  emulator: its sound starts with music part 0 (m, the second event);
  board: the pictures, matched against the emulator's scene by scene.
"""
import os, subprocess, sys
import numpy as np
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'align.py')).read().split('emu, en = cells')[0])

def log(path):
    return [(w[0], int(w[1:])) for w in open(path).read().split()]

E, B = log('emu.log'), log('board.log')
assert [t for t, _ in E] == [t for t, _ in B]

pcm = np.fromfile('emu.pcm', np.int16)
loud = np.nonzero(np.abs(pcm) > 2000)[0][0] // 735     # the first frame of music
e0 = loud - E[1][1]
print('emulator: the demo began at frame', e0)

emu, _ = cells('emu.mkv', 'crop=320:200:0:20')
board, _ = cells('board.mkv', 'fps=60,crop=640:400:0:40')

# Roughly first: the longest scene, looked for in the whole board video
# (the demo begins minutes in when the Neo built it first)
scenes = [i for i, (t, f) in enumerate(E) if t == 's' and i + 1 < len(E)]
i = max(scenes, key=lambda i: E[i + 1][1] - E[i][1])
lo, hi = e0 + E[i][1] + 30, e0 + E[i + 1][1] - 30
rough = max(range(-400, len(board), 10), key=lambda o: match(emu, board, o, lo, hi))
print('roughly: pictures %d frames apart' % rough)

# For each scene that is long enough: board frame - emulator frame there,
# less the log's difference, is where the board's demo began less e0.
est = []
for i, (t, f) in enumerate(E):
    if t != 's' or i + 1 >= len(E):
        continue
    lo, hi = e0 + f + 30, e0 + E[i + 1][1] - 30
    if hi - lo < 120:
        continue
    o = max(range(rough - 600, rough + 600), key=lambda o: match(emu, board, o, lo, hi))
    m = match(emu, board, o, lo, hi)
    d = B[i][1] - f
    print('scene at %5d: pictures %4d frames apart (match %.2f), log %+d -> %d' % (f, o, m, d, o - d))
    if m > 0.8:
        est.append(o - d)
b0 = e0 + int(np.median(est))
print('board: the demo began at frame', b0, '(from', est, ')')
open('demo-start.txt', 'w').write('%d\n' % b0)              # for mix.sh's FAST

# The pieces: from each music or sound start to the next
starts = [i for i, (t, f) in enumerate(E) if t == 'm' or i >= len(E) - 2]   # + e_voice, e_noise
with open('pieces.txt', 'w') as out:
    for n, i in enumerate(starts):
        a = (e0 + E[i][1]) * 735
        z = (e0 + E[starts[n + 1]][1]) * 735 if n + 1 < len(starts) else len(pcm)
        at = (b0 + B[i][1]) * 735
        out.write('%d %d %d\n' % (a, z, at))
        print('piece %d: emulator frames %d-%d at board frame %d (%+d)' %
              (n, a // 735, z // 735, at // 735, at // 735 - a // 735))

# e_noise lasts until a key, pressed at another moment in each run: its
# sound ends where the board's picture leaves it (the screen is cleared).
_, bn = cells('board.mkv', 'fps=60,crop=640:400:0:40')
noise = b0 + B[-1][1]
end = noise + np.nonzero(bn[noise:] / bn.max() > 0.3)[0][-1] + 1
print('before the demo the emulator is silent: peak %d' % np.abs(pcm[:e0 * 735]).max())
print('board: e_noise ends at frame', end)

out = np.zeros(len(bn) * 735, np.int16)
for a, z, at in (map(int, l.split()) for l in open('pieces.txt')):
    piece = pcm[a:z][:max(0, end * 735 - at)]
    out[at:at + len(piece)] = piece[:len(out) - at]
fade = 220                                              # 5ms, where e_noise is cut
out[end * 735 - fade:end * 735] = (out[end * 735 - fade:end * 735] * np.linspace(1, 0, fade)).astype(np.int16)
out.tofile('mix.pcm')
print('mix.pcm: %d frames of sound for %d frames of picture' % (len(out) // 735, len(bn)))
