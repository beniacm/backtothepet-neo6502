"""s2fs.py: the ca65 sources of the demo into Forth for forth/asm.fs.

    python3 tools/s2fs.py taliwords.txt out_dir

Each .s file becomes a .fs file, line for line, comments kept. Labels and
constants keep their names (lower case: Tali is case-insensitive), except
that a name Tali already has gets a ' at the end. Local labels (@x) and
anonymous ones (:, :+, :-) become names of their own, numbered so that every
name is unique across the base and all scenes (the base's labels stay
defined while the scenes are assembled). Expressions become Forth: <x is
"x lo", >x "x hi", a+b*2 "a b 2 * +". .repeat becomes a DO LOOP in a
:NONAME definition, and .if inside one an IF; other .ifs are decided here.

Zero page or absolute: as ca65 decides it. An operand is zero page if it is
a low byte (<x), a value known by then and below 256, or built only from
zero page labels and numbers. The build checks the result byte for byte.
"""
import os
import re
import sys

TALI = set(l.strip().lower() for l in open(sys.argv[1]) if l.strip())
OUT = sys.argv[2]
OPS = {}
for l in open(os.path.join(os.path.dirname(__file__), 'opcodes65c02.txt')):
    name, opc, ln = l.split()
    OPS[name] = int(opc, 16)
MNEMONICS = set(n.split('.')[0] for n in OPS)
ASMWORDS = set(OPS) | {'and', 'tc,', 'tw,', 'org', 'lo', 'hi', 'u/', 'seg>a', 'seg-org', 'use-seg',
                       'seg-start', 'seg-end', 'seg-close', 'l:', '=:', 'forward', 'db', 'dw',
                       'dd', 'ds', 'ds-fill', 'seg-load', '>load', 'loads', 'dstr', 'incbin', 'pass', 'there', 'writing', 'seg', 'segs'}
BRANCHES = {'bcc', 'bcs', 'beq', 'bmi', 'bne', 'bpl', 'bra', 'bvc', 'bvs'}

BASE = ['base.s', 'neo.s', 'shared.s', 'e_fade.s', 'zx02-small.s', 'petplayp.s']
SCENES = ['e_scroll', 'e_matrix', 'e_timeline', 'e_title', 'e_floor', 'e_maze',
          'e_checkers', 'e_checkmate', 'e_petflip', 'e_waves', 'e_greets', 'e_morph',
          'e_bump', 'e_voice', 'e_noise']
SEGMENTS = {'ZEROPAGE': 'zeropage', 'PETPLAY_ZP': 'petplay_zp', 'STARTUP': 'startup',
            'CODE': 'code', 'SCENE': 'scene'}
ZPSEGS = {'ZEROPAGE', 'PETPLAY_ZP'}


def fsname(path):
    return os.path.basename(path).replace('zx02-small', 'zx02').replace('.s', '.fs')


# ---------------------------------------------------------------- lexing

TOKEN = re.compile(r'''\s*(?:
    (?P<num>\$[0-9A-Fa-f]+|%[01]+|[0-9]+)
  | (?P<chr>'(?:[^'\\]|\\.)')
  | (?P<str>"[^"]*")
  | (?P<anon>:[+-]+)
  | (?P<id>@[A-Za-z0-9_]+|[A-Za-z_][A-Za-z0-9_]*)
  | (?P<op><<|>>|<>|<=|>=|&&|\|\||[-+*/&|^~<>=()!,#])
)''', re.X)


def lex(s):
    out, i = [], 0
    s = s.rstrip()
    while i < len(s):
        m = TOKEN.match(s, i)
        if not m or m.end() == i:
            raise SyntaxError('cannot read %r at %d' % (s, i))
        i = m.end()
        kind = m.lastgroup
        out.append((kind, m.group(kind)))
    return out


