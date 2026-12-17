\ e_title.fs - from e_title.s by tools/s2fs.py

forward title_set_rand title_state_012 title_state_345 title_state_6 title_state_78 title_state_9 :141 tl_rand_table
forward :142 :143 tl_scroll_w :144 tl_scroll_y tl_scroll_x :145 tl_scroll_h
forward tl_scroll_hcnt @loop2 :146 :147 @loop2' tl_fade_w :148 tl_rand_ptr
forward tl_fade_y tl_fade_h tl_fade_hcnt tl_fade_x @skip :149 tl_border_cnt tl_border_anim_frames
forward tl_border_off tl_screen tl_petrand :151 tl_petgrad :150 :153 :152
forward :155 :154 :157 :156 :159 :158 :161 :160
forward :163 :162 :165 :164 :167 :166 :169 :168
forward :171 :170 :173 :172 :175 :174 :177 :176
forward :179 :178 :181 :180 :183 :182 :185 :184
forward :187 :186 :189 :188 :191 :190 :193 :192
forward :195 :194 :197 :196 :199 :198 :201 :200
forward :203 :202 :205 :204 :207 :206 :208 :209
forward tl_state_cnt @column2b @next' :210 :211 :212 @next.2 :213
forward @done.5 title_copy_40b :214 :215 :216 :217 :218

scene-at @ true scene seg-org  scene-load @ scene seg-load  scene use-seg

l: e_title

  rand8 jsr

  5 lda.#
  title_set_rand jsr
  title_state_012 jsr

  3 lda.#
  title_set_rand jsr
  title_state_345 jsr

  title_state_6 jsr
  title_state_78 jsr
  title_state_9 jmp



l: title_set_rand

  z_temp lo sta.z
  0 ldx.#
l: :140
  rand8 jsr
  7 and.#
  z_temp lo cmp.z
  :141 bcc
  0 lda.#
l: :141
  tl_rand_table sta.x
  inx
  :140 bne

  rts



l: title_down_src_dst

  z_dst lo 0 + lda.z
  clc
  40 adc.#
  z_dst lo 0 + sta.z
  :142 bcc
  z_dst lo 1 + inc.z
l: :142

l: title_down_src

  z_src lo 0 + lda.z
  clc
  40 adc.#
  z_src lo 0 + sta.z
  :143 bcc
  z_src lo 1 + inc.z
l: :143

  rts



l: title_scroll_left

  tl_scroll_w lda
  :144 bne
  rts
l: :144

  tl_scroll_y ldx
  scr40_table_l lda.x
  clc
  tl_scroll_x adc
  z_src lo 0 + sta.z
  z_dst lo 0 + sta.z
  scr40_table_h lda.x
  0 adc.#
  z_src lo 1 + sta.z
  z_dst lo 1 + sta.z

  z_src lo 0 + inc.z
  :145 bne
  z_src lo 1 + inc.z
l: :145

  tl_scroll_h lda
  tl_scroll_hcnt sta

l: @loop1.4

  tl_scroll_w ldx
  0 ldy.#

l: @loop2a

  11 cpx.#
  @loop2 bcc

  :noname 10 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  dex
  loop ; execute
  @loop2a jmp

l: @loop2

  z_src lda.ziy
  z_dst sta.ziy
  iny
  dex
  @loop2 bne

  title_down_src_dst jsr

  tl_scroll_hcnt dec
  @loop1.4 bne

  rts



l: title_scroll_right

  tl_scroll_w lda
  :146 bne
  rts
l: :146

  tl_scroll_y ldx
  scr40_table_l lda.x
  clc
  tl_scroll_x adc
  z_src lo 0 + sta.z
  z_dst lo 0 + sta.z
  scr40_table_h lda.x
  0 adc.#
  z_src lo 1 + sta.z
  z_dst lo 1 + sta.z

  z_src lo 0 + lda.z
  :147 bne
  z_src lo 1 + dec.z
l: :147
  z_src lo 0 + dec.z

  tl_scroll_h lda
  tl_scroll_hcnt sta

l: @loop1.5

  tl_scroll_w ldx
  tl_scroll_w ldy

