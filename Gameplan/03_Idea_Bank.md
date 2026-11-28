# 03. Idea bank

Every idea from the brainstorm. Effort: **S** = a day or less, **M** = 2–4 days, **L** = a week+, **XL** = multi-week.
Source flags: 📚 needs a new source · ✅ already cited in v14 · 🔎 verify details before citing. Full references in `06_Sources_Needed.md`.

---

## A. Real decisions (P1)

### A1. Batch contamination (from the critique, keep it) — M
Wrong recyclable into a recyclable bin stains the batch. 2 wrong drops (or 1 greasy/food item) → bin locks as **Contaminated**, swaps to its dirty model, clean items inside are "sent to landfill", you must clear it to reuse it.
- Why it's fun: mistakes now *cost* something you built up. Creates a "protect the bin" instinct.
- Why it teaches: one dirty item ruins a whole batch, which is the real reason contamination matters.
- ⚠️ Report note: the supervisor already rejected a contamination *rate/meter* (D39 → removed in D47). Frame this in Ch4 as a different mechanic: a real batch being rejected, with a lasting game-state consequence, as the supervisor's own later request.
- ✅ Venturi et al. (2025), Razali et al. (2019) already cited for the contamination idea.
- 📚 **SOURCE NEEDED** for any *number* you show (e.g. "a contaminated load is rejected to landfill", "X% of recycling is contaminated"). Suggested: a SWCorp / KPKT separation-at-source guideline, or The Recycling Partnership (2020) *State of Curbside Recycling* report 🔎. Don't put a statistic in-game without one.

### A2. "When in doubt" gamble: General Waste as a safe-but-cheap option — S
Any item can go into General for **+3** (never contaminates anything). Correct recyclable bin = +10. Wrong recyclable bin = contamination risk. This turns every look-alike into a risk-vs-reward choice, and teaches a real adult rule: *if unsure, don't wishcycle*.
- 📚 **SOURCE NEEDED**: "when in doubt, throw it out" / wishcycling guidance. Suggested: a municipal or SWCorp guidance page, or a peer-reviewed paper on wishcycling (search "wishcycling contamination" in Google Scholar, e.g. work on aspirational recycling) 🔎. Venturi et al. (2025) ✅ may already discuss informed vs uninformed recycling, check.
- ⚠️ Design caution: keep General points low or players will dump everything there. Tunable in Sandbox.

### A3. Prep before binning: rinse, empty, flatten, remove cap — M (2D badge) / L (3D gestures)
The critique's "Tap-to-Rinse", widened. (This is the M5 idea deferred in D18 "because it needs new interactions"; 3D interaction now removes that reason.) Some items arrive **dirty** (grime, liquid sloshing, sauce). Player chooses: spend 1 s prepping (double-tap / scrub gesture / squash) for full points, or dump into General for a little, or risk the recyclable bin and contaminate it.
- Items: yoghurt cup, sardine tin, milk bottle, shampoo bottle (already "Rinse it first." in Appendix D), plus flatten a cardboard box, pour out a half-full drink can.
- ✅ Teh (2020) already cited for "rinse it first".
- 📚 **SOURCE NEEDED** for "flatten boxes" and "empty liquids / remove caps" if you add those prep types. Suggested: SWCorp or Alam Flora public recycling guide 🔎, or a second Malaysian recycling guide.

### A4. Split the item: mixed-material objects — M
Some items must be **separated first**: takeaway coffee cup (paper sleeve → Paper, plastic lid → Plastic & Metal, cup itself → General), jam jar (glass jar + metal lid), pizza box (clean lid → Paper, greasy base → General). Tap to pull parts apart, then sort each.
- Fun: a mini-puzzle that rewards knowledge, perfect for adults.
- 📚 **SOURCE NEEDED** for each split rule (especially paper cups with plastic lining, which differ by country). Suggested: Teh (2020) ✅ if it covers them; otherwise a Malaysian council/SWCorp guide 🔎. Add them to Appendix D's content check.

### A5. Push-your-luck skill check (from the critique) — S
After each hit, choose **Cash Out** (bank the multiplier) or **Go Again** (faster, smaller zone). One miss loses everything banked this token.
- 📚 **SOURCE NEEDED**: risk/loss-aversion framing. Suggested: Kahneman & Tversky (1979) prospect theory; for game design, Salen & Zimmerman (2004) on meaningful choice. Optional, a design book reference is enough.