def strip_comment(line):
    q = None
    for i, c in enumerate(line):
        if q:
            if c == q:
                q = None
        elif c in '"\'':
            if c == "'" and i + 2 < len(line) and line[i + 2] == "'":
                q = c
            elif c == '"':
                q = c
        elif c == ';':
            return line[:i], line[i + 1:]
    return line, None


# ---------------------------------------------------------------- expressions

class P:
    """Precedence climbing over tokens; gives a tree."""
    BIN = [{'||'}, {'&&'}, {'=', '<>', '<', '>', '<=', '>='}, {'+', '-', '|'},
           {'*', '/', '&', '^', '<<', '>>'}]

    def __init__(self, toks):
        self.t, self.i = toks, 0

    def peek(self):
        return self.t[self.i] if self.i < len(self.t) else (None, None)

    def take(self):
        self.i += 1
        return self.t[self.i - 1]

    def expr(self, level=0):
        if level == len(self.BIN):
            return self.unary()
        left = self.expr(level + 1)
        while self.peek()[0] == 'op' and self.peek()[1] in self.BIN[level]:
            op = self.take()[1]
            left = ('bin', op, left, self.expr(level + 1))
        return left

    def unary(self):
        k, v = self.peek()
        if k == 'op' and v in '-+~<>!^':
            self.take()
            return ('un', v, self.unary())
        if k == 'op' and v == '*':            # the address of this instruction
            self.take()
            return ('pc',)
        if k == 'op' and v == '(':
            self.take()
            e = self.expr()
            assert self.take() == ('op', ')')
            return e
        self.take()
        if k == 'num':
            return ('num', v)
        if k == 'chr':
            return ('num', str(ord(v[1])))
        if k in ('id', 'anon'):
            return ('id', v)
        raise SyntaxError('unexpected %r' % (v,))


FORTH_OP = {'+': '+', '-': '-', '*': '*', '/': 'u/', '&': 'and', '|': 'or', '^': 'xor',
            '<<': 'lshift', '>>': 'rshift', '=': '=', '<>': '<>', '<': '<', '>': '>'}
FORTH_UN = {'-': 'negate', '~': 'invert', '<': 'lo', '>': 'hi'}


def numval(v):
    if v.startswith('$'):
        return int(v[1:], 16)
    if v.startswith('%'):
        return int(v[1:], 2)
    return int(v)


# ---------------------------------------------------------------- the conversion

def lines_of(path):
    """The file's lines, with each .repeat that defines labels unrolled: a
    label cannot be made while a DO LOOP runs, and every pass of a ca65
    .repeat has labels of its own. I becomes the number of the pass."""
    src = [l.rstrip('\n').rstrip('\r') for l in open(path)]
    out, i = [], 0
    while i < len(src):
        code = strip_comment(src[i])[0]
        m = re.match(r'\s*\.repeat\s+([^,]+)(?:,\s*(\w+))?', code)
        if m:
            j, depth = i + 1, 1
            while True:
                c = strip_comment(src[j])[0]
                depth += bool(re.match(r'\s*\.repeat', c)) - bool(re.match(r'\s*\.endrepeat', c))
                if depth == 0:
                    break
                j += 1
            body = src[i + 1:j]
            if any(re.match(r'\s*(?:@?\w+)?:(?![=+-])', strip_comment(l)[0]) for l in body):
                n = int(m.group(1).strip())
                var = m.group(2)
                out.append('; ' + src[i].strip() + ' (unrolled)')
                for k in range(n):
                    for l in body:
                        c, com = strip_comment(l)
                        if var:
                            c = re.sub(r'\b%s\b' % var, str(k), c)
                        out.append(c + (';' + com if com is not None else ''))
                out.append('; ' + src[j].strip())
                i = j + 1
                continue
        out.append(src[i])
        i += 1
    return out