l: @loop2a'

  11 cpx.#
  @loop2' bcc

  :noname 10 0 do
  dey
  z_src lda.ziy
  z_dst sta.ziy
  dex
  loop ; execute
  @loop2a' jmp

l: @loop2'

  dey
  z_src lda.ziy
  z_dst sta.ziy
  dex
  @loop2' bne

  title_down_src_dst jsr

  tl_scroll_hcnt dec
  @loop1.5 bne

  rts



l: title_fade_area

  tl_fade_w lda
  :148 bne
  rts
l: :148

  rand8 jsr
  tl_rand_ptr sta

  tl_fade_y ldx
  scr40_table_l lda.x
  z_src lo 0 + sta.z
  scr40_table_h lda.x
  z_src lo 1 + sta.z

  tl_fade_h lda
  tl_fade_hcnt sta

l: @loop1.6

  tl_fade_x ldy

  tl_fade_w lda
  z_cnt lo sta.z

l: @loop2.2

  z_src lda.ziy
  $20 cmp.#
  @skip beq
  tax
  chr_to_density lda.x
  63 and.#
  tl_rand_ptr inc
  tl_rand_ptr ldx
  tl_rand_table sbc.x
  :149 bcs
  0 lda.#
l: :149
  tax
  density_to_chr lda.x

  z_src sta.ziy

l: @skip

  iny
  z_cnt lo dec.z
  @loop2.2 bne

  title_down_src jsr

  tl_fade_hcnt dec
  @loop1.6 bne

  rts



l: title_border_draw

  tl_border_cnt lda
  7 and.#
  asl.a
  tax
  tl_border_anim_frames 0 + lda.x
  z_src lo 0 + sta.z
  tl_border_anim_frames 1 + lda.x
  z_src lo 1 + sta.z

  tl_border_off ldy

  :noname 40 0 do
  z_src lda.ziy
  iny
  screen 0 40 * + i + sta
  loop ; execute


  tl_border_cnt lda
  7 and.#
  7 eor.#
  asl.a
  tax
  tl_border_anim_frames 0 + lda.x
  z_src lo 0 + sta.z
  tl_border_anim_frames 1 + lda.x
  z_src lo 1 + sta.z

  124 40 - lda.#
  sec
  tl_border_off sbc
  tay

  :noname 40 0 do
  z_src lda.ziy
  iny
  screen 24 40 * + i + sta
  loop ; execute

  rts



l: title_pet_draw

  tl_screen 12 40 * + 11 + lo lda.#
  z_src lo 0 + sta.z
  tl_screen 12 40 * + 11 + hi lda.#
  z_src lo 1 + sta.z
  screen 12 40 * + 11 + lo lda.#
  z_dst lo 0 + sta.z
  screen 12 40 * + 11 + hi lda.#
  z_dst lo 1 + sta.z

  tl_petrand lo lda.#
  z_temp lo 0 + sta.z
  tl_petrand hi lda.#
  z_temp lo 1 + sta.z

  12 lda.#
  z_cnt lo sta.z

l: @loop1.7

  0 ldy.#
  sec

\ @loop2:

\ .repeat 29 (unrolled)

  z_temp lda.ziy
  :151 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :150 bne
  z_src lda.ziy
l: :150
  z_dst sta.ziy
l: :151
  iny


  z_temp lda.ziy
  :153 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :152 bne
  z_src lda.ziy
l: :152
  z_dst sta.ziy
l: :153
  iny


  z_temp lda.ziy
  :155 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :154 bne
  z_src lda.ziy
l: :154
  z_dst sta.ziy
l: :155
  iny


  z_temp lda.ziy
  :157 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :156 bne
  z_src lda.ziy
l: :156
  z_dst sta.ziy
l: :157
  iny


  z_temp lda.ziy
  :159 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :158 bne
  z_src lda.ziy
l: :158
  z_dst sta.ziy
l: :159
  iny


  z_temp lda.ziy
  :161 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :160 bne
  z_src lda.ziy
l: :160
  z_dst sta.ziy
