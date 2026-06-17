-- ============================================================
--  Genshin Impact DB – INSERT data  (MySQL / XAMPP verze)
--  Spusť PO 01_schema_mysql.sql
-- ============================================================

USE genshin;

-- ============================================================
-- ARTEFAKTOVÉ SETY
-- ============================================================
INSERT INTO Artefaktovy_Set (nazev, bonus_2ks, bonus_4ks) VALUES
('Blizzard Strayer',                        'Cryo DMG Bonus +15%',                          'CRIT Rate +20% vs Cryo-affected; +20% more if Frozen'),
('Crimson Witch of Flames',                 'Pyro DMG Bonus +15%',                          'Overloaded/Burning/Burgeon +40%; Vaporize/Melt +15%; Skill use +50% 2pc (max 3 stacks)'),
('Deepwood Memories',                       'Dendro DMG Bonus +15%',                        'After Skill or Burst hits: target Dendro RES -30% for 8s'),
('Emblem of Severed Fate',                  'Energy Recharge +20%',                         'Elemental Burst DMG +25% of Energy Recharge, up to 75%'),
('Flower of Paradise Lost',                 'Elemental Mastery +80',                        'Bloom/Hyperbloom/Burgeon +40%; each reaction +25% more, up to +75%'),
('Fragment of Harmonic Whimsy',             'ATK +18%',                                     'When Bond of Life changes: +18% DMG for 6s per stack, max 3'),
('Gilded Dreams',                           'Elemental Mastery +80',                        'After reaction: ATK +14% per same element teammate (max 3); EM +50 per different element (max 3), 8s'),
('Golden Troupe',                           'Elemental Skill DMG +20%',                     'Off-field: Skill DMG +25%; on-field removed after 2s'),
('Husk of Opulent Dreams',                  'DEF +30%',                                     'Geo DMG +6% and DEF +6% per Curiosity stack (max 4)'),
('Maiden Beloved',                          'Healing Effectiveness +15%',                   'Using Skill or Burst: all party healing received +20% for 10s'),
('Marechaussee Hunter',                     'Normal and Charged ATK DMG +15%',              'When HP changes: CRIT Rate +12% for 5s, max 3 stacks'),
('Nighttime Whispers in the Echoing Woods', 'ATK +18%',                                     'After Skill: Geo Oath +20% Geo DMG 10s; Crystalise shield triples bonus'),
('Noblesse Oblige',                         'Elemental Burst DMG +20%',                     'After Burst: all party ATK +20% for 12s'),
('Pale Flame',                              'Physical DMG +25%',                            'Skill hit: ATK +9% 7s; 2 stacks → +25% Phys DMG + double 2pc'),
('Scroll of the Hero of Cinder City',       'Nightsoul Blessing: all Elemental RES +40%',   'Party triggers Nightsoul Burst: +12% DMG of that element 15s'),
('Tenacity of the Millelith',               'HP +20%',                                      'Skill hit: party ATK +20% and Shield Strength +30% for 3s'),
('Thundering Fury',                         'Electro DMG Bonus +15%',                       'Overloaded/EC/Superconduct/Quicken +40%; triggers reduce Skill CD by 1s'),
('Veridescent Venerer',                     'Anemo DMG Bonus +15%',                         'Swirl DMG +60%; Swirled element RES -40% for 10s'),
('Vourukasha\'s Glow',                      'HP +20%',                                      'Skill and Burst DMG +10%; taking DMG +80% for 5s, max 5 stacks'),
('Wanderer\'s Troupe',                      'Elemental Mastery +80',                        'Charged ATK DMG +35% for Catalyst or Bow users');