### A6. Real mystery deduction (from the critique) — S
Stop auto-revealing on hover. Show a 2-word material cue ("Kertas · Berminyak") or require a short tap-to-scan. Players deduce the bin from material, not shape.
- 📚 **SOURCE NEEDED**: curiosity / information gap. Suggested: Loewenstein (1994); Malone (1981).

---

## B. Live pressure (P2)

### B1. Live bin clearing (from the critique) — S
Hold-to-clear a full/contaminated bin while items keep ticking. Freeze becomes a tactical save. Sandbox toggle `PauseOnBinEmpty`.
- 📚 Optional: Csikszentmihalyi (1990) flow; ✅ Plass et al. (2015) for the cognitive-load caveat.

### B2. Rush-hour waves with a story beat — S
Each level gets one scripted surge tied to the setting: **"Kuliah tamat!"** (lecture ends, campus bins flood with drink cups), **"Mak balik dari pasar!"** (kitchen floods with packaging), **"Lori sampah sampai dalam 20 saat!"** (gotong-royong: sort everything before the truck leaves).
- Fun: peaks and valleys in pacing; adults recognise the situations.
- No new source needed beyond ✅ Keller (2010) Relevance; optional Csikszentmihalyi (1990) for pacing.

### B3. Daily Challenge with a fixed seed — M
Same item sequence for everyone that day, best score saved on-device; share a result card (screenshot) to WhatsApp/IG. Adults love "beat my friend's score today".
- 📚 **SOURCE NEEDED**: social comparison / leaderboards. Suggested: Sailer et al. (2017) (leaderboards and competence); Hamari, Koivisto & Sarsa (2014).

### B4. Challenge mutators (Tier 3 in critique) — M
Rotating rules: "Lights out" (only silhouettes), "Monsoon" (items drift), "Raya leftovers" (everything is dirty, prep required), "Double bins" (bins swap positions every 10 s).
- Optional source: none needed; it's a design choice. Mention replayability with Fullerton (2019) or Schell (2019) if you want.

---

## C. Visible consequence (P3)

### C1. "Recreō": restore the place, don't just degrade it — M
Flip the critique's messy-diorama idea: each diorama **starts slightly messy** and **gets cleaner and brighter as you sort correctly** (litter props disappear, colour/saturation rises, birds/people return). Wrong sorts and contaminations push it back.
- Why it's better: the game's name literally means *to restore*; positive framing is more motivating; and it avoids showing a messy world as "normal".
- 📚 **SOURCE NEEDED** (important): research shows a littered environment can make people litter *more* (descriptive norms). Suggested: Cialdini, Reno & Kallgren (1990); Keizer, Lindenberg & Steg (2008). Cite these to *justify* the restoration framing and to show you considered the risk of only showing mess.
- Reuses the `Mess_1..3` prop groups from the update prompt, just played in reverse.

### C2. Collection verdict + mistake review (from the critique) — S
Results line: "100% of your recyclables reached the recycling centre" vs "1 bin rejected, 4 recyclables sent to landfill", plus a strip of wrong/missed items with their correct bin.
- ✅ Luo et al. (2019) already cited for immediate feedback.
- 📚 Strengthen with Hattie & Timperley (2007) or Shute (2008) for corrective feedback.

### C3. Mistakes come back later (spaced retry) — S
An item you got wrong reappears later in the same level or the next one ("Jumpa lagi!"). If you get it right the second time, bonus "Learned it!" sparkle.
- 📚 **SOURCE NEEDED**: Roediger & Karpicke (2006) testing effect; Cepeda et al. (2006) spacing; Metcalfe (2017) learning from errors. Note: you'd only claim this as a *design rationale*, since you don't measure learning.

### C4. RM value of what you saved — S
Results show the rough buy-back value of the recyclables you sorted ("You saved RM0.85 of aluminium") and a Malaysian-scale fact.
- 📚 **SOURCE NEEDED**: real buy-back prices per kg in Malaysia (a news article or a buy-back centre price list, dated). Prices change, so label it "approximate, as of <date>".