l: :161
  iny


  z_temp lda.ziy
  :163 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :162 bne
  z_src lda.ziy
l: :162
  z_dst sta.ziy
l: :163
  iny


  z_temp lda.ziy
  :165 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :164 bne
  z_src lda.ziy
l: :164
  z_dst sta.ziy
l: :165
  iny


  z_temp lda.ziy
  :167 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :166 bne
  z_src lda.ziy
l: :166
  z_dst sta.ziy
l: :167
  iny


  z_temp lda.ziy
  :169 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :168 bne
  z_src lda.ziy
l: :168
  z_dst sta.ziy
l: :169
  iny


  z_temp lda.ziy
  :171 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :170 bne
  z_src lda.ziy
l: :170
  z_dst sta.ziy
l: :171
  iny


  z_temp lda.ziy
  :173 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :172 bne
  z_src lda.ziy
l: :172
  z_dst sta.ziy
l: :173
  iny


  z_temp lda.ziy
  :175 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :174 bne
  z_src lda.ziy
l: :174
  z_dst sta.ziy
l: :175
  iny


  z_temp lda.ziy
  :177 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :176 bne
  z_src lda.ziy
l: :176
  z_dst sta.ziy
l: :177
  iny


  z_temp lda.ziy
  :179 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :178 bne
  z_src lda.ziy
l: :178
  z_dst sta.ziy
l: :179
  iny


  z_temp lda.ziy
  :181 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :180 bne
  z_src lda.ziy
l: :180
  z_dst sta.ziy
l: :181
  iny


  z_temp lda.ziy
  :183 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :182 bne
  z_src lda.ziy
l: :182
  z_dst sta.ziy
l: :183
  iny


  z_temp lda.ziy
  :185 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :184 bne
  z_src lda.ziy
l: :184
  z_dst sta.ziy
l: :185
  iny


  z_temp lda.ziy
  :187 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :186 bne
  z_src lda.ziy
l: :186
  z_dst sta.ziy
l: :187
  iny


  z_temp lda.ziy
  :189 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :188 bne
  z_src lda.ziy
l: :188
  z_dst sta.ziy
l: :189
  iny


  z_temp lda.ziy
  :191 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :190 bne
  z_src lda.ziy
l: :190
  z_dst sta.ziy
l: :191
  iny


  z_temp lda.ziy
  :193 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :192 bne
  z_src lda.ziy
l: :192
  z_dst sta.ziy
l: :193
  iny


  z_temp lda.ziy
  :195 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :194 bne
  z_src lda.ziy
l: :194
  z_dst sta.ziy
l: :195
  iny


  z_temp lda.ziy
  :197 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :196 bne
  z_src lda.ziy
l: :196
  z_dst sta.ziy
l: :197
  iny


  z_temp lda.ziy
  :199 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :198 bne
  z_src lda.ziy
l: :198
  z_dst sta.ziy
l: :199
  iny


  z_temp lda.ziy
  :201 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :200 bne
  z_src lda.ziy
l: :200
  z_dst sta.ziy
l: :201
  iny


  z_temp lda.ziy
  :203 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :202 bne
  z_src lda.ziy
l: :202
  z_dst sta.ziy
l: :203
  iny


  z_temp lda.ziy
  :205 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :204 bne
  z_src lda.ziy
l: :204
  z_dst sta.ziy
l: :205
  iny


  z_temp lda.ziy
  :207 beq
  1 sbc.#
  z_temp sta.ziy
  tax
  tl_petgrad lda.x
  :206 bne
  z_src lda.ziy
l: :206
  z_dst sta.ziy
l: :207
  iny

\ .endrepeat

  title_down_src_dst jsr

  z_temp lo 0 + lda.z
  clc
  29 adc.#
  z_temp lo 0 + sta.z
  :208 bcc
  z_temp lo 1 + inc.z
l: :208

  z_cnt lo dec.z
  :209 beq
  @loop1.7 jmp
l: :209

  rts



l: title_state_012

\ state 0

  0 lda.#
  tl_state_cnt sta