-- ============================================================
-- ZBRANĚ
-- ============================================================
-- Swords
INSERT INTO Zbran (nazev, typ_id, vzacnost) VALUES
('Favonius Sword',              (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 4),
('Sacrificial Sword',           (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 4),
('Freedom-Sworn',               (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Mistsplitter Reforged',       (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Primordial Jade Cutter',      (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Key of Khaj-Nisut',           (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Absolution',                  (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Uraku Misugiri',              (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Peak Patrol Song',            (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Splendor of Tranquil Waters', (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5),
('Fleuve Cendre Ferryman',      (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 4),
('Amenoma Kageuchi',            (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 4),
('Xiphos Moonlight',            (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 4),
('Skyward Blade',               (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'), 5);

-- Claymores
INSERT INTO Zbran (nazev, typ_id, vzacnost) VALUES
('Wolf\'s Gravestone',          (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 5),
('Prototype Archaic',           (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4),
('Serpent Spine',               (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4),
('Redhorn Stonethresher',       (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 5),
('Beacon of the Reed Sea',      (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 5),
('Favonius Greatsword',         (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4),
('Whiteblind',                  (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4),
('Song of Broken Pines',        (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 5),
('Tidal Shadow',                (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4),
('Fruitful Hook',               (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), 4);

-- Polearms
INSERT INTO Zbran (nazev, typ_id, vzacnost) VALUES
('Favonius Lance',              (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 4),
('Dragon\'s Bane',              (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 4),
('Staff of Homa',               (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 5),
('Engulfing Lightning',         (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 5),
('The Catch',                   (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 4),
('Kitain Cross Spear',          (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 4),
('Crimson Moon\'s Semblance',   (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 5),
('Symphonist of Scents',        (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 5),
('Footprint of the Rainbow',    (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'), 4);

-- Bows
INSERT INTO Zbran (nazev, typ_id, vzacnost) VALUES
('Favonius Warbow',                    (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 4),
('Elegy of the End',                   (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5),
('Sacrificial Bow',                    (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 4),
('Polar Star',                         (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5),
('The Stringless',                     (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 4),
('Hunter\'s Path',                     (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5),
('The First Great Magic',              (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5),
('Astral Vulture\'s Crimson Plumage',  (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5),
('Skyward Harp',                       (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'), 5);

-- Catalysts
INSERT INTO Zbran (nazev, typ_id, vzacnost) VALUES
('The Widsith',                     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 4),
('Sacrificial Fragments',           (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 4),
('Thrilling Tales of Dragon Slayers',(SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 3),
('Favonius Codex',                  (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 4),
('Lost Prayer to the Sacred Winds', (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Kagura\'s Verity',                (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Thousand Floating Dreams',        (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Tome of the Eternal Flow',        (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Crane\'s Echoing Call',           (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Vivid Notions',                   (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5),
('Starcaller',                      (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), 5);

-- ============================================================
-- ARTEFAKTY (po 5 kusů pro vybrané sety)
-- ============================================================
INSERT INTO Artefakt (nazev, typ_slotu_id, lvl_artefaktu, set_id) VALUES
-- Emblem of Severed Fate
('Magnificent Tsuba',  (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Emblem of Severed Fate')),
('Sundered Feather',   (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Emblem of Severed Fate')),
('Storm Cage',         (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Emblem of Severed Fate')),
('Scarlet Vessel',     (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Emblem of Severed Fate')),
('Ornate Kabuto',      (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Emblem of Severed Fate')),

-- Crimson Witch of Flames
('Witch\'s Flower of Blaze',    (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Crimson Witch of Flames')),
('Witch\'s Ever-Burning Plume', (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Crimson Witch of Flames')),
('Witch\'s End Time',           (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Crimson Witch of Flames')),
('Witch\'s Heart Flames',       (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Crimson Witch of Flames')),
('Witch\'s Scorching Hat',      (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Crimson Witch of Flames')),

-- Veridescent Venerer
('In Remembrance of Viridescent Fields', (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Veridescent Venerer')),
('Viridescent Arrow Feather',            (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Veridescent Venerer')),
('Viridescent Venerer\'s Determination', (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Veridescent Venerer')),
('Viridescent Venerer\'s Vessel',        (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Veridescent Venerer')),
('Viridescent Venerer\'s Diadem',        (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Veridescent Venerer')),

-- Noblesse Oblige
('Royal Flora',        (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Noblesse Oblige')),
('Royal Plume',        (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Noblesse Oblige')),
('Royal Pocket Watch', (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Noblesse Oblige')),
('Royal Silver Urn',   (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Noblesse Oblige')),
('Royal Masque',       (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Noblesse Oblige')),

-- Deepwood Memories
('Deepwood Flower',  (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Deepwood Memories')),
('Deepwood Plume',   (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Deepwood Memories')),
('Deepwood Sands',   (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Deepwood Memories')),
('Deepwood Goblet',  (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Deepwood Memories')),
('Deepwood Circlet', (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Deepwood Memories')),

-- Golden Troupe
('Golden Troupe\'s Reward',  (SELECT id FROM Typ_Slotu WHERE nazev='Flower of Life'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Golden Troupe')),
('Golden Troupe\'s Plume',   (SELECT id FROM Typ_Slotu WHERE nazev='Plume of Death'),     20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Golden Troupe')),
('Golden Troupe\'s Sands',   (SELECT id FROM Typ_Slotu WHERE nazev='Sands of Eon'),       20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Golden Troupe')),
('Golden Troupe\'s Goblet',  (SELECT id FROM Typ_Slotu WHERE nazev='Goblet of Eonothem'), 20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Golden Troupe')),
('Golden Troupe\'s Circlet', (SELECT id FROM Typ_Slotu WHERE nazev='Circlet of Logos'),   20, (SELECT id FROM Artefaktovy_Set WHERE nazev='Golden Troupe'));

-- ============================================================
-- POSTAVY
-- ============================================================
INSERT INTO Postava (jmeno, element_id, role, zbran_typ_id, region_id) VALUES
('Amber',         (SELECT id FROM Element WHERE nazev='Pyro'),    'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Arlecchino',    (SELECT id FROM Element WHERE nazev='Pyro'),    'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Snezhnaya')),
('Barbara',       (SELECT id FROM Element WHERE nazev='Hydro'),   'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Beidou',        (SELECT id FROM Element WHERE nazev='Electro'), 'SUB',     (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), (SELECT id FROM Region WHERE nazev='Liyue')),
('Bennett',       (SELECT id FROM Element WHERE nazev='Pyro'),    'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Chevreuse',     (SELECT id FROM Element WHERE nazev='Pyro'),    'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Fontaine')),
('Chiori',        (SELECT id FROM Element WHERE nazev='Geo'),     'DPS/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Inazuma')),
('Clorinde',      (SELECT id FROM Element WHERE nazev='Electro'), 'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Fontaine')),
('Diluc',         (SELECT id FROM Element WHERE nazev='Pyro'),    'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Diona',         (SELECT id FROM Element WHERE nazev='Cryo'),    'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Faruzan',       (SELECT id FROM Element WHERE nazev='Anemo'),   'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Sumeru')),
('Fischl',        (SELECT id FROM Element WHERE nazev='Electro'), 'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Furina',        (SELECT id FROM Element WHERE nazev='Hydro'),   'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Fontaine')),
('Hu Tao',        (SELECT id FROM Element WHERE nazev='Pyro'),    'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Liyue')),
('Jean',          (SELECT id FROM Element WHERE nazev='Anemo'),   'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Kazuha',        (SELECT id FROM Element WHERE nazev='Anemo'),   'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Inazuma')),
('Keqing',        (SELECT id FROM Element WHERE nazev='Electro'), 'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Liyue')),
('Klee',          (SELECT id FROM Element WHERE nazev='Pyro'),    'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Mona',          (SELECT id FROM Element WHERE nazev='Hydro'),   'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Nahida',        (SELECT id FROM Element WHERE nazev='Dendro'),  'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Sumeru')),
('Neuvillette',   (SELECT id FROM Element WHERE nazev='Hydro'),   'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Fontaine')),
('Ningguang',     (SELECT id FROM Element WHERE nazev='Geo'),     'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Liyue')),
('Noelle',        (SELECT id FROM Element WHERE nazev='Geo'),     'SUP/DPS', (SELECT id FROM Typ_Zbrane WHERE nazev='Claymore'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Qiqi',          (SELECT id FROM Element WHERE nazev='Cryo'),    'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Liyue')),
('Raiden Shogun', (SELECT id FROM Element WHERE nazev='Electro'), 'DPS/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Inazuma')),
('Sucrose',       (SELECT id FROM Element WHERE nazev='Anemo'),   'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Catalyst'), (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Tighnari',      (SELECT id FROM Element WHERE nazev='Dendro'),  'DPS',     (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Sumeru')),
('Venti',         (SELECT id FROM Element WHERE nazev='Anemo'),   'Support', (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Mondstadt')),
('Xiangling',     (SELECT id FROM Element WHERE nazev='Pyro'),    'SUB',     (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Liyue')),
('Xingqiu',       (SELECT id FROM Element WHERE nazev='Hydro'),   'SUB',     (SELECT id FROM Typ_Zbrane WHERE nazev='Sword'),    (SELECT id FROM Region WHERE nazev='Liyue')),
('Yelan',         (SELECT id FROM Element WHERE nazev='Hydro'),   'SUP/SUB', (SELECT id FROM Typ_Zbrane WHERE nazev='Bow'),      (SELECT id FROM Region WHERE nazev='Liyue')),
('Zhongli',       (SELECT id FROM Element WHERE nazev='Geo'),     'SUP',     (SELECT id FROM Typ_Zbrane WHERE nazev='Polearm'),  (SELECT id FROM Region WHERE nazev='Liyue'));

-- ============================================================
-- SCHOPNOSTI (vybrané postavy)
-- ============================================================
INSERT INTO Schopnost (postava_id, nazev, typ_schopnosti_id, popis) VALUES
-- Raiden Shogun
((SELECT id FROM Postava WHERE jmeno='Raiden Shogun'), 'Origin',                      (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),    'Performs up to 5 polearm strikes; Musou Isshin state converts attacks to Electro DMG.'),
((SELECT id FROM Postava WHERE jmeno='Raiden Shogun'), 'Transcendence: Baleful Omen', (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),   'Deals Electro DMG, creates Eye of Stormy Judgment that deals Electro DMG on party Burst use.'),
((SELECT id FROM Postava WHERE jmeno='Raiden Shogun'), 'Secret Art: Musou Shinsetsu', (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),   'Enters Musou Isshin, restores energy for party, deals Electro DMG scaling with ER.'),
-- Hu Tao
((SELECT id FROM Postava WHERE jmeno='Hu Tao'), 'Normal Attack: Secret Spear of Wangsheng', (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 6 consecutive spear strikes.'),
((SELECT id FROM Postava WHERE jmeno='Hu Tao'), 'Guide to Afterlife',                       (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Consumes HP to enter Paramita Papilio state, infusing Polearm with Pyro and buffing ATK based on Max HP.'),
((SELECT id FROM Postava WHERE jmeno='Hu Tao'), 'Spirit Soother',                           (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Commands a blazing spirit to deal AoE Pyro DMG and regenerate HP based on enemies hit.'),
-- Kazuha
((SELECT id FROM Postava WHERE jmeno='Kazuha'), 'Garyuu Bladework',  (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 5 rapid sword strikes.'),
((SELECT id FROM Postava WHERE jmeno='Kazuha'), 'Chihayaburu',       (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Press/Hold to pull objects and launch Kazuha skyward, dealing Anemo DMG.'),
((SELECT id FROM Postava WHERE jmeno='Kazuha'), 'Kazuha Slash',      (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'AoE Anemo DMG field that absorbs elements and deals additional elemental DMG.'),
-- Bennett
((SELECT id FROM Postava WHERE jmeno='Bennett'), 'Strike of Fortune', (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 5 rapid strikes.'),
((SELECT id FROM Postava WHERE jmeno='Bennett'), 'Passion Overload',  (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Press/Hold for Pyro DMG with varying effects.'),
((SELECT id FROM Postava WHERE jmeno='Bennett'), 'Fantastic Voyage',  (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Creates Inspiration Field: heals active character and grants ATK buff based on Bennett\'s Base ATK.'),
-- Nahida
((SELECT id FROM Postava WHERE jmeno='Nahida'), 'Akara',           (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 4 Dendro magical strikes.'),
((SELECT id FROM Postava WHERE jmeno='Nahida'), 'All Schemes to Know', (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Links enemies with Seed of Skandha; linked enemies take Dendro DMG when any is hit.'),
((SELECT id FROM Postava WHERE jmeno='Nahida'), 'Illusory Heart',   (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Creates Shrine of Maya buffing Elemental Skill based on party composition.'),
-- Xiangling
((SELECT id FROM Postava WHERE jmeno='Xiangling'), 'Dough-Fu',     (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 5 consecutive polearm strikes.'),
((SELECT id FROM Postava WHERE jmeno='Xiangling'), 'Guoba Attack',  (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Summons Guoba who breathes fire dealing AoE Pyro DMG.'),
((SELECT id FROM Postava WHERE jmeno='Xiangling'), 'Pyronado',      (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Spins a flaming polearm dealing Pyro DMG, following the active character.'),
-- Yelan
((SELECT id FROM Postava WHERE jmeno='Yelan'), 'Stealthy Bowshot', (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 4 consecutive bow shots.'),
((SELECT id FROM Postava WHERE jmeno='Yelan'), 'Lingering Lifeline',(SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Rapid movement tagging enemies; on release burst for Hydro DMG scaled on HP.'),
((SELECT id FROM Postava WHERE jmeno='Yelan'), 'Depth-Clarion Dice',(SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Creates Exquisite Throw dealing Hydro DMG in coordinated attacks with active character.'),
-- Furina
((SELECT id FROM Postava WHERE jmeno='Furina'), 'Soloist\'s Solicitation', (SELECT id FROM Typ_Schopnosti WHERE nazev='Normal Attack'),  'Performs up to 4 water splash strikes.'),
((SELECT id FROM Postava WHERE jmeno='Furina'), 'Salon Solitaire',         (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Skill'),  'Summons salon members that deal Hydro DMG and drain HP from active character to heal others.'),
((SELECT id FROM Postava WHERE jmeno='Furina'), 'Let the People Rejoice',  (SELECT id FROM Typ_Schopnosti WHERE nazev='Elemental Burst'),  'Grants Fanfare stacks as party HP changes, boosting DMG and healing based on Furina\'s max HP.');

-- ============================================================
-- VYBAVENÍ POSTAV
-- ============================================================
INSERT INTO Vybaveni_Postavy (postava_id, zbran_id, artefakt_1_id) VALUES
((SELECT id FROM Postava WHERE jmeno='Raiden Shogun'), (SELECT id FROM Zbran WHERE nazev='Engulfing Lightning'),         (SELECT id FROM Artefakt WHERE nazev='Magnificent Tsuba')),
((SELECT id FROM Postava WHERE jmeno='Hu Tao'),        (SELECT id FROM Zbran WHERE nazev='Staff of Homa'),               (SELECT id FROM Artefakt WHERE nazev='Witch\'s Flower of Blaze')),
((SELECT id FROM Postava WHERE jmeno='Kazuha'),        (SELECT id FROM Zbran WHERE nazev='Freedom-Sworn'),               (SELECT id FROM Artefakt WHERE nazev='In Remembrance of Viridescent Fields')),
((SELECT id FROM Postava WHERE jmeno='Bennett'),       (SELECT id FROM Zbran WHERE nazev='Favonius Sword'),              (SELECT id FROM Artefakt WHERE nazev='Royal Flora')),
((SELECT id FROM Postava WHERE jmeno='Nahida'),        (SELECT id FROM Zbran WHERE nazev='Thousand Floating Dreams'),    (SELECT id FROM Artefakt WHERE nazev='Deepwood Flower')),
((SELECT id FROM Postava WHERE jmeno='Xiangling'),     (SELECT id FROM Zbran WHERE nazev='The Catch'),                   (SELECT id FROM Artefakt WHERE nazev='Magnificent Tsuba')),
((SELECT id FROM Postava WHERE jmeno='Yelan'),         (SELECT id FROM Zbran WHERE nazev='Favonius Warbow'),             (SELECT id FROM Artefakt WHERE nazev='Magnificent Tsuba')),
((SELECT id FROM Postava WHERE jmeno='Furina'),        (SELECT id FROM Zbran WHERE nazev='Splendor of Tranquil Waters'), (SELECT id FROM Artefakt WHERE nazev='Golden Troupe\'s Reward')),
((SELECT id FROM Postava WHERE jmeno='Diluc'),         (SELECT id FROM Zbran WHERE nazev='Wolf\'s Gravestone'),          NULL),
((SELECT id FROM Postava WHERE jmeno='Fischl'),        (SELECT id FROM Zbran WHERE nazev='Polar Star'),                  NULL),
((SELECT id FROM Postava WHERE jmeno='Venti'),         (SELECT id FROM Zbran WHERE nazev='Elegy of the End'),            NULL),
((SELECT id FROM Postava WHERE jmeno='Keqing'),        (SELECT id FROM Zbran WHERE nazev='Mistsplitter Reforged'),       NULL),
((SELECT id FROM Postava WHERE jmeno='Klee'),          (SELECT id FROM Zbran WHERE nazev='Tome of the Eternal Flow'),    NULL),
((SELECT id FROM Postava WHERE jmeno='Noelle'),        (SELECT id FROM Zbran WHERE nazev='Whiteblind'),                  NULL),
((SELECT id FROM Postava WHERE jmeno='Sucrose'),       (SELECT id FROM Zbran WHERE nazev='Thrilling Tales of Dragon Slayers'), NULL);
