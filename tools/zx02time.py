"""zx02time.py - the PET's zx02 unpacking, step by step as zx02-small.s does it.

Decodes zx02 data exactly as the 6502 routine does (it is the definition of
the format here) and counts the 6502 cycles it takes, to give the Neo6502
port the time the PET spent unpacking each scene.

    python3 zx02time.py split back2pet.prg   the packed scenes in the PET program
"""
import sys


def unpack(data, start=0):
    """Returns (output bytes, packed length, cycles)."""
    src = start
    out = bytearray()
    cyc = 2 + 7 * (4 + 4 + 2 + 3) - 1           # ldy #7, copy_init loop
    offset = 0
    bitr = 0x80
    state = 'literal'

    def get_byte():
        nonlocal src, cyc
        b = data[src]
        src += 1
        cyc += 5 + 5 + 3 + 6                      # lda (),y inc zp bne(taken) rts
        return b

    def get_elias(x=1, from_skip=False, carry=None):
        """elias reading; returns X (value). from_skip: entered at elias_skip1 with carry."""
        nonlocal bitr, cyc
        a = x
        c = carry
        if not from_skip:
            cyc += 2 + 3                          # ldx #1, bne elias_start
            # elias_start
            cyc += 5                              # asl zp
            c = bitr >> 7
            bitr = (bitr << 1) & 0xff
            cyc += 2
            if bitr == 0:
                b = get_byte()
                cyc += 6                          # jsr get_byte
                c, a = b >> 7, ((b << 1) | 1) & 0xff
                bitr = a
                cyc += 2 + 3                      # rol a, sta bitr
            else:
                cyc += 1
        while True:
            # elias_skip1: txa, bcs elias_get
            a = x
            cyc += 2 + 2
            if not c:
                cyc += 6                          # rts
                return x
            cyc += 1
            # elias_get: asl bitr, rol a, tax
            cyc += 5
            c2 = bitr >> 7
            bitr = (bitr << 1) & 0xff
            a = ((a << 1) | c2) & 0xff
            x = a
            cyc += 2 + 2
            # elias_start
            cyc += 5
            c = bitr >> 7
            bitr = (bitr << 1) & 0xff
            cyc += 2
            if bitr == 0:
                b = get_byte()
                cyc += 6
                c, a = b >> 7, ((b << 1) | 1) & 0xff
                bitr = a
                cyc += 2 + 3
            else:
                cyc += 1

    def put_byte(v, x):
        nonlocal cyc
        out.append(v)
        cyc += 6 + 6 + 5 + 3 + 2 + 6              # jsr sta inc bne dex rts
        return (x - 1) & 0xff

    def copy(n):
        """dzx0s_copy with X = n (0 = 256)."""
        nonlocal cyc
        cyc += 3 + 3 + 3 + 3 + 3 + 3              # pntr = dst - offset - 1
        p = len(out) - offset - 1
        x = n
        while True:
            v = out[p]
            p += 1
            cyc += 5 + 5 + 3 + 6                  # lda (),y inc bne jsr
            x = put_byte(v, x)
            cyc += 3                              # bne cop1
            if x == 0:
                cyc -= 1
                return

    while True:
        if state == 'literal':
            cyc += 6                              # jsr get_elias
            x = get_elias()
            while True:
                cyc += 6
                v = get_byte()
                cyc += 6
                x = put_byte(v, x)
                cyc += 3
                if x == 0:
                    cyc -= 1
                    break
            cyc += 5 + 2                          # asl bitr, bcs
            c = bitr >> 7
            bitr = (bitr << 1) & 0xff
            if c:
                cyc += 1
                state = 'new'
                continue
            cyc += 6
            x = get_elias()
            copy(x)
            cyc += 5 + 2
            c = bitr >> 7
            bitr = (bitr << 1) & 0xff
            if not c:
                cyc += 1
                state = 'literal'
                continue
            state = 'new'
        if state == 'new':
            cyc += 6
            x = get_elias()
            cyc += 2
            if x == 0 or x == 256:
                cyc += 1 + 6                      # beq exit, rts
                return bytes(out), src - start, cyc
            x -= 1
            cyc += 2 + 2 + 2 + 4                  # dex txa lsr sta
            hi = x >> 1
            cyc += 6
            lo = get_byte()
            cyc += 2 + 3                          # ror a, sta
            c = lo & 1
            offset = (hi << 8) | ((lo >> 1) | ((x & 1) << 7))
            cyc += 2 + 6                          # ldx #1, jsr elias_skip1
            x = get_elias(1, True, c)
            x = (x + 1) & 0xff
            cyc += 2 + 3                          # inx, bcc
            copy(x)
            cyc += 5 + 2
            c = bitr >> 7
            bitr = (bitr << 1) & 0xff
            state = 'new' if c else 'literal'
            if not c:
                cyc += 1


if __name__ == '__main__':
    if sys.argv[1] == 'unpack':
        d = open(sys.argv[2], 'rb').read()
        o, n, c = unpack(d)
        print(len(o), n, len(d), c)