l: @loop1.8

  wait_frame jsr

  0 lda.#
  tl_scroll_x sta
  1 lda.#
  tl_scroll_y sta
  39 lda.#
  tl_scroll_w sta
  11 lda.#
  tl_scroll_h sta

  title_scroll_left jsr

  tl_screen 1 40 * + lo lda.#
  z_src lo 0 + sta.z
  tl_screen 1 40 * + hi lda.#
  z_src lo 1 + sta.z

  screen 1 40 * + 39 + lo lda.#
  z_dst lo 0 + sta.z
  screen 1 40 * + 39 + hi lda.#
  z_dst lo 1 + sta.z

  11 ldx.#

l: @column

  tl_state_cnt ldy
  z_src lda.ziy
  0 ldy.#
  z_dst sta.ziy

  title_down_src_dst jsr

  dex
  @column bne

  tl_state_cnt inc
  tl_state_cnt lda
  40 cmp.#
  @loop1.8 bne

\ state 1

  0 lda.#
  tl_state_cnt sta
  39 lda.#
  tl_scroll_w sta
  1 lda.#
  tl_fade_w sta

l: @loop2.3

  wait_frame jsr

  0 lda.#
  tl_scroll_x sta
  1 lda.#
  tl_scroll_y sta
  11 lda.#
  tl_scroll_h sta

  title_scroll_left jsr

  40 lda.#
  sec
  tl_fade_w sbc
  tl_fade_x sta
  4 lda.#
  tl_fade_y sta
  5 lda.#
  tl_fade_h sta

  title_fade_area jsr

  tl_fade_w inc
  tl_scroll_w dec
  tl_scroll_w lda
  @loop2.3 bpl

\ state 2

  0 lda.#
  tl_fade_x sta
  40 lda.#
  tl_fade_w sta

  64 lda.#
  tl_state_cnt sta

l: @loop3.2

  wait_frame jsr

  title_fade_area jsr

  tl_state_cnt dec
  @loop3.2 bne

  rts



l: title_state_345

\ state 3

  10 lda.#
  tl_state_cnt sta

l: @loop1.9

  wait_frame jsr

  1 lda.#
  tl_scroll_x sta
  14 lda.#
  tl_scroll_y sta
  39 lda.#
  tl_scroll_w sta
  8 lda.#
  tl_scroll_h sta

  title_scroll_right jsr

  tl_screen 14 40 * + lo lda.#
  z_src lo 0 + sta.z
  tl_screen 14 40 * + hi lda.#
  z_src lo 1 + sta.z

  screen 14 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 14 40 * + hi lda.#
  z_dst lo 1 + sta.z

  11 ldx.#
  tl_state_cnt lda
  z_temp lo sta.z
l: @column'

  z_temp lo ldy.z
  z_src lda.ziy
  0 ldy.#
  z_dst sta.ziy

  title_down_src_dst jsr

  dex
  @column' bne

  tl_state_cnt dec
  @loop1.9 bpl

\ state 4

  0 lda.#
  tl_state_cnt sta
  1 lda.#
  tl_fade_w sta

l: @loop2.4

  wait_frame jsr

  tl_state_cnt lda
  clc
  1 adc.#
  tl_scroll_x sta
  14 lda.#
  tl_scroll_y sta
  39 lda.#
  sec
  tl_state_cnt sbc
  tl_scroll_w sta
  8 lda.#
  tl_scroll_h sta

  title_scroll_right jsr

  0 lda.#
  tl_fade_x sta
  17 lda.#
  tl_fade_y sta
  2 lda.#
  tl_fade_h sta

  title_fade_area jsr

  tl_fade_w inc
  tl_fade_w lda
  40 cmp.#
  @loop2.4 bne

\ state 5

  48 lda.#
  tl_state_cnt sta

l: @loop3.3

  wait_frame jsr
  title_fade_area jsr

  tl_state_cnt dec
  @loop3.3 bne

  rts



l: title_state_6

  0 lda.#
  tl_state_cnt sta