### C5. The "saman" (fine) gag — S
In Journey, contaminating 3 bins earns a comedic SWCorp-style compound notice on the results ("Kompaun: RM0 — kali ni je!"). Fun, local, and teaches that separation is legally required in Act 672 states.
- ✅ Abu Bakar et al. (2020) and Abd Khair et al. (2025) already cover the Act 672 duty to separate.
- 📚 **SOURCE NEEDED** for any real fine amount you mention (Act 672 regulations / SWCorp announcement, 2015 separation-at-source enforcement) 🔎. ⚠️ Don't imitate SWCorp's real logo or a real notice; keep it obviously fictional.

---

## D. Mastery & juice (P4)

### D1. Streak pitch + deeper wrong thud (from the critique) — S
### D2. Velocity tilt while dragging, sparkle at bin mouth, slightly taller drop hitbox — S
### D3. Bins that physically fill (3D) — M
See-through or open-top bins where sorted items **stack up as real 3D objects**. Contaminated items visibly sit in the pile with a stain spreading. Very satisfying, and makes contamination visible exactly where the player is looking. (See `04_3D_Opportunities.md`.)
### D4. Trick-shot bonus: flick/throw instead of drag (3D physics) — M
Flick an item and it arcs into the bin; long throws score style points but can miss and spill. Optional "pro" control for adults; drag still works.
- 📚 **SOURCE NEEDED** for all of D: Swink (2009) *Game Feel*; Hicks et al. (2019) or Juul & Begy (2016) on "juicy" feedback 🔎.

---

## E. Adult relevance & humour (P5)

### E1. Malaysian voice in the text — S
Rewrite feedback strings with light local humour (Malay default, English fallback): "Aiyo, minyak tu! Kotak pizza ni bukan kertas lagi." / "Tong oren tengah merajuk." Keep one serious line explaining the rule. Have your supervisor sign off on tone.
- ✅ Keller (2010) Relevance; optional Dormann & Biddle (2009) on humour in games 🔎.

### E2. New adult-life levels (post-beta) — L each (new diorama)
- **Rumah terbuka Hari Raya** (open house): mountains of disposable plates, ketupat leaves, drink cans, food waste.
- **Pantri pejabat** (office pantry): coffee cups (split items!), courier boxes, printer paper.
- **Pasar malam / Ramadan bazaar**: takeaway packaging, plastic bags, sugarcane cups.
- **Condo rubbish chute room**: bulk sorting before the collection lorry.
- 📚 **SOURCE NEEDED** for each new item's correct bin (extend Appendix D). For "festive season waste spikes" use a dated news source (e.g. SWCorp festive-waste figures reported in The Star / NST) 🔎.

### E3. A grumpy-but-lovable NPC — M
A neighbourhood uncle/aunty character who reacts on the HUD ("Hmm. Itu tak dibilas." / thumbs-up on a streak). Gives feedback a face. Keep it a 2D portrait or a simple 3D bust.
- Optional source: pedagogical agents, e.g. Schroeder, Adesope & Gilbert (2013) meta-analysis 🔎.

### E5. Bin shuffle (already §C3 #12) — S/M
In Level 3 and Challenge, bins swap places now and then, so players read the logos instead of remembering positions. With 3D bins this can be a visible physical shuffle, which is funnier and fairer.

### E6. Level intro card (already §C3 #2) — S
"Tahap 2 · Dapur rumah · Tong baharu: Kaca" plus the one rule that matters this level. Supports Confidence and makes each level feel like a new chapter.

### E4. Witty achievements — S
"Wishcycler Reformed", "Pizza Box Pariah", "Zero Waste Hero of Jasin". Cheap, adults love them.

---

## F. Progression & meta (post-beta)

### F1. Your neighbourhood heals (menu town) — L
The live 3D menu town starts grey and gains colour, plants, people and a working recycling centre as you earn stars across levels. Long-term "restore" goal visible every time you open the game.
- Same sources as C1 plus Ryan, Rigby & Przybylski (2006) (competence/autonomy).

### F2. Recycling centre "night shift" mode — XL (3D conveyor, see `04`)

### F3. Unlockable bin skins / item cards with real facts — M
- 📚 Each fact on a card needs a source, same rule as your current per-level facts.
