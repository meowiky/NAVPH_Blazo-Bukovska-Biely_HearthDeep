# Hearthdeep

Top-down roguelite v Unity 6000.3 (URP 2D). Co ma hra robit je v GDD.

## Ovladanie

- WASD - pohyb
- lave tlacidlo mysi - utok (sek tam, kam sa hrac pozera)
- E - pouzit portal (UP) alebo vstup do bane (DOWN), otvorit truhlicu. Ked na to hrac dosiahne, nad vecou sa ukaze napoveda (`[E] Open`, `[E] Go home`, `[E] Go deeper`).
- Q - vypit health elixir
- Space - dash
- ESC - pauza

Testovacia scena je `Assets/Scenes/SampleScene.unity`, je tam hrac a 3 nepriatelia.
Dungeon je v `Assets/Scenes/Dungeon.unity`, dedina v `Assets/Scenes/Village.unity` (klik na budovu otvori jej okno, klik na vstup spusti dungeon).

## Kde co je

```
Assets/
  Scripts/
    Audio/        hudba a zvuky - MusicPlayer, SceneMusic, SoundEffects
    Characters/   pohyb, animacie a vrstvy postavy (pre hraca aj NPC)
    Combat/       zivoty, utoky, strely, mec
    Difficulty/   obtiaznost - strata penazi pri smrti, HP / damage / gold nepriatelov
    Dungeon/      generovanie dungeonu, miestnosti, UP/DOWN
    Enemies/      AI nepriatelov
    Gold/         mince z nepriatelov a ich zbieranie
    Items/        zbieratelne veci (`Pickup`), health elixiry
    Player/       ovladanie hraca
    UI/           HUD, health bary, cisla damage, pocitadlo penazi a elixirov
    Village/      budovy v dedine, ich okna, vstup do dungeonu, Wallet
  Art/            obrazky (Player, Enemies, Weapons, Wearables, Gold, Items, Placeholders, Dungeon, UI)
  Audio/Music/    hudba (menu, dedina, dungeon, boss)
  Audio/Sfx/      zvuky utokov, zasahov a bossa
  Data/
    CharacterParts/     kusy postavy - telo, oblecenie, vlasy, mece
    Weapons/            Sword.asset - tiery meca
    Village/            hodnoty budov pre kazdy tier
    DungeonConfig.asset nastavenia dungeonu
    Difficulty.asset    obtiaznost - % penazi stratenych pri smrti, nasobky HP / damage / gold
  Prefabs/        nepriatelia, fireball, dungeon (miestnosti, UP/DOWN, truhlica), Pickups (minca, elixir), UI (HUD, DamagePopup, InteractPrompt)
  Scenes/         SampleScene (test), Dungeon, Village
  Shaders/, Materials/   shader na farbenie oblecenia, obrys cisel damage
  TextMesh Pro/   pismo a shadery pre text (TMP Essentials), netreba menit
```

## Postavy

Hrac aj nepriatelia su postaveni rovnako:

```
Postava    Rigidbody2D, CapsuleCollider2D, CharacterMotor, Health, utok, mozog
└─ Visual  CharacterSpriteAnimator, SortingGroup
   ├─ Body     CharacterLayer
   ├─ Shirt    CharacterLayer
   └─ ...
```

- `CharacterMotor` hybe postavou. Nic nerozhoduje, len dostane smer. `Knockback(rychlost, cas)` ju na chvilu odhodi bez ohladu na smer. `TryDash(smer)` spravi dash (`Dash Speed`, `Dash Duration`, `Dash Cooldown`), hrac ho vola klavesou Space (akcia `Player/Dash`). Na mieste kde dash zacal sa ukaze dym `Assets/Prefabs/Effects/DashTrail.prefab` (`DashTrail` prehra snimky a zmaze sa, nastavuje sa v `Dash Trail` na hracovi).
- Mozog rozhoduje kam ist a kedy utocit. Hrac ma `PlayerInputHandler`, nepriatel `EnemyBrain`.
- `CharacterSpriteAnimator` kazdy frame povie vrstvam aky sprite maju ukazat (chodza alebo utok).
- `CharacterLayer` je jedna vrstva - telo, tricko, vlasy, mec. Ma `Part` a `Color`.
- `CharacterPart` je asset so spritami jedneho kusu pre chodzu a utok v 4 smeroch.
- `CharacterSlot` urcuje co je navrchu (vlasy nad trickom, mec uplne hore).

Obliect postavu: vo `Visual` daj na `Body` Ctrl+D, premenuj, nastav `Part` z `Assets/Data/CharacterParts` a `Color`. Nahu postavu ma iba `Body`.

Oblecenie je sede a farbu mu dava shader `SpriteLitTintGrey`. Farbi len sede pixely, farebne detaily necha. Nove vrstvy rob cez Ctrl+D na `Body`, nech maju spravny material.

Ked pridavas oblecenie z balika, ber ho z `greyscale` a najsvetlejsiu sedu daj na bielu, inak bude po zafarbeni tmave.

Hrac nie je prefab, je v `SampleScene` aj v `Dungeon` ako samostatna kopia. Ked menis hraca, treba to urobit v oboch.

## Boj