l: @loop.6

  wait_frame jsr

  1 lda.#
  tl_scroll_x sta
  tl_scroll_y sta
  39 lda.#
  tl_scroll_w sta
  11 lda.#
  tl_scroll_h sta

  title_scroll_right jsr

  0 lda.#
  tl_scroll_x sta
  14 lda.#
  tl_scroll_y sta
  39 lda.#
  tl_scroll_w sta
  8 lda.#
  tl_scroll_h sta

  title_scroll_left jsr


  tl_screen 1 40 * + lo lda.#
  z_src lo 0 + sta.z
  tl_screen 1 40 * + hi lda.#
  z_src lo 1 + sta.z

  screen 1 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 1 40 * + hi lda.#
  z_dst lo 1 + sta.z

  11 ldx.#
  39 lda.#
  sec
  tl_state_cnt sbc
  z_temp lo sta.z

l: @column1

  z_temp lo ldy.z
  z_src lda.ziy
  0 ldy.#
  z_dst sta.ziy

  title_down_src_dst jsr

  dex
  @column1 bne


  tl_screen 14 40 * + lo lda.#
  z_src lo 0 + sta.z
  tl_screen 14 40 * + hi lda.#
  z_src lo 1 + sta.z

  screen 14 40 * + 39 + lo lda.#
  z_dst lo 0 + sta.z
  screen 14 40 * + 39 + hi lda.#
  z_dst lo 1 + sta.z

  8 ldx.#

  tl_state_cnt lda
  11 cmp.#
  @column2b bcs

  tl_state_cnt lda
  z_temp lo sta.z
l: @column2a

  z_temp lo ldy.z
  z_src lda.ziy
  0 ldy.#
  z_dst sta.ziy

  title_down_src_dst jsr

  dex
  @column2a bne

  @next' jmp

l: @column2b

  0 ldy.#
  $20 lda.#
  z_dst sta.ziy

  title_down_src_dst jsr

  dex
  @column2b bne

l: @next'

  tl_state_cnt inc
  tl_state_cnt lda
  40 cmp.#
  :210 bcs
  @loop.6 jmp
l: :210

  rts



l: title_state_78

  0 lda.#
  tl_border_cnt sta
  tl_border_off sta


  tl_petrand 12 29 * + 29 - lo lda.#
  z_dst lo 0 + sta.z
  tl_petrand 12 29 * + 29 - hi lda.#
  z_dst lo 1 + sta.z

  12 ldx.#

l: @setpetrand1

  0 ldy.#
  29 lda.#
  z_temp lo sta.z

l: @setpetrand2

  rand8 jsr
  31 and.#
  z_temp lo sta.z
  224 lda.#
  sec
  z_temp lo sbc.z

  z_dst sta.ziy

  iny
  29 cpy.#
  @setpetrand2 bne

  z_dst lo 0 + lda.z
  sec
  29 sbc.#
  z_dst lo 0 + sta.z
  :211 bcs
  z_dst lo 1 + dec.z
l: :211

  dex
  @setpetrand1 bne


l: @loop1.10

  wait_frame jsr

  title_border_draw jsr
  title_pet_draw jsr

  tl_border_cnt lda
  clc
  3 adc.#
  tl_border_cnt sta
  8 cmp.#
  :212 bcc
  8 sbc.#
  tl_border_cnt sta
  tl_border_off lda
  clc
  2 adc.#
  tl_border_off sta
  42 cmp.#
  @next.2 bcs
l: :212

  @loop1.10 jmp


l: @next.2

l: @loop2.5

  wait_frame jsr

  title_border_draw jsr
  title_pet_draw jsr

  tl_border_cnt inc
  tl_border_cnt lda
  7 and.#
  :213 bne
  tl_border_off lda
  clc
  2 adc.#
  tl_border_off sta
  124 40 - cmp.#
  @done.5 bcs
l: :213

  @loop2.5 jmp

l: @done.5

  rts



l: title_state_9

  14 lda.#
  z_cnt lo sta.z

l: @loop.7

  wait_frame jsr


  screen 1 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 1 40 * + hi lda.#
  z_src lo 1 + sta.z
  screen 0 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 0 40 * + hi lda.#
  z_dst lo 1 + sta.z

  12 ldx.#

