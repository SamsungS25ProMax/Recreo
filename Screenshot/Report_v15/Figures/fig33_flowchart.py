from PIL import Image, ImageDraw, ImageFont
import sys, math
OUT=sys.argv[1]; W,H=1650,2680; S=3
img=Image.new('RGB',(W*S,H*S),'white'); d=ImageDraw.Draw(img)
EDGE='#3B4656'; PROC='#D6E4F0'; DEC='#E4DDF0'; IO='#DCE8D5'; TERM='#CBD3E0'; RED='#C00000'; LW=2.2
F='C:/Windows/Fonts/'
def font(fs,st=''):
    return ImageFont.truetype(F+{'':'times.ttf','b':'timesbd.ttf','i':'timesi.ttf'}[st],int(fs*100/72*S))
def P(x,y): return (x*S,y*S)
def lw(w=LW): return max(1,int(round(w*S)))
def txt(x,y,s,fs=15,st='',col='#1E1E1E',anchor='mm',align='center'):
    d.multiline_text(P(x,y),s,font=font(fs,st),fill=col,anchor=anchor,align=align,spacing=int(fs*0.42*S))
def proc(x,y,w,h,s,fill=PROC):
    d.rounded_rectangle([P(x-w/2,y-h/2),P(x+w/2,y+h/2)],radius=8*S,fill=fill,outline=EDGE,width=lw()); txt(x,y,s)
def term(x,y,w,h,s):
    d.rounded_rectangle([P(x-w/2,y-h/2),P(x+w/2,y+h/2)],radius=int(h/2*S),fill=TERM,outline=EDGE,width=lw()); txt(x,y,s)
def sub(x,y,w,h,s):
    proc(x,y,w,h,s)
    for dx in (-w/2+17,w/2-17): d.line([P(x+dx,y-h/2),P(x+dx,y+h/2)],fill=EDGE,width=lw())
def poly(pts,fill):
    d.polygon([P(*p) for p in pts],fill=fill); d.line([P(*p) for p in pts+[pts[0]]],fill=EDGE,width=lw(),joint='curve')
def dec(x,y,w,h,s):
    poly([(x,y-h/2),(x+w/2,y),(x,y+h/2),(x-w/2,y)],DEC); txt(x,y,s)
def io(x,y,w,h,s,sk=24):
    poly([(x-w/2+sk,y-h/2),(x+w/2+sk,y-h/2),(x+w/2-sk,y+h/2),(x-w/2-sk,y+h/2)],IO); txt(x,y,s)
def conn(x,y,L):
    d.ellipse([P(x-26,y-26),P(x+26,y+26)],fill='white',outline=EDGE,width=lw()); txt(x,y,L,fs=16,st='b')
def arrow(*pts):
    (x1,y1),(x2,y2)=pts[-2],pts[-1]; a=math.atan2(y2-y1,x2-x1); L=20; Wd=8
    bx,by=x2-L*math.cos(a),y2-L*math.sin(a)
    d.line([P(*p) for p in list(pts[:-1])+[(bx,by)]],fill=EDGE,width=lw(),joint='curve')
    d.polygon([P(x2,y2),P(bx+Wd*math.sin(a),by-Wd*math.cos(a)),P(bx-Wd*math.sin(a),by+Wd*math.cos(a))],fill=EDGE)
def lab(x,y,s,ha='left'):
    txt(x,y,s,fs=14,st='b',col=RED,anchor='lm' if ha=='left' else 'rm',align=ha)
def note(x,y,s):
    txt(x,y,s,fs=12.5,st='i',col='#444444')