- `Health` - zivoty a tim (Player / Enemy). Utok nezrani vlastny tim. Eventy `Damaged` (kolko HP ubudlo), `Changed` a `Died`, na ne sa napaja UI.
  - `Damage Reduction` - kolko % damage odrazi (0-100), min. 1 damage za zasah. Hracovi ho nastavuje Shieldmaster.
  - `SetMaxHealth(x)` nastavi max HP a doplni zivoty.
- `CharacterAttack` - zaklad pre utoky. Zastavi postavu, pusti animaciu a po `actionDelay` urobi utok.
  - `MeleeAttack` - mec, zasiahne vsetko pred postavou v dosahu. Ci je ciel pred postavou, sa meria od stredu jej collidera, takze trafi aj nepriatela, ktory sa na nu nalepi.
    - `knockbackSpeed` / `knockbackTime` - ako silno a dlho zasiahnuteho odhodi (hrac 5 / 0.15 s, SkeletonSwordsman 0, aby neodhadzoval hraca)
  - `ProjectileAttack` - hodi strelu
- `ContactDamage` - zranuje dotykom (slime). Po zasahu sa odrazi od hraca (`bounceSpeed` / `bounceTime`), aby na nom nevisel cely cas
- `Projectile` - strela, leti rovno, zmizne po zasahu alebo po 3 s. Stenu, v ktorej sa spawnla, ignoruje, takze z nej vyleti

Mec: `Assets/Data/Weapons/Sword.asset` ma 4 tiery (drevo, med, zelezo, zlato), damage a reach su z GDD. Tier sa meni na postave v `MeleeAttack > Tier` alebo v kode `meleeAttack.Tier = 2`. S tierom sa zmeni aj farba meca.

## Nepriatelia

Prefaby su v `Assets/Prefabs/Enemies`.

| Prefab | Utok | HP | Zlato |
|---|---|---|---|
| Slime | dotykom | 15 | 1-2 |
| SkeletonSwordsman | mec | 20 | 1-2 |
| SkeletonMage | fireball | 15 | 2-3 |

Nastavenia v `EnemyBrain`:

- `detectRange` - odkial si vsimne hraca
- `keepMin` / `keepMax` - v akej vzdialenosti od hraca sa drzi (blizsie cuva, dalej ide k nemu)
- `attackRange` / `attackCooldown` - kedy a ako casto utoci
- `wallDistance` - pri cuvani kontroluje, ci nema stenu blizsie ako toto. Ak ano, skusi uhnut o 45° a potom o 90°, takze ide popri stene. Ked je zaseknuty v rohu, stoji a utoci

Kolko zlata vypadne je v `GoldDrop` (`Min Gold`, `Max Gold`), viac v casti Peniaze.

Novy nepriatel: duplikuj prefab, zmen `Body` a cisla.

## UI

- HUD - `Assets/Prefabs/UI/HUD.prefab`, pruh zivotov hraca vlavo hore. `PlayerHealthBar` si najde hraca cez tag Player, takze v scene musi byt hrac aj HUD.
- Health bar nad nepriatelom - objekt `HealthBar` v prefabe nepriatela. `WorldHealthBar` zmensuje `Fill` podla HP. Vysku nastavis posunutim `HealthBar`.
- Cisla damage - `DamageNumbers` na postave. Pri zasahu vytvori `DamagePopup`, cislo leti hore a po chvili zmizne. Hrac ma cervene, nepriatelia zlte. Liecenie ukaze zelene +cislo (`Heal Color`). Farbu a vysku menis v `DamageNumbers`.
- Napoveda E - `InteractPrompt` na prefaboch `Chest`, `ExitUp` a `StairsDown`. Ked hrac stoji v triggeri, ukaze nad vecou text `[E] <Action>` (prefab `Assets/Prefabs/UI/InteractPrompt.prefab`). Text menis v `Action`, vysku v `Offset`. Klavesu berie z akcie `Player/Interact` (Keyboard&Mouse), takze po zmene bindingu sa zmeni aj napoveda. Truhlica ju ukaze az ked je miestnost vycistena a len kym nie je otvorena. Nova vec na E: pridaj `InteractPrompt` a volaj `Show(true / false)` podla toho, ci sa da pouzit.
- Run summary - `Assets/Prefabs/UI/RunSummary.prefab`, popup na konci runu (viac v casti Dungeon).
- Pauza - `Assets/Prefabs/UI/PauseMenu.prefab`, je v `Dungeon` aj `Village`. ESC zastavi hru (`Time.timeScale = 0`) a ukaze RESUME / SETTINGS / CONTROLS / MAIN MENU. SETTINGS ukaze nastavenia (`Window > SettingsPanel`, vnutri je prefab `SettingsPanel`), CONTROLS zoznam ovladania (text je v `Window > ControlsPanel > List`), BACK alebo ESC sa vrati spat. Scenu pre MAIN MENU nastavis pretiahnutim do `Main Menu Scene`. Ked je hra zastavena niecim inym (run summary, win screen), ESC nic nerobi. V dedine ESC najprv zavrie otvorene okno budovy, pauza sa otvori az dalsim ESC. Do dalsej sceny ho staci pretiahnut. Prefab ma vlastny `EventSystem` (`Window > EventSystem`), ak ho scena uz ma (ako `Village`), treba ho v instancii vypnut, inak Unity vypisuje warning o dvoch EventSystemoch.
- Nastavenia - `Assets/Prefabs/UI/SettingsPanel.prefab`: hlasitost Master / Music / Sound effects a Fullscreen. Pouziva ho hlavne menu aj pauza, takze zmena v prefabe sa prejavi na oboch miestach. BACK posle event `SettingsScreen.Closed`, na ktory sa napoja `MainMenu` a `PauseMenu`. V pauze ma nadpis mensie pismo (63) a pozadie mu dava `SettingsPanel` okolo neho.
- Win screen - `Assets/Prefabs/UI/WinScreen.prefab`, VICTORY po zabiti finalneho bossa. CONTINUE ukaze run summary.
- Peniaze - v HUD pod zivotmi. Velke cislo s mincou su peniaze z dungeonu, pod tym `Village: x` su peniaze v dedine. V dedine je pocitadlo vlavo hore (`VillageUI > Gold`). Text prepisuje `GoldCounter`, v nom nastavis `Source` (Run / Village) a `Format`.
- Health elixiry - v HUD pod penazmi (flasa, pocet a `[Q]`), v dedine pod penazmi (`VillageUI > Elixirs`). Text prepisuje `ElixirCounter`, ukazuje vsetky elixiry hraca (`Elixirs.Total`), takze po UP v run summary cislo neskoci na 0.

