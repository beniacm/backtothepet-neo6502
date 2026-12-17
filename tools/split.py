"""split.py back2pet.prg build_dir [out.fs]

Finds each packed scene in the PET program (the original release), checks it
against the scene assembled from source for the PET, and prints the 6502
cycles the PET spent unpacking it. With out.fs, writes those as Forth
constants for b2p.fs, which makes each scene start as late as on the PET.
"""
import sys
sys.path.insert(0, __file__.rsplit('/', 1)[0])
from zx02time import unpack

prg = open(sys.argv[1], 'rb').read()[2:]           # loaded at $0401
order = ['e_noise', 'e_voice', 'e_bump', 'music_7', 'e_morph', 'music_6', 'e_greets',
         'music_5', 'e_waves', 'e_petflip', 'music_4', 'e_checkmate', 'e_checkers',
         'music_3', 'e_maze', 'music_2', 'e_floor', 'e_title', 'music_1', 'e_timeline',
         'e_matrix', 'e_scroll', 'music_0']


def matches(name, at):
    try:
        out, n, cyc = unpack(prg, at)
    except (IndexError, ValueError):
        return None
    if name.startswith('e_'):
        ok = out == open('%s/%s.bin' % (sys.argv[2], name), 'rb').read()
    else:
        ok = prg[at:at + n] == open('res/%s.pm2.zx02' % name, 'rb').read()
    return (out, n, cyc) if ok else None


pos = prg.index(bytes(1470)) + 1470                 # after music_data, .res 1470
times = {}
for name in order:
    for skip in range(16):                          # a pad byte here and there
        r = matches(name, pos + skip)
        if r:
            break
    else:
        sys.exit('%s not found after %d' % (name, pos))
    pos += skip
    out, n, cyc = r
    times[name] = cyc
    print('%-12s at %5d packed %5d unpacked %5d cycles %7d' % (name, pos, n, len(out), cyc))
    pos += n

if len(sys.argv) > 3:
    with open(sys.argv[3], 'w') as f:
        f.write('\\ What the PET took to unpack each scene, in 16 cycle units\n')
        f.write('\\ (tools/split.py, from the released back2pet.prg)\n')
        for name in order:
            if name.startswith('e_'):
                f.write('%5d constant %s-unpack\n' % (round(times[name] / 16), name.replace('_', '-')))
