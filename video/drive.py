#!/usr/bin/env python3
"""Drive the Neo6502 emulator window on an X display with XTEST keystrokes.

usage: drive.py type-file FILE [delay_ms]   type a text file, Return per line
       drive.py type TEXT [delay_ms]        type text followed by Return
       drive.py key NAME                    one key, e.g. q, G, Escape
"""
import sys, time
from Xlib import X, XK, display
from Xlib.ext import xtest

d = display.Display()
root = d.screen().root
root.warp_pointer(640, 500)          # no window manager: focus follows pointer
d.sync()

SPECIAL = {'\n': 'Return', ' ': 'space'}
# US layout: every character is a base key, with or without Shift.
UNSHIFTED = {'-': 'minus', '=': 'equal', '[': 'bracketleft', ']': 'bracketright',
             '\\': 'backslash', ';': 'semicolon', "'": 'apostrophe', '`': 'grave',
             ',': 'comma', '.': 'period', '/': 'slash'}
SHIFTED = {'!': '1', '@': '2', '#': '3', '$': '4', '%': '5', '^': '6', '&': '7',
           '*': '8', '(': '9', ')': '0', '_': 'minus', '+': 'equal', '{': 'bracketleft',
           '}': 'bracketright', '|': 'backslash', ':': 'semicolon', '"': 'apostrophe',
           '~': 'grave', '<': 'comma', '>': 'period', '?': 'slash'}

def keycode_for(ch):
    shift = False
    if ch in SPECIAL:
        name = SPECIAL[ch]
    elif ch in UNSHIFTED:
        name = UNSHIFTED[ch]
    elif ch in SHIFTED:
        name, shift = SHIFTED[ch], True
    elif ch.isalpha():
        name, shift = ch.lower(), ch.isupper()
    else:
        name = ch
    kc = d.keysym_to_keycode(XK.string_to_keysym(name))
    if kc == 0:
        raise SystemExit(f"no keycode for {ch!r}")
    return kc, shift

def press(kc, shift, delay):
    shift_kc = d.keysym_to_keycode(XK.XK_Shift_L)
    if shift:
        xtest.fake_input(d, X.KeyPress, shift_kc)
    xtest.fake_input(d, X.KeyPress, kc)
    xtest.fake_input(d, X.KeyRelease, kc)
    if shift:
        xtest.fake_input(d, X.KeyRelease, shift_kc)
    d.sync()
    time.sleep(delay)

def type_text(text, delay):
    for ch in text:
        press(*keycode_for(ch), delay)

cmd = sys.argv[1]
if cmd == 'ctrl':                    # e.g. drive.py ctrl p
    ctl = d.keysym_to_keycode(XK.XK_Control_L)
    kc = d.keysym_to_keycode(XK.string_to_keysym(sys.argv[2]))
    xtest.fake_input(d, X.KeyPress, ctl); xtest.fake_input(d, X.KeyPress, kc)
    xtest.fake_input(d, X.KeyRelease, kc); xtest.fake_input(d, X.KeyRelease, ctl)
    d.sync(); time.sleep(0.05)
elif cmd == 'key':
    name = sys.argv[2]
    sym = XK.string_to_keysym(name)
    kc = d.keysym_to_keycode(sym)
    press(kc, d.keycode_to_keysym(kc, 0) != sym, 0.05)
else:
    delay = (int(sys.argv[3]) if len(sys.argv) > 3 else 20) / 1000
    text = open(sys.argv[2]).read() if cmd == 'type-file' else sys.argv[2] + '\n'
    for line in text.splitlines():
        type_text(line + '\n', delay)
        time.sleep(delay * 5)