class Conv:
    def __init__(self):
        self.consts = {}         # name -> value, when known
        self.zp = set()          # zero page labels and constants
        self.names = {}          # (file, scope, ca65 name) -> forth name
        self.used = set()        # forth names taken
        self.anon = 0
        self.defined = set()     # forth names defined so far, in assembly order
        self.reps = []           # the counters of the .repeats we are in
        self.repmax = {}         # and their largest values

    def unique(self, base):
        base = base.lower()
        name = base
        if name in TALI or name in ASMWORDS or name in self.used:
            name = base + "'"
            n = 2
            while name in self.used or name in TALI:
                name = '%s.%d' % (base, n)
                n += 1
        self.used.add(name)
        return name

    # Every file's labels first, so that forward references have names
    def scan(self, path, group):
        scope = None
        anons = []
        for n, raw in enumerate(lines_of(path)):
            code, _ = strip_comment(raw)
            for lab in self.labels_on(code):
                if lab == ':':
                    self.anon += 1
                    anons.append((n, ':%d' % self.anon))
                    self.used.add(':%d' % self.anon)
                elif lab.startswith('@'):
                    self.names[(group, scope, lab)] = self.unique(lab)
                else:
                    scope = lab
                    self.names[(group, None, lab)] = self.unique(lab)
            m = re.match(r'\s*([A-Za-z_][A-Za-z0-9_]*)\s*:?=\s*(.*)$', code)
            if m and not code.strip().startswith('.'):
                key = (group, None, m.group(1))
                if key not in self.names:
                    self.names[key] = self.unique(m.group(1))
            m = re.match(r'\s*\.define\s+([A-Za-z_][A-Za-z0-9_]*)\s+(.*)$', code)
            if m:
                self.names[(group, None, m.group(1))] = self.unique(m.group(1))
        return anons

    def labels_on(self, code):
        out = []
        while True:
            m = re.match(r'\s*((?:@[A-Za-z0-9_]+|[A-Za-z_][A-Za-z0-9_]*)|):(?![=+-])', code)
            if not m:
                return out
            out.append(m.group(1) or ':')
            code = code[m.end():]

    def ref(self, name, group, scope, line, anons):
        if name.startswith(':'):
            step = name.count('+') - name.count('-')
            after = [a for n, a in anons if n > line]
            before = [a for n, a in anons if n <= line]
            return after[step - 1] if step > 0 else before[step]
        if name.startswith('@'):
            return self.names[(group, scope, name)]
        for g in (group, 'base'):
            if (g, None, name) in self.names:
                return self.names[(g, None, name)]
        if name in self.reps:                 # a .repeat's counter
            return 'i' if name == self.reps[-1] else 'j'
        raise KeyError(name)

    def forth(self, e, r, big_ok=True):
        k = e[0]
        if k == 'num':
            if numval(e[1]) > 0xffff:
                return e[1] + '.'
            return e[1].lower()
        if k == 'id':
            return r(e[1])
        if k == 'pc':
            return 'there @'
        if k == 'un':
            if e[1] == '+':
                return self.forth(e[2], r)
            return '%s %s' % (self.forth(e[2], r), FORTH_UN[e[1]])
        op, a, b = e[1], e[2], e[3]
        if op == '/' and a[0] == 'num' and numval(a[1]) > 0xffff:
            return '%s %s um/mod nip' % (self.forth(a, r), self.forth(b, r))
        return '%s %s %s' % (self.forth(a, r), self.forth(b, r), FORTH_OP[op])

    def value(self, e, r):
        """The value if known now, else None."""
        k = e[0]
        if k == 'num':
            return numval(e[1])
        if k == 'id':
            if e[1] in self.reps:                 # a counter: its largest value
                return self.repmax[e[1]]
            return self.consts.get(r(e[1]))
        if k == 'pc':
            return None
        if k == 'un':
            v = self.value(e[2], r)
            if v is None:
                return None
            return {'-': -v, '+': v, '~': ~v & 0xffff, '<': v & 255, '>': (v >> 8) & 255,
                    '!': int(not v)}[e[1]]
        a, b = self.value(e[2], r), self.value(e[3], r)
        if a is None or b is None:
            return None
        op = e[1]
        return {'+': a + b, '-': a - b, '*': a * b, '/': a // b if b else 0, '&': a & b,
                '|': a | b, '^': a ^ b, '<<': a << b, '>>': a >> b, '=': int(a == b),
                '<>': int(a != b), '<': int(a < b), '>': int(a > b)}.get(op)

    def is_zp(self, e, r):
        if e[0] == 'un' and e[1] in '<>':
            return True
        v = self.value(e, r)
        if v is not None:
            return 0 <= v < 256
        return self.zp_only(e, r)

    def zp_only(self, e, r):
        k = e[0]
        if k == 'num':
            return True
        if k == 'id':
            v = self.value(e, r)
            return r(e[1]) in self.zp or (v is not None and 0 <= v < 256)
        if k == 'pc':
            return False
        if k == 'un':
            return self.zp_only(e[2], r)
        return e[1] in '+-' and self.zp_only(e[2], r) and self.zp_only(e[3], r)

    # ------------------------------------------------------------ one file
    def convert(self, path, group, anons, out, head=()):
        scope = None
        seg = None
        refs, defs, deflines = [], set(), {}
        body = list(head)
        rep = 0
        self.reps = []
        skip = []            # .if decided here: True while skipping
        for n, raw in enumerate(lines_of(path)):
            raw = raw.rstrip('\n').rstrip('\r')
            code, comment = strip_comment(raw)
            indent = re.match(r'\s*', raw).group(0).replace('\t', '  ')
            words = []

            def r(name):
                f = self.ref(name, group, scope, n, anons)
                if f not in self.defined and f not in ('i', 'j'):
                    refs.append((f, n))
                return f

            # .if / .else / .endif decided here, unless in a repeat
            m = re.match(r'\s*\.(if|else|endif)\b\s*(.*)$', code)
            if m and not rep:
                d = m.group(1)
                if d == 'if':
                    v = self.value(P(lex(m.group(2))).expr(), r)
                    assert v is not None, raw
                    skip.append(not v)
                elif d == 'else':
                    skip[-1] = not skip[-1]
                else:
                    skip.pop()
                body.append('%s\\ %s' % (indent, raw.strip()))
                continue
            if any(skip):
                body.append('%s\\ (not built) %s' % (indent, raw.strip()) if raw.strip() else '')
                continue

            for lab in self.labels_on(code):
                if lab == ':':
                    f = [a for k, a in anons if k == n][0]
                    anons_here = f
                    words.append('l: ' + f)
                else:
                    if not lab.startswith('@'):
                        scope = lab
                    f = self.ref(lab, group, scope, n, anons)
                    words.append('l: ' + f)
                    if seg in ZPSEGS:
                        self.zp.add(f)
                assert not rep, 'label in a repeat: ' + raw
                self.defined.add(f)
                defs.add(f)
                deflines[f] = n
                code = re.sub(r'^\s*((?:@[A-Za-z0-9_]+|[A-Za-z_][A-Za-z0-9_]*)|):', '', code, count=1)
            code = code.strip()

            if code:
                words += self.statement(code, r, seg, raw)
                m = re.match(r'([A-Za-z_][A-Za-z0-9_]*)\s*:?=', code)
                if m:
                    f = self.ref(m.group(1), group, scope, n, anons)
                    self.defined.add(f)
                    defs.add(f)
                    deflines[f] = n
                m = re.match(r'\.define\s+(\S+)', code)
                if m:
                    self.defined.add(self.ref(m.group(1), group, scope, n, anons))
                m = re.match(r'\.segment\s+"([A-Z_]+)"', code)
                if m:
                    seg = m.group(1)
                if code.startswith('.repeat'):
                    rep += 1
                    a = self.split_args(code[7:])
                    self.reps.append(a[1] if len(a) > 1 else None)
                    self.repmax[a[1] if len(a) > 1 else None] = self.value(P(lex(a[0])).expr(), r) - 1
                if code.startswith('.endrepeat'):
                    rep -= 1
                    self.reps.pop()
            line = indent + ' '.join(words)
            if comment is not None:
                line = (line + '  ' if words else line) + ('\\ ' + comment.strip()).rstrip()
            body.append(line.rstrip())
        fwd = []                     # used before they are defined
        for f, n in refs:
            if f not in fwd and deflines.get(f, n + 1) > n and not (f in deflines and deflines[f] == n):
                fwd.append(f)
        hdr = ['\\ %s - from %s by tools/s2fs.py' % (fsname(out), os.path.basename(path)), '']
        for i in range(0, len(fwd), 8):
            hdr.append('forward ' + ' '.join(fwd[i:i + 8]))
        if fwd:
            hdr.append('')
        text = '\n'.join(self.fold(l) for l in hdr + body) + '\n'
        open(os.path.join(OUT, fsname(out)), 'w').write(text)

    def fold(self, line):
        """fload reads 255 characters a line."""
        if len(line) < 200 or '\n' in line:
            return line
        code, _, comment = line.partition('\\')
        parts, cur = [], ''
        for w in re.findall(r's" [^"]*"|\S+', code):
            if len(cur) + len(w) > 150 and re.search(r'(db|dw|dd|dstr)$', cur):
                parts.append(cur)
                cur = ''
            cur = (cur + ' ' + w).strip()
        parts.append(cur)
        indent = re.match(r'\s*', line).group(0)
        return '\n'.join(indent + p for p in parts) + ('  \\' + comment if comment else '')

    def statement(self, code, r, seg, raw):
        m = re.match(r'([A-Za-z_][A-Za-z0-9_]*)\s*:?=\s*(.*)$', code)
        if m and not code.startswith('.'):
            e = P(lex(m.group(2))).expr()
            name = r(m.group(1))
            v = self.value(e, r)
            if v is not None:
                self.consts[name] = v
            if self.zp_only(e, r) and v is None:
                self.zp.add(name)
            return ['%s =: %s' % (self.forth(e, r), name)]
        if code.startswith('.'):
            return self.directive(code, r, seg, raw)
        m = re.match(r'([A-Za-z]{3})\b\s*(.*)$', code)
        assert m, raw
        op, arg = m.group(1).lower(), m.group(2).strip()
        assert op in MNEMONICS, raw
        if not arg or arg.lower() == 'a':
            name = op + '.a' if op + '.a' in OPS and op not in ('inx', 'iny') else op
            if name not in OPS:
                name = op
            return [name]
        if op in BRANCHES:
            return ['%s %s' % (self.forth(P(lex(arg)).expr(), r), op)]
        if arg.startswith('#'):
            return ['%s %s.#' % (self.forth(P(lex(arg[1:])).expr(), r), op)]
        m = re.match(r'\((.*)\)\s*,\s*[yY]$', arg)
        if m:
            return ['%s %s.ziy' % (self.forth(P(lex(m.group(1))).expr(), r), op)]
        m = re.match(r'\((.*),\s*[xX]\)$', arg)
        if m:
            mode = 'xi' if op == 'jmp' else 'zxi'
            return ['%s %s.%s' % (self.forth(P(lex(m.group(1))).expr(), r), op, mode)]
        if arg.startswith('(') and arg.endswith(')') and self.whole_paren(arg):
            mode = 'i' if op == 'jmp' else 'zi'
            return ['%s %s.%s' % (self.forth(P(lex(arg[1:-1])).expr(), r), op, mode)]
        idx = None
        m = re.match(r'(.*),\s*([xXyY])$', arg)
        if m:
            arg, idx = m.group(1), m.group(2).lower()
        e = P(lex(arg)).expr()
        zp = self.is_zp(e, r)
        mode = ('z' if zp else '') + (idx or '')
        name = '%s.%s' % (op, mode) if mode else op
        if name not in OPS and zp:                    # no zero page form: absolute
            name = '%s.%s' % (op, idx) if idx else op
        if name == 'and':
            name = 'and.'
        assert name in OPS or name == 'and.', raw
        return ['%s %s' % (self.forth(e, r), name)]

    def whole_paren(self, s):
        depth = 0
        for i, c in enumerate(s):
            depth += c == '('
            depth -= c == ')'
            if depth == 0 and i < len(s) - 1:
                return False
        return True

    def directive(self, code, r, seg, raw):
        d, _, arg = code.partition(' ')
        d = d.lower()
        arg = arg.strip()
        if d in ('.byte', '.word', '.dword'):
            out = []
            for item in self.split_args(arg):
                if item.startswith('"'):
                    assert '"' not in item[1:-1]
                    out.append('s" %s" dstr' % item[1:-1])
                else:
                    word = {'.byte': 'db', '.word': 'dw', '.dword': 'dd'}[d]
                    out.append('%s %s' % (self.forth(P(lex(item)).expr(), r), word))
            return out
        if d == '.res':
            a = self.split_args(arg)
            if len(a) == 1 or a[1].strip() == '0':
                return ['%s ds' % self.forth(P(lex(a[0])).expr(), r)]
            return ['%s %s ds-fill' % (self.forth(P(lex(a[0])).expr(), r),
                                       self.forth(P(lex(a[1])).expr(), r))]
        if d == '.incbin':
            f = os.path.basename(arg.strip('"'))
            if f == 'voice_neo.bin':
                return ['\n'.join([':noname  s" voice.bin"',   # (run here: no name to redefine)
                        '    there @ >load file-load s" incbin: no voice.bin" asm-error',
                        '    0 begin there @ >load over + c@ $a1 <> while 1+ repeat   ( length )',
                        '    there @ >load dup 2 pick + swap ?do  i c@ invert $df and i c!  loop',
                        '    there +! ; execute'])]
            return ['s" %s" incbin' % f]
        if d == '.include':
            return ['fload ' + fsname(arg.strip('"'))]
        if d == '.segment':
            name = re.match(r'"([A-Z_]+)"', arg).group(1)
            return ['%s use-seg' % SEGMENTS[name]]
        if d == '.repeat':                    # (self.reps: the repeats around it)
            a = self.split_args(arg)
            n = self.forth(P(lex(a[0])).expr(), r)
            return [('%s 0 do' if self.reps else ':noname %s 0 do') % n]
        if d == '.endrepeat':
            return ['loop' if len(self.reps) > 1 else 'loop ; execute']
        if d == '.if':
            return ['%s if' % self.forth(P(lex(arg)).expr(), r)]
        if d == '.else':
            return ['else']
        if d == '.endif':
            return ['then']
        if d == '.define':
            name, val = arg.split(None, 1)
            e = P(lex(val)).expr()
            f = r(name)
            self.consts[f] = self.value(e, r)
            return ['%s =: %s' % (self.forth(e, r), f)]
        if d in ('.setcpu', '.export'):
            return ['\\ ' + code]
        raise ValueError('directive ' + raw)

    def split_args(self, s):
        out, cur, q, depth = [], '', False, 0
        for c in s:
            if c == '"':
                q = not q
            if c == ',' and not q and depth == 0:
                out.append(cur.strip())
                cur = ''
                continue
            depth += (c == '(') - (c == ')') if not q else 0
            cur += c
        if cur.strip():
            out.append(cur.strip())
        return out