l: @up

  title_copy_40b jsr
  title_down_src_dst jsr

  dex
  :214 beq
  @up jmp
l: :214



  0 ldx.#
  $20 lda.#

l: @clear'

  screen 11 40 * + sta.x
  inx
  40 2 * cpx.#
  @clear' bne


  screen 23 40 * + lo lda.#
  z_src lo 0 + sta.z
  screen 23 40 * + hi lda.#
  z_src lo 1 + sta.z
  screen 24 40 * + lo lda.#
  z_dst lo 0 + sta.z
  screen 24 40 * + hi lda.#
  z_dst lo 1 + sta.z

  12 ldx.#

l: @down

  title_copy_40b jsr

  z_src lo 0 + lda.z
  sec
  40 sbc.#
  z_src lo 0 + sta.z
  :215 bcs
  z_src lo 1 + dec.z
l: :215
  z_dst lo 0 + lda.z
  sec
  40 sbc.#
  z_dst lo 0 + sta.z
  :216 bcs
  z_dst lo 1 + dec.z
l: :216

  dex
  :217 beq
  @down jmp
l: :217



  z_cnt lo dec.z
  :218 beq
  @loop.7 jmp
l: :218

  rts



l: title_copy_40b

  0 ldy.#

  :noname 40 0 do
  z_src lda.ziy
  z_dst sta.ziy
  iny
  loop ; execute

  rts



\ 124*8 bytes

l: tl_border_anim

  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db
  $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db
  $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db
  $e0 db $20 db $e0 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db
  $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db
  $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db
  $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db
  $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $f4 db $74 db $f4 db
  $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db
  $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db
  $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db
  $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db
  $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db $20 db $e0 db
  $20 db $e0 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db
  $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db
  $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $6a db $ea db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db
  $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db
  $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $e1 db $61 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $f4 db $74 db $f4 db $74 db
  $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db
  $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db $f4 db $74 db
  $f4 db $74 db $f4 db $74 db $f4 db $74 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

l: tl_border_anim_frames

  tl_border_anim 0 124 * + dw
  tl_border_anim 1 124 * + dw
  tl_border_anim 2 124 * + dw
  tl_border_anim 3 124 * + dw
  tl_border_anim 4 124 * + dw
  tl_border_anim 5 124 * + dw
  tl_border_anim 6 124 * + dw
  tl_border_anim 7 124 * + dw

l: tl_petgrad

  $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $20 db $00 db
  $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $20 db $00 db $00 db $00 db
  $00 db $00 db $00 db $00 db $00 db $20 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $00 db $20 db
  $00 db $00 db $20 db $00 db $00 db $00 db $20 db $00 db $00 db $20 db $00 db $00 db $00 db $00 db $20 db $00 db
  $00 db $00 db $20 db $00 db $00 db $20 db $20 db $00 db $00 db $00 db $20 db $00 db $20 db $00 db $00 db $20 db
  $00 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db
  $00 db $20 db $20 db $00 db $20 db $00 db $20 db $00 db $20 db $20 db $00 db $20 db $00 db $20 db $20 db $00 db
  $20 db $20 db $00 db $20 db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $00 db $20 db $20 db $20 db $20 db
  $00 db $20 db $20 db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $00 db $20 db $00 db $20 db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $00 db $20 db $20 db
  $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $00 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $00 db $20 db
  $20 db $20 db $20 db $20 db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $00 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db
  $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db $20 db

l: tl_screen
  s" title.bin" incbin

l: tl_scroll_x 0 db
l: tl_scroll_y 0 db
l: tl_scroll_w 0 db
l: tl_scroll_h 0 db
l: tl_scroll_hcnt 0 db

l: tl_fade_x 0 db
l: tl_fade_y 0 db
l: tl_fade_w 0 db
l: tl_fade_h 0 db
l: tl_fade_hcnt 0 db

l: tl_border_cnt 0 db
l: tl_border_off 0 db

l: tl_state_cnt 0 db
l: tl_rand_ptr 0 db

l: tl_rand_table
l: tl_petrand 12 29 * ds