Text je cez TextMeshPro, fonty su v `Assets/Art/UI/Fonts`:

- `Pixeloid/PixeloidSans SDF` - vsetky texty okrem nazvu hry. Tucne texty (Bold) pouziju `PixeloidSans-Bold SDF`, je nastaveny vo `Font Weights` regular fontu.
- `Pixeloid/PixeloidSans SDF Outline.mat` - material s tmavym obrysom pre texty mimo tabule (HUD, menu, tlacidla). Texty na tabuli maju zakladny material bez obrysu, tmavohnedu farbu (#331C12) a su tucne.
- Velkost daj ako nasobok 9 (18, 27, 36, 45...). Pixeloid ma 9 pixelov na vysku, takze vtedy je pismo ostre.
- V atlase su anglicke znaky, Latin-1, slovenske pismena s diakritikou a typograficke znaky. Ked treba dalsi znak, pridaj ho vo font assete cez `Font Asset Creator` alebo docasne prepni `Atlas Population Mode` na Dynamic.
- `UI_Font_B` - drevene pismo z obrazku, je len na nazve HEARTHDEEP v hlavnom menu. Farba je v obrazku, preto ma text bielu `Color`.
- Cisla damage (`DamagePopup`) ostali v LiberationSans s obrysom (`Materials/DamageNumbers.mat`).
- Napoveda E (`InteractPrompt`) je svetovy text v `PixeloidSans SDF` s `Outline` materialom, velkost 2.5.

Vzhlad UI je z `Assets/Art/UI/MedievalUI.png`:

- `healthbar_frame` - ram health baru, v HUD ako Image Sliced (da sa natiahnut do sirky), nad nepriatelmi ako sprite
- `healthbar_fill` - cervena vypln. V HUD je Image Filled (Horizontal), nad nepriatelmi ju `WorldHealthBar` zmensuje zlava
- `board` - drevena tabula pod texty. Je na paneli v run summary, v oknach budov v dedine a v potvrdeni prepisu savu v menu. Image Type Sliced, `Pixels Per Unit Multiplier` 0.333, takze sa da lubovolne zvacsit a rohy so skrutkami ostanu rovnake. Text na nej je tmavohnedy a tucny, svetly by na dreve nebolo vidno.
- novy panel: daj mu Image so spritom `board`, Type Sliced a multiplier 0.333. Texty na nom daj `PixeloidSans SDF`, Bold, farba #331C12.

## Dungeon

Scena `Assets/Scenes/Dungeon.unity`. Na objekte `Dungeon` je `DungeonManager`, ten pri starte postavi poschodie 1.

Ako funguje:

1. `DungeonGenerator` vyberie policka na gride, kde budu miestnosti. Start je vzdy na (0, 0), dalsie sa pridavaju vedla existujucich tak, aby sa dotykali len jednej miestnosti nech sa to vetvi a neni z toho blob.
2. `DungeonManager` na kazde policko polozi prefab miestnosti. Na (0, 0) start miestnost, inde nahodnu basic. Kazdej povie, na ktorych stranach ma susedov a kde su dvere a steny.
3. Prva start roomka je cleared.
4. V nom roomke sa spawnu enemies a locknu dvere.
5. Ked su vsetci mrtvi (`Health.IsDead` alebo zniceni), dvere sa odomknu.
6. Ked je cleared posledna miestnost, v jej strede sa objavi UP (`ExitUp`, vstup do bane s portalom ako v dedine) a DOWN (`StairsDown`, tmavy vstup do bane). Su 3.5 vedla seba, ked je len UP, stoji v strede. Na poslednom poschodi je len UP.
7. E na DOWN - nove poschodie (stare sa zmaze, hrac ide do novej start miestnosti). E na UP - peniaze z dungeonu sa pripocitaju do dediny a ukaze sa run summary.
8. Ak ma poschodie bossa, posledna nevycistena miestnost spawne len bossa namiesto nepriatelov.
9. Ked hrac zomrie, hned strati cast penazi z dungeonu, po 2 s sa zvysok pripocita do dediny a ukaze sa run summary.
10. Run summary zastavi hru. CONTINUE nacita scenu z `Return Scene` (village).

Run summary (`RunSummaryWindow` na prefabe `RunSummary`, v scene je vypnuty):

- vysledok: RETURNED SAFELY (up), DIED (death), VICTORY (po zabiti finalneho bossa)
- Deepest floor - poschodie, na ktorom run skoncil
- Enemies defeated - kolko nepriatelov zomrelo (pocita `Room`)
- Gold collected / Gold lost / Gold banked - peniaze z dungeonu, kolko sa stratilo pri smrti a kolko islo do dediny
- New banked total - vsetky peniaze v dedine po pripocitani
- prefab ma vlastny `EventSystem`, lebo v Dungeon scene ziadny nie je a bez neho sa neda kliknut na CONTINUE

| Skript | Co robi |
|---|---|
| `DungeonManager` | stavia poschodia, pocita kolko miestnosti ostava, spawne UP/DOWN, prechod dole a hore |
| `DungeonGenerator` | rozlozenie miestnosti na mriezke |
| `DungeonConfig` | asset so vsetkymi nastaveniami |
| `Room` | na prefabe miestnosti sa nachadza: spawn nepriatelov, zamykanie dveri, kedy je vycistena |
| `RoomDoor` | jedna strana miestnosti - stena alebo otvor so zamykatelnymi dverami |
| `FloorExit` | na UP/DOWN prefaboch sa nachadza: E, ked hrac stoji pred vchodom (trigger dole pri voziku). Dreveny ram vchodu ma `Wall` collider, takze sa cez neho neprejde |
| `Chest` | truhlica, viac v casti Truhlice a health elixiry |

Miestnost (`Assets/Prefabs/Dungeon/BasicRoom`):

```
BasicRoom      BoxCollider2D (trigger, hrac vosiel dnu), Room
├─ Tiles       Grid
│  ├─ Floor    tilemapa so zemou
│  └─ Walls    tilemapa so stenami, bez colliderov
├─ North / East / South / West   RoomDoor
│  ├─ Wall A, Wall B   collider steny okolo prechodu (neviditelny, stenu kresli Walls)
│  ├─ Wall Plug        zaplata otvoru, ked tam nie je sused (2 dlazdice steny a 2 dlazdice zeme pred nou)
│  └─ Door             zamknute dvere pocas boja
├─ Spawn Points        kde sa spawnu nepriatelia
└─ Chest Points        kde moze stat truhlica (4 rohy)
```
Kazda cela stena ma 3 casti, kus steny, dieru a dalsi kus steny. Diera je bud prechodna, docasne zatvorena dverami alebo permanentne zatvorena kusom steny -> wall plug. Diera ma 2 policka.

Vzhlad miestnosti:

- tileset `Art/Dungeon/Dungeon_Tileset.png`, dlazdice 16 x 16 px, PPU 16, takze 1 dlazdica = 1 policko. Miestnost ma 18 x 12 dlazdic.
- Tile assety su v `Art/Dungeon/Tiles`. Miestnost sa da prekreslit cez Tile Palette na tilemape `Tiles/Floor` alebo `Tiles/Walls` v prefabe.
- na zem v strede pouzivaj dlazdice 6-9, 16-19, 22 a 23. Ostatne maju v tilesete vedla seba priehladne pixely alebo tien a na hranach dlazdic potom vidno ciary.
- dvere su vyrezane z toho isteho tilesetu: `door_front` hore a dole (2 x 1), `door_side_east` a `door_side_west` na bokoch (1 x 2).
- kamera v Dungeon scene ma pozadie vo farbe tmy z tilesetu (#25131a), aby medzi miestnostami nebolo modro.

Nastavenia v `Assets/Data/DungeonConfig.asset`:

- `Start Room Prefab`, `Basic Room Prefabs` - miestnosti, basic sa vybera nahodne zo zoznamu
- `Room Size` - velkost miestnosti (18 x 12), musi sediet s prefabmi
- `Base Room Count` - pocet miestnosti na 1. poschodi, `Rooms Per Floor` - kolko pribudne kazde dalsie, `Max Room Count` - strop
- `Last Floor` - posledne poschodie, tam uz nie je DOWN
- `Enemies` - kto sa moze spawnut. `Min Floor` / `Max Floor` - na ktorych poschodiach, `Weight` - ako casto (vacsie = castejsie)
- `Enemies Per Room` - min a max nepriatelov v miestnosti, `Extra Enemies Per Floor` - kolko pribudne za kazde poschodie
- `Extra Health Per Floor`, `Extra Damage Per Floor`, `Extra Gold Per Floor` - o kolko % viac HP, damage a goldu maju nepriatelia za kazde dalsie poschodie (0.1 = +10 %, 0.25 = +25 %)
- `Chest Prefab`, `Chests Per Floor` - truhlica a kolko ich je na poschodi (min, max)
- `Bosses` - poschodie + prefab bossa
- `Stairs Down Prefab`, `Exit Up Prefab` - DOWN a UP

Na objekte `Dungeon` v scene:

- `Return Scene` - scena dediny (`Village`). Musi byt aj v File > Build Profiles > Scene List.
- `On Floor Started` - zavola sa pri kazdom novom poschodi s jeho cislom (napr. heal 50 % HP)
- `Difficulty` - asset obtiaznosti (strata penazi pri smrti, nasobky pre nepriatelov), `Death Delay` - kolko sekund po smrti sa ukaze run summary
- `Run Summary` - popup na konci runu (objekt `RunSummary` v scene)
- `Win Screen` - victory screen po finalnom bossovi (objekt `WinScreen` v scene)
- `On Run Ended` - zavola sa ked sa ukaze run summary (aj po smrti), peniaze su uz vtedy pripocitane
- v kode: `DungeonManager.Instance.CurrentFloor` - aktualne poschodie, `HealthMultiplier` / `DamageMultiplier` / `GoldMultiplier` - nasobky pre nepriatelov na tomto poschodi (poschodie x obtiaznost), `EnemiesDefeated` - kolko nepriatelov zomrelo v tomto rune

Nova miestnost: duplikuj `BasicRoom`, uprav a pridaj do `Basic Room Prefabs`. Velkost musi sediet s `Room Size`, otvory v strede stien (2 policka) a stred nechaj volny pre UP/DOWN.

## Dedina

Scena `Assets/Scenes/Village.unity`, je prva v Scene Liste, takze hra startuje tu. Je to staticka obrazovka bez hraca, vsetko sa ovlada klikanim mysou.

Rozlozenie: hore skala so vstupom do dungeonu, pod nim namestie s Blacksmith (vlavo) a Alchemist (vpravo), nizsie Shieldmaster (vlavo) a Casino (vpravo), dole Town Hall s domcekmi. Zatial su to len farebne stvorce (`Art/Dungeon/Square.png`) s nazvom.

| Skript | Co robi |
|---|---|
| `Building` | na budove, klik otvori jej `Window`, podla tieru ukaze spravny vzhlad a nazov |
| `BuildingWindow` | okno budovy v `VillageUI`, naraz je otvorene len jedno, zatvara sa tlacidlom X alebo Esc. Kym je otvorene, Esc neotvori pauzu (`BuildingWindow.EscapeHandled`) |
| `TierUpgrade` | na kazdom okne, ukaze tier a tlacidlo Rebuild / Upgrade |
| `BuildingStatsView` | zaklad pre okna so statistikami, ukaze stlpce Current a Next |
| `BlacksmithStats`, `TownHallStats`, `ShieldmasterStats`, `AlchemistStats` | statistiky danej budovy, kazda cita svoj asset |
| `VillageProgress` | tiery vsetkych budov (`BuildingType`), staticky |
| `DungeonEntrance` | na vstupe do dungeonu, klik nacita `Dungeon Scene` |

### Tiery

Kazda budova ma 4 stavy: Ruin (0), Tier 1, Tier 2, Tier 3. Vsetky zacinaju ako Ruin. Upgrade sa plati penazmi z dediny, ceny su na `TierUpgrade` v okne budovy (`Costs`):

| Z | Na | Cena |
|---|---|---|
| Ruin | Tier 1 | 60 |
| Tier 1 | Tier 2 | 200 |
| Tier 2 | Tier 3 | 450 |

Ceny su z GDD, kazda budova ma vlastne, takze sa daju zmenit zvlast. Tlacidlo ukaze cenu (napr. `Upgrade 200g`) a da sa kliknut len ked je dost penazi.

Tiery drzi `VillageProgress` (`GetTier`, `Upgrade`, event `Changed`). Prezije prechod do dungeonu a spat, ale nie restart hry (zatial sa neuklada). Po zastaveni Play modu sa resetuje.

Budova:

```
Blacksmith   BoxCollider2D (trigger, na klik), Building
├─ Ruin      vzhlad pre tier 0
├─ Tier 1    vzhlad pre tier 1
├─ Tier 2    ...
├─ Tier 3
└─ Label     nazov, napr. "Ruin: Blacksmith" alebo "Blacksmith T2"
```

`Building` zapne len objekt aktualneho tieru (`Tier Looks`). Zatial su to farebne stvorce, ked budu assety, staci vymenit sprity vo vnutri `Ruin` / `Tier 1` / ...

Okna su v `VillageUI` (`Blacksmith Window`, ...), defaultne vypnute. Kazde ma tmave pozadie cez celu obrazovku (blokuje kliky do dediny) a `Panel` s `Title`, `Tier`, `Upgrade` a `Close`. Obsah budovy pridavaj do jej `Panel`.

### Blacksmith

Tier Blacksmith = tier meca hraca. Statistiky sa beru zo `Assets/Data/Weapons/Sword.asset`, ked tam zmenis cisla, zmeni sa aj okno.

| Tier | Mec | Damage | Reach |
|---|---|---|---|
| Ruin | drevo | 10 | 1.5 |
| 1 | med | 13 | 1.5 |
| 2 | zelezo | 16 | 1.75 |
| 3 | zlato | 20 | 2 |

`DungeonManager` pri starte nastavi hracovi `MeleeAttack.Tier` podla Blacksmith. Ked spustis `Dungeon` priamo z editora, hrac ma dreveny mec (tier 0).

### Town Hall, Shieldmaster, Alchemist

Cisla su v assetoch v `Assets/Data/Village/`, menia sa v inspectore.

| Tier | Town Hall (max HP) | Shieldmaster (damage reduction) | Alchemist (odomknute potiony) |
|---|---|---|---|
| Ruin | 100 | 0 % | ziadne |
| 1 | 120 | 10 % | Healing |
| 2 | 140 | 20 % | + Speed |
| 3 | 170 | 30 % | + Resistance |

- `TownHall.asset` (`TownHallData`) a `Shieldmaster.asset` (`ShieldmasterData`) - `DungeonManager` ich ma v `Village Upgrades` a pri starte runu nastavi hracovi max HP a damage reduction.
- `Alchemist.asset` (`AlchemistData`) - zatial len zoznam potionov v okne, potiony v dungeone este nie su.

Nova budova so statistikami: asset s hodnotami pre 4 tiery a skript, ktory dedi z `BuildingStatsView` a vrati text v `Describe(tier)`.

### Casino

Hod mincou (`CoinToss` na `Casino Window`). Hrac nastavi stavku (-10 / +10 / Max), vyberie Heads alebo Tails. Vyhra = dostane stavku spat aj s rovnakou sumou navrch, prehra = stavka prepadne. Vysledok sa urci hned pri kliku, animacia mince je len na efekt, takze zatvorenie okna pocas hodu nic nepokazi.

Ako Ruin je casino zatvorene. Tier urcuje max stavku (`Assets/Data/Village/Casino.asset`, `CasinoData`):

| Tier | Max stavka |
|---|---|
| Ruin | zatvorene |
| 1 | 50 |
| 2 | 100 |
| 3 | 250 |

Casino hra s penazmi z dediny (`Wallet.Gold`), viac v casti Peniaze.

Klikanie ide cez `EventSystem` a `Physics2DRaycaster` na kamere (projekt ma len novy Input System, `OnMouseDown` nefunguje). Nova klikatelna vec potrebuje `Collider2D` a `IPointerClickHandler`.

`Dungeon` ma v `Return Scene` nastavenu `Village`, takze UP v dungeone vrati hraca do dediny.

## Peniaze

Su dve kopy:

- peniaze v dedine (`Wallet.Gold`) - tie sa uz nestratia, platia sa nimi upgrady a casino
- peniaze z dungeonu (`Wallet.RunGold`) - co hrac nazbiera pocas runu, kazdy run zacina na 0

Do dediny sa pripocitaju az ked run skonci. Cez UP vsetky, pri smrti sa cast strati.

Ako sa zbieraju:

1. Ked nepriatel zomrie, `GoldDrop` z neho vyhodi mince (`Assets/Prefabs/Pickups/Gold.prefab`). 1 minca = 1 zlato.
2. Kolko ich padne je v prefabe nepriatela v `GoldDrop` (`Min Gold`, `Max Gold`).
3. Hlbsie poschodia davaju viac. Pocet sa vynasobi `GoldMultiplier` a zaokruhli nahor. S `Extra Gold Per Floor` 0.25 je to x1 na 1. poschodi, x1.25 na 2. az x2 na 5. (ako v GDD), potom sa to este vynasobi obtiaznostou.
4. Minca k hracovi priletie, ked je blizsie ako 1.5 policka (`Magnet Radius` na `GoldPickup`). Ked je miestnost vycistena, priletia vsetky mince v nej.
5. Na zemi sa minca toci (`Spin Frames`), pri hracovi prehra `Collect Frames` a zmizne. Rychlost je `Frame Time`. Ikona v HUD a v dedine je prvy frame otacania.
6. Co ostane lezat, sa pri zostupe na dalsie poschodie zmaze spolu s miestnostou.

Smrt a obtiaznost: kolko % penazi z dungeonu sa strati je v `Assets/Data/Difficulty.asset` (Easy 50, Medium 75, Hard 100 podla GDD). Aktualna obtiaznost je v `GameSettings.Difficulty`, zatial je vzdy Medium. Ked bude obrazovka na vyber obtiaznosti, staci tam nastavit napr. `GameSettings.Difficulty = Difficulty.Hard`.

`Wallet` (staticky):

- `Gold`, `Add(x)`, `TrySpend(x)` - peniaze v dedine
- `RunGold`, `AddRunGold(x)` - peniaze z dungeonu
- `StartRun()` - vynuluje `RunGold`, vola ho `DungeonManager` na starte
- `LoseRunGold(percent)` - pri smrti
- `BankRunGold()` - presunie `RunGold` do `Gold`
- event `Changed` - pri kazdej zmene, na to sa napaja UI

Hra zacina s 0 (`Wallet.StartingGold`). Zatial sa nic neuklada, po zastaveni Play modu su peniaze aj tiery zase na nule. Ked chces testovat dedinu bez hrania dungeonu, docasne zmen `StartingGold`.

## Truhlice a health elixiry

Truhlice (`Assets/Prefabs/Dungeon/Chest.prefab`, skript `Chest`):

1. Pri stavbe poschodia `DungeonManager` vyberie nahodne 1 - 2 miestnosti okrem startovej (`DungeonConfig > Chests Per Floor`) a polozi do nich truhlicu.
2. Truhlica stoji na nahodnom bode z `Chest Points` v prefabe miestnosti. Su v rohoch, mimo dveri a stredu, kde sa objavi UP/DOWN. Miestnost bez `Chest Points` truhlicu nedostane.
3. Otvori sa cez E, ked pri nej hrac stoji a miestnost je vycistena. Pocas boja nejde.
4. Vypadne z nej 15 - 25 minci (`Min Gold`, `Max Gold`, nasobi sa `GoldMultiplier` ako pri nepriateloch) a s 50 % sancou health elixir (`Elixir Chance`). Vsetko hned prileti k hracovi.
5. Animacia: `Idle Frames` (zatvorena, framy 0 - 3) a `Open Frames` (otvaranie, framy 4 - 9).

Health elixiry (`Assets/Prefabs/Pickups/HealthElixir.prefab`):

- padaju z truhlic a z nepriatelov. Nepriatel ma `ElixirDrop` so sancou `Chance` 0.05 (5 %).
- Q vypije jeden a vylieci 40 % max HP (`Heal Percent` na `ElixirDrinker` na hracovi). Pri plnych HP sa nevypije.
- hrac si do dungeonu berie vsetky elixiry. Ked prezije (UP alebo vyhra), co mu ostalo sa ulozi na dalsi run. Ked zomrie, strati vsetky.
- pocet je v save (`elixirs`). Na zaciatku runu sa v save nastavi na 0, takze ked sa hra zavrie pocas runu, je to ako smrt.

`Elixirs` (staticky, podobne ako `Wallet`):

- `Banked` - ulozene medzi runmi, `Carried` - co ma hrac pri sebe v dungeone, `Total` - spolu
- `StartRun()` - presunie vsetky ulozene k hracovi, vola ho `DungeonManager` na starte
- `AddCarried(x)`, `TryUseCarried()` - zobratie a vypitie
- `LoseCarried()` - pri smrti, `BankCarried()` - na konci runu ulozi co ostalo
- event `Changed` - pri kazdej zmene, na to sa napaja UI a save

Minca aj elixir dedia z `Pickup` (`Scripts/Items`), ten robi rozsypanie, magnet a prilet k hracovi. Nova zbieratelna vec je skript z `Pickup`, ktory v `Collect()` povie, co sa ma stat.

## Scaling nepriatelov

Ked `Room` spawne nepriatela, vynasobi mu HP a damage, a `GoldDrop` vynasobi zlato. Nasobok = poschodie x obtiaznost.

- poschodie - `DungeonConfig`: `Extra Health / Damage / Gold Per Floor`. 1. poschodie je x1, kazde dalsie prida tolko % (0.1 = +10 %).
- obtiaznost - `Difficulty.asset`: nasobok pre Easy / Medium / Hard (HP a damage 0.75 / 1 / 1.25 podla GDD, gold zatial tiez 0.75 / 1 / 1.25).

Priklad: Hard, 3. poschodie, `Extra Health Per Floor` 0.1 -> HP x 1.2 x 1.25 = x1.5. Slime s 15 HP ma 22 HP (zaokruhlene).

Damage: `Health.DamageMultiplier` nasobi damage, ktory postava dava. Pouziva ho mec (`MeleeAttack`), fireball (`ProjectileAttack`) aj dotyk (`ContactDamage`). Hrac ma vzdy 1.

## Finalny boss

Prefab `Assets/Prefabs/Enemies/FinalBoss.prefab`, skript `FinalBoss`. V `DungeonConfig > Bosses` je na poslednom poschodi (`Last Floor`, zatial 5, neskor 21). Spawne sa v poslednej nevycistenej miestnosti. HP a damage sa mu nasobia ako ostatnym (poschodie x obtiaznost).

1. faza (nad 50 % HP), bez bomb:
- ide k hracovi
- charge - kazdych 6 s zastane, pod nim sa ukaze cerveny kruh (1 s) a potom sa rozbehne rovno na hraca. Ked hraca trafi, da `Charge Damage`. Da sa uhnut.
- summon - kazdych 12 s privola 2 nepriatelov (`Summon Prefabs`). Miestnost na nich neceka, len na bossa.

Pri 50 % HP: na 1.5 s je nesmrtelny a stoji, vypne sa `Phase1Visual` a zapne `Phase2Visual`.

2. faza:
- drzi sa 4 - 6 policok od hraca, je o 30 % rychlejsi
- bomby - kazdych 3 s hodi 1 - 3 bomby (`Bomb`). Prva leti na hraca, dalsie okolo. Bomba dopadne, 1 s ukazuje cerveny kruh a potom vybuchne - zrani vsetko v kruhu.
- kruh striel - kazdych 5 s vystreli 8 fireballov do vsetkych stran

Smrt: `DungeonManager.Instance.WinRun()` - zastavi hru a ukaze win screen, CONTINUE na nom ukaze run summary s VICTORY.

Vsetky casy a damage su na komponente `FinalBoss` v prefabe.

## Hudba a zvuky

- `MusicPlayer` - jeden objekt pre vsetky sceny (DontDestroyOnLoad), vytvori sa sam pri prvom `MusicPlayer.Play(clip)`. Skladbu opakuje dookola a pri zmene ich 1.5 s prelina. Hlasitost berie z `VolumeSettings.Music` (slider Music v nastaveniach).
- `SceneMusic` - na objekte `Music` v MainMenu, Village a Dungeon, na starte pusti svoju skladbu (`Music`). Ked uz hra ta ista, nic sa nestane.
- boss - `FinalBoss` pusti skladbu z `Music` vo svojom prefabe, ked sa spawne. Po jeho smrti hudba stichne.

Skladby su v `Assets/Audio/Music` nastavene na `Streaming` a `Vorbis`, aby nezaberali pamat.

Zvuky (`Assets/Audio/Sfx`) hra `SoundEffects` - tiez jeden objekt pre vsetky sceny, vytvori sa sam pri prvom `SoundEffects.Play(clip)`. Hlasitost berie z `VolumeSettings.Sfx` (slider Sound effects v nastaveniach). Kazdy zvuk ma trochu inu vysku (+-6 %), aby sa rovnaky mec neopakoval stale rovnako. Ten isty zvuk pusteny 2x do 0.05 s zahra len raz (3 bomby naraz, mec trafi 2 nepriatelov).

| Pole | Kde | Kedy hra |
|---|---|---|
| `Attack Sound` | `CharacterAttack` (hrac a SkeletonSwordsman `MeleeAttack`, SkeletonMage `ProjectileAttack`) | v momente utoku, po `actionDelay` |
| `Hurt Sound` | `Health` | ked postava dostane damage (hrac v scene Dungeon, nepriatelia v prefaboch) |
| `Hit Sound` | `ContactDamage` (slime) | ked slime narazi do hraca |
| `Explode Sound` | `Bomb` | vybuch bomby |
| `Charge Sound`, `Summon Sound`, `Pulse Sound` | `FinalBoss` | nabeh (ked sa ukaze cerveny kruh), privolanie nepriatelov, kruh striel |

Prazdne pole = bez zvuku. Zatial su prazdne `Hurt Sound` nepriatelov a `Charge Sound` bossa a hrac pouziva rovnaky mec ako SkeletonSwordsman. Zvuky su `Decompress On Load`, `Force To Mono` a `Normalize` (rovnako hlasne).

## Assety

- postavy, oblecenie, mece - balik Cozy People
- slime - balik Cozy Farm
- minca - `Art/Gold/gold_spin.png` (otacanie, 7 framov) a `gold_collect.png` (zobratie, 6 framov), 25 x 25
- skeleton je prefarbeny char1
- fireball je zatial len cerveny kruh
- steny, zem a dvere dungeonu - 2D Pixel Dungeon Asset Pack od Pixel_Poem (`Art/Dungeon/Dungeon_Tileset.png`) https://pixel-poem.itch.io/dungeon-assetpuck
- UP a DOWN v dungeone - `Art/Dungeon/MineShaft.png` (80 x 48). Je to `Mine Entrance Building` z balika Tiny Top-Down Village od Pixel-Deck bez kamennych stien a vezi, ostal len dreveny vchod, vozik, kolaje a naradie. https://jedimeisterx.itch.io/tiny-top-down-village-58-cute-80x80-pixel-buildings
  - UP ma vo vchode portal (`Art/Dungeon/MineShaftPortal_0` - `7`, snimky portalu z dediny orezane rovnako, bez svietiacich okien). Prepina ich `PortalEffect` na objekte `Portal` a pulzuje fialove svetlo `Glow` (Light 2D), rovnako ako pri vstupe v dedine.
  - DOWN je ten isty vchod bez portalu, s tmavou banou. Balik schody nema.
- truhlica - `Evil chest` (`Art/Dungeon/evil_chest.png`), 10 framov. Export z pixilartu bol 25x zvacseny, je zmenseny naspat na 1:1 a orezany na 32 x 40.
- health elixir - `healthpotion.png` (`Art/Items/healthpotion.png`), 5 flias po 32 x 32. Elixir pouziva druhu (`healthpotion_1`), ostatne su volne napr. na dalsie potiony.
- health bary a tabula pod texty - `MediavelFree.png` (`Art/UI/MedievalUI.png`). Tabula je bez retaze a health bar je rozdeleny na prazdny ram a vypln, aby sa dali natahovat.
- pismo - Pixeloid Sans od GGBotNet (`Art/UI/Fonts/Pixeloid`), licencia SIL Open Font License (`License.txt` vedla fontu) https://ggbot.net/fonts/
- nazov hry - `UI_Font_B.png` z `UI_Wood_Fonts` (`Art/UI/Fonts/UI_Font_B.png`). Chybala v nom cislica 9, je dokreslena z druheho fontu z balika.
- hudba - z Pixabay, Pixabay Content License (zadarmo, autora netreba uvadzat) https://pixabay.com/service/license-summary/
  - menu - Atmosphere Dark Fantasy (Dungeon synth)(Piano Verse.) od DeusLower (`Audio/Music/MainMenu.mp3`)
  - dedina - Embers on the Flagstone (Full version) od kaazoom (`Audio/Music/Village.mp3`)
  - dungeon - Obsidian Halls od MenielDM (`Audio/Music/Dungeon.mp3`)
  - boss - Battle Boss Fight Game Music od alex-morgan (`Audio/Music/FinalBoss.mp3`)
- zvuky - z Pixabay, tiez Pixabay Content License (`Audio/Sfx`)
  - mec - Hit Swing Sword Small 2 od freesound_community (`SwordSwing.mp3`)
  - hrac dostane damage - GRUNT 1 od freesound_community (`PlayerHurt.mp3`)
  - fireball maga - Fireball Whoosh 1 od floraphonic (`MageCast.mp3`)
  - slime - Slime Impact od Universfield (`SlimeAttack.mp3`)
  - boss privola nepriatelov - Necromancer spell 2 od Yodguard (`BossSummon.mp3`)
  - boss kruh striel - Magic Burst od humordome (`BossPulse.mp3`)
  - bomba - Small Explosion Blast Impact od biww (`BombExplode.mp3`)

Baliky su kupene, licencia dovoluje ich pouzit a upravit.