C1, C2 = 757, 1342
# --- top: menu ---
term(C1, 70, 290, 68, 'Start'); arrow((C1, 104), (C1, 152))
proc(C1, 190, 396, 76, 'Show main menu'); conn(516, 190, 'A'); arrow((542, 190), (559, 190))
arrow((C1, 228), (C1, 268))
dec(C1, 345, 360, 154, 'Menu option?')
proc(240, 345, 430, 134, 'Show the chosen screen:\nHow to Play, Recycling Guide,\nAchievements, Leaderboard\nor Settings')
arrow((577, 345), (455, 345)); lab(458, 327, 'Other screens')
arrow((240, 412), (240, 474)); lab(254, 444, 'Back'); conn(240, 500, 'A')
term(C2, 345, 290, 68, 'End'); arrow((937, 345), (1197, 345)); lab(955, 327, 'Quit')
note(C2, 403, '(Quit closes the game\non Windows and Android)')
arrow((C1, 422), (C1, 479)); lab(771, 451, 'Play')
proc(C1, 517, 396, 76, 'Show mode choice'); arrow((C1, 555), (C1, 603))
dec(C1, 672, 310, 138, 'Mode?')
arrow((602, 672), (456, 672)); lab(486, 655, 'Close (X)'); conn(430, 672, 'A')
arrow((912, 672), (C2, 672), (C2, 1203)); lab(930, 655, 'Challenge')
arrow((1531, 731), (1344, 731)); conn(1557, 731, 'C')
# --- new: tutorial and walkable town ---
arrow((C1, 741), (C1, 790)); lab(771, 769, 'Journey')
dec(C1, 860, 330, 140, 'First Journey?')
proc(258, 860, 400, 112, 'Tutorial: sky island, then\nthe practice room (16 short\nlessons, Hold to skip)')
arrow((592, 860), (458, 860)); lab(530, 843, 'Yes')
arrow((258, 916), (258, 1010), (559, 1010))
arrow((C1, 930), (C1, 972)); lab(771, 951, 'No')
proc(C1, 1010, 396, 76, 'Walkable town: tap the\nground to walk to a spot')
conn(1040, 1010, 'E'); arrow((1014, 1010), (955, 1010))
arrow((C1, 1048), (C1, 1090))
dec(C1, 1160, 330, 140, 'Spot card\nchoice?')
arrow((592, 1160), (456, 1160)); lab(486, 1143, 'Back'); conn(430, 1160, 'A')
arrow((922, 1160), (1014, 1160)); conn(1040, 1160, 'C'); lab(935, 1132, 'Recycling\nCorner')
arrow((C1, 1230), (C1, 1290)); lab(771, 1258, 'Clean up (a level spot)')
# --- Journey level ---
io(C1, 1336, 400, 92, 'Load level: its setting, bins\n(2, 3 or 4) and timer'); conn(498, 1336, 'B'); arrow((524, 1336), (545, 1336))
arrow((C1, 1382), (C1, 1432))
proc(C1, 1466, 344, 68, '3, 2, 1, Go! countdown'); arrow((C1, 1500), (C1, 1556))
sub(C1, 1602, 360, 92, 'Sorting loop\n(Figure 3.4)')
proc(258, 1602, 396, 138, 'Show pause menu (clock and\nitems stop): Resume, Restart,\nSettings (sound sliders)\nor End Game')
arrow((577, 1585), (456, 1585)); lab(565, 1568, 'Pause', ha='right')
arrow((456, 1636), (577, 1636)); lab(468, 1662, 'Resume')
arrow((155, 1671), (155, 1752)); lab(140, 1712, 'Restart', ha='right'); conn(155, 1778, 'B')
arrow((361, 1671), (361, 1752)); lab(375, 1712, 'End Game'); conn(361, 1778, 'D')
arrow((C1, 1648), (C1, 1757)); lab(771, 1700, 'Level ends')
io(C1, 1818, 420, 120, 'Show results: score, stars, best\nscore, the collection report\n(contaminated bins, mistakes) and a fact', sk=30)
conn(473, 1818, 'D'); arrow((499, 1818), (530, 1818))
arrow((C1, 1878), (C1, 1922))
dec(C1, 1990, 294, 136, 'Player\nchoice?')
arrow((610, 1990), (448, 1990)); lab(478, 1973, 'Retry Level'); conn(422, 1990, 'B'); note(422, 2034, '(same level)')
arrow((C1, 2058), (C1, 2110)); lab(771, 2084, 'To Town')
dec(C1, 2178, 310, 136, 'Level 3\nfinished?')
arrow((602, 2178), (464, 2178)); lab(570, 2161, 'No', ha='right'); conn(438, 2178, 'E')
arrow((C1, 2246), (C1, 2300)); lab(771, 2273, 'Yes')
io(C1, 2346, 420, 92, 'Ask for an optional nickname\n(Save or Skip)'); arrow((C1, 2392), (C1, 2440)); conn(C1, 2466, 'E')
# --- Challenge column ---
io(C2, 1250, 345, 92, 'Start run: all four bins,\n60 s and 3 lives')
arrow((C2, 1296), (C2, 1432))
proc(C2, 1466, 344, 68, '3, 2, 1, Go! countdown'); arrow((C2, 1500), (C2, 1556))
sub(C2, 1602, 344, 106, 'Sorting loop with lives\n(Figure 3.4); pause works\nas in Journey')
arrow((C2, 1655), (C2, 1752)); lab(1356, 1690, 'Lives or time run out,\nor End Game')
io(C2, 1818, 345, 146, 'Show end-of-run screen:\nscore, best score, leaderboard\nplace, golden items,\nfirst-try sorts and a fact', sk=30)
arrow((C2, 1891), (C2, 1922))
dec(C2, 1990, 294, 136, 'Journey done,\nno nickname?')
arrow((1489, 1990), (1600, 1990), (1600, 2346), (1490, 2346)); lab(1500, 1973, 'No')
arrow((C2, 2058), (C2, 2124)); lab(1356, 2090, 'Yes')
io(C2, 2178, 345, 106, 'Ask for a nickname;\nSave adds the score\nto the leaderboard')
arrow((C2, 2231), (C2, 2278))
dec(C2, 2346, 294, 136, 'Player\nchoice?')
arrow((1195, 2346), (1084, 2346)); lab(1120, 2328, 'Menu'); conn(1058, 2346, 'A'); note(1058, 2390, '(the town, if the run\nstarted there)')
arrow((C2, 2414), (C2, 2470)); lab(1356, 2444, 'Play Again'); conn(C2, 2496, 'C')
lx,ly=68,2230
txt(lx,ly,'Legend',fs=15,st='b',anchor='lm')
items=[('term','Start / End'),('proc','Process'),('dec','Decision'),('io','Input / Output'),('sub','Sorting loop (Figure 3.4)'),('conn','Connector (A, B, C, D, E)')]
for i,(k,s) in enumerate(items):
    y=ly+40+i*36; x=lx+18; w1=lw(1.6)
    if k=='term': d.rounded_rectangle([P(x-17,y-11),P(x+17,y+11)],radius=11*S,fill=TERM,outline=EDGE,width=w1)
    if k in('proc','sub'): d.rectangle([P(x-17,y-11),P(x+17,y+11)],fill=PROC,outline=EDGE,width=w1)
    if k=='sub':
        for dx in(-10,10): d.line([P(x+dx,y-11),P(x+dx,y+11)],fill=EDGE,width=w1)
    if k=='dec': d.polygon([P(x,y-12),P(x+18,y),P(x,y+12),P(x-18,y)],fill=DEC,outline=EDGE,width=w1)
    if k=='io': d.polygon([P(x-12,y-11),P(x+21,y-11),P(x+12,y+11),P(x-21,y+11)],fill=IO,outline=EDGE,width=w1)
    if k=='conn': d.ellipse([P(x-13,y-13),P(x+13,y+13)],fill='white',outline=EDGE,width=w1)
    txt(lx+55,y,s,fs=13.5,anchor='lm')
txt(68,2480,'Connectors:\nA = back to the main menu\nB = load a level\nC = start a Challenge run\nD = show the level results\nE = back to the walkable town',fs=13.5,anchor='la',align='left')
img.resize((W*175//100,H*175//100),Image.LANCZOS).save(OUT); print('saved')