def main():
    os.makedirs(OUT, exist_ok=True)
    c = Conv()
    files = [('base', f) for f in BASE]
    files += [(s, s + '.s') for s in SCENES]
    files += [('e_petflip', 'res/petflip.s'), ('e_waves', 'res/waves.s')]
    anons = {f: c.scan(f, g) for g, f in files}
    order = [('base', f) for f in BASE]
    for s in SCENES:
        order.append((s, s + '.s'))
        if s == 'e_petflip':
            order.append((s, 'res/petflip.s'))
        if s == 'e_waves':
            order.append((s, 'res/waves.s'))
    seg_head = {
        'base.s': ['\\ Segments: zero page from $a0, the base from $8400',
                   '0 =: zeropage  1 =: petplay_zp  2 =: startup  3 =: code  4 =: scene',
                   '$a0 false zeropage seg-org   zeropage seg-end false petplay_zp seg-org',
                   '$8400 true startup seg-org   startup seg-end true code seg-org', ''],
    }
    for g, f in order:
        head = seg_head.get(f, [])
        if g != 'base' and not f.startswith('res/'):
            head = ['scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg', '']
        if f == 'e_voice.s':
            head += [
                "\\ The speech as the PET's CB2 gave it out: e_voice's play loop sent the",
                "\\ inverse of each bit, except that bit 5's always came out low; up to the",
                "\\ stop byte, $a1. Loaded in both passes: its length is needed in pass 1.",
                '']
        c.convert(f, g, anons[f], f, head)
    # fload nests 3 deep: an include that ends a file is done by its parent
    # instead, right after it (the same place in memory)
    for g, f in order:
        path = os.path.join(OUT, fsname(f))
        lines = open(path).read().split('\n')
        code = [i for i, l in enumerate(lines) if l.strip() and not l.strip().startswith('\\')]
        last = lines[code[-1]].strip()
        parents = [f2 for g2, f2 in order if re.search(r'^\s*fload %s$' % re.escape(fsname(f)),
                                                       open(os.path.join(OUT, fsname(f2))).read(), re.M)]
        if last.startswith('fload ') and parents:
            lines[code[-1]] = lines[code[-1]].replace(last, '\\ (%s: done by the file that loads this one)' % last)
            open(path, 'w').write('\n'.join(lines))
            for g2, f2 in order:
                p2 = os.path.join(OUT, fsname(f2))
                t = open(p2).read()
                if re.search(r'^\s*fload %s$' % re.escape(fsname(f)), t, re.M):
                    t = re.sub(r'^(\s*)fload %s$' % re.escape(fsname(f)),
                               lambda m: '%sfload %s\n%s%s' % (m.group(1), fsname(f), m.group(1), last), t, flags=re.M)
                    open(p2, 'w').write(t)
    # fetch (wifi.fs) downloads a file whole into free RAM, about 29 KB with
    # wifi.fs loaded: an included file over 20 KB is cut into parts, at a
    # line outside any :NONAME, and its parent loads them one after another
    LIMIT = 20000
    for g, f in order:
        if not f.startswith('res/'):
            continue
        name = fsname(f)
        path = os.path.join(OUT, name)
        lines = open(path).read().split('\n')
        parts, cur, size, depth = [], [], 0, 0
        for l in lines:
            if size + len(l) + 1 > LIMIT and depth == 0 and cur:
                parts.append(cur)
                cur, size = [], 0
            cur.append(l)
            size += len(l) + 1
            depth += l.count(':noname') - l.count('; execute')
        parts.append(cur)
        names = [name] + [name.replace('.fs', '%d.fs' % (i + 1)) for i in range(1, len(parts))]
        for i, (n, part) in enumerate(zip(names, parts)):
            head = ['\\ %s - part %d of %d of %s' % (n, i + 1, len(parts), fsname(f).replace('.fs', '.s'))] if i else []
            open(os.path.join(OUT, n), 'w').write('\n'.join(head + part) + ('' if i + 1 == len(parts) else '\n'))
        if len(parts) > 1:
            for g2, f2 in order:
                p2 = os.path.join(OUT, fsname(f2))
                t = open(p2).read()
                t = re.sub(r'^([ \t]*)fload %s$' % re.escape(name),
                           lambda m: '\n'.join('%sfload %s' % (m.group(1), n) for n in names), t, flags=re.M)
                open(p2, 'w').write(t)
    print('labels and constants:', len(c.used))


main()
