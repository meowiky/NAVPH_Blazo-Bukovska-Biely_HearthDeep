# Hearthdeep

Top-down roguelite v Unity 6000.3 (URP 2D). Co ma hra robit je v GDD.

## Ovladanie

- WASD - pohyb
- lave tlacidlo mysi - utok (sek tam, kam sa hrac pozera)
- E - pouzit schody (UP / DOWN)

Testovacia scena je `Assets/Scenes/SampleScene.unity`, je tam hrac a 3 nepriatelia.
Dungeon je v `Assets/Scenes/Dungeon.unity`, dedina v `Assets/Scenes/Village.unity` (klik na budovu otvori jej okno, klik na vstup spusti dungeon).

## Kde co je

```
Assets/
  Scripts/
    Characters/   pohyb, animacie a vrstvy postavy (pre hraca aj NPC)
    Combat/       zivoty, utoky, strely, mec
    Dungeon/      generovanie dungeonu, miestnosti, schody
    Enemies/      AI nepriatelov
    Player/       ovladanie hraca
    UI/           HUD, health bary, cisla damage
    Village/      budovy v dedine, ich okna, vstup do dungeonu
  Art/            obrazky (Player, Enemies, Weapons, Wearables, Placeholders, Dungeon)
  Data/
    CharacterParts/     kusy postavy - telo, oblecenie, vlasy, mece
    Weapons/            Sword.asset - tiery meca
    DungeonConfig.asset nastavenia dungeonu
  Prefabs/        nepriatelia, fireball, dungeon (miestnosti, schody), UI (HUD, DamagePopup)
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

- `CharacterMotor` hybe postavou. Nic nerozhoduje, len dostane smer.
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
  - `MeleeAttack` - mec, zasiahne vsetko pred postavou v dosahu
  - `ProjectileAttack` - hodi strelu
- `ContactDamage` - zranuje dotykom (slime)
- `Projectile` - strela, leti rovno, zmizne po zasahu alebo po 3 s

Mec: `Assets/Data/Weapons/Sword.asset` ma 4 tiery (drevo, med, zelezo, zlato), damage a reach su z GDD. Tier sa meni na postave v `MeleeAttack > Tier` alebo v kode `meleeAttack.Tier = 2`. S tierom sa zmeni aj farba meca.

## Nepriatelia

Prefaby su v `Assets/Prefabs/Enemies`.

| Prefab | Utok | HP |
|---|---|---|
| Slime | dotykom | 15 |
| SkeletonSwordsman | mec | 20 |
| SkeletonMage | fireball | 15 |

Nastavenia v `EnemyBrain`:

- `detectRange` - odkial si vsimne hraca
- `keepMin` / `keepMax` - v akej vzdialenosti od hraca sa drzi (blizsie cuva, dalej ide k nemu)
- `attackRange` / `attackCooldown` - kedy a ako casto utoci

Novy nepriatel: duplikuj prefab, zmen `Body` a cisla.

## UI

- HUD - `Assets/Prefabs/UI/HUD.prefab`, pruh zivotov hraca vlavo hore. `PlayerHealthBar` si najde hraca cez tag Player, takze v scene musi byt hrac aj HUD.
- Health bar nad nepriatelom - objekt `HealthBar` v prefabe nepriatela. `WorldHealthBar` zmensuje `Fill` podla HP. Vysku nastavis posunutim `HealthBar`.
- Cisla damage - `DamageNumbers` na postave. Pri zasahu vytvori `DamagePopup`, cislo leti hore a po chvili zmizne. Hrac ma cervene, nepriatelia zlte. Farbu a vysku menis v `DamageNumbers`.

Text je cez TextMeshPro, font LiberationSans s obrysom (`Materials/DamageNumbers.mat`).

## Dungeon

Scena `Assets/Scenes/Dungeon.unity`. Na objekte `Dungeon` je `DungeonManager`, ten pri starte postavi poschodie 1.

Ako funguje:

1. `DungeonGenerator` vyberie policka na gride, kde budu miestnosti. Start je vzdy na (0, 0), dalsie sa pridavaju vedla existujucich tak, aby sa dotykali len jednej miestnosti nech sa to vetvi a neni z toho blob.
2. `DungeonManager` na kazde policko polozi prefab miestnosti. Na (0, 0) start miestnost, inde nahodnu basic. Kazdej povie, na ktorych stranach ma susedov a kde su dvere a steny.
3. Prva start roomka je cleared.
4. V nom roomke sa spawnu enemies a locknu dvere.
5. Ked su vsetci mrtvi (`Health.IsDead` alebo zniceni), dvere sa odomknu.
6. Ked je cleared posledna miestnost, v jej strede sa objavi UP (`ExitUp`) a DOWN (`StairsDown`). Na poslednom poschodi je len UP.
7. E na DOWN - nove poschodie (stare sa zmaze, hrac ide do novej start miestnosti). E na UP - nacita sa scena z `Return Scene` (dedina).
8. Ak ma poschodie bossa, posledna nevycistena miestnost spawne len bossa namiesto nepriatelov.

| Skript | Co robi |
|---|---|
| `DungeonManager` | stavia poschodia, pocita kolko miestnosti ostava, spawne UP/DOWN, prechod dole a hore |
| `DungeonGenerator` | rozlozenie miestnosti na mriezke |
| `DungeonConfig` | asset so vsetkymi nastaveniami |
| `Room` | na prefabe miestnosti sa nachadza: spawn nepriatelov, zamykanie dveri, kedy je vycistena |
| `RoomDoor` | jedna strana miestnosti - stena alebo otvor so zamykatelnymi dverami |
| `FloorExit` | na UP/DOWN prefaboch sa nachadza: E, ked na nom hrac stoji |

Miestnost (`Assets/Prefabs/Dungeon/BasicRoom`):

```
BasicRoom      BoxCollider2D (trigger, hrac vosiel dnu), Room
├─ Floor
├─ North / East / South / West   RoomDoor
│  ├─ Wall A, Wall B   stena okolo prechodu
│  ├─ Wall Plug        zaplata otvoru, ked tam nie je sused
│  └─ Door             zamknute dvere pocas boja
└─ Spawn Points        kde sa spawnu nepriatelia
```
Kazda cela stena ma 3 casti, kus steny, dieru a dalsi kus steny. Diera je bud prechodna, docasne zatvorena dverami alebo permanentne zatvorena kusom steny -> wall plug

Nastavenia v `Assets/Data/DungeonConfig.asset`:

- `Start Room Prefab`, `Basic Room Prefabs` - miestnosti, basic sa vybera nahodne zo zoznamu
- `Room Size` - velkost miestnosti (18 x 12), musi sediet s prefabmi
- `Base Room Count` - pocet miestnosti na 1. poschodi, `Rooms Per Floor` - kolko pribudne kazde dalsie, `Max Room Count` - strop
- `Last Floor` - posledne poschodie, tam uz nie je DOWN
- `Enemies` - kto sa moze spawnut. `Min Floor` / `Max Floor` - na ktorych poschodiach, `Weight` - ako casto (vacsie = castejsie)
- `Enemies Per Room` - min a max nepriatelov v miestnosti, `Extra Enemies Per Floor` - kolko pribudne za kazde poschodie
- `Bosses` - poschodie + prefab bossa
- `Stairs Down Prefab`, `Exit Up Prefab` - schody

Na objekte `Dungeon` v scene:

- `Return Scene` - scena dediny (`Village`). Musi byt aj v File > Build Profiles > Scene List.
- `On Floor Started` - zavola sa pri kazdom novom poschodi s jeho cislom (napr. heal 50 % HP)
- `On Run Ended` - zavola sa pred navratom do dediny (napr. ulozit zlato)
- v kode: `DungeonManager.Instance.CurrentFloor` - aktualne poschodie

Nova miestnost: duplikuj `BasicRoom`, uprav a pridaj do `Basic Room Prefabs`. Velkost musi sediet s `Room Size`, otvory v strede stien (3 policka) a stred nechaj volny pre UP/DOWN.

## Dedina

Scena `Assets/Scenes/Village.unity`, je prva v Scene Liste, takze hra startuje tu. Je to staticka obrazovka bez hraca, vsetko sa ovlada klikanim mysou.

Rozlozenie: hore skala so vstupom do dungeonu, pod nim namestie s Blacksmith (vlavo) a Alchemist (vpravo), nizsie Shieldmaster (vlavo) a Casino (vpravo), dole Town Hall s domcekmi. Zatial su to len farebne stvorce (`Art/Dungeon/Square.png`) s nazvom.

| Skript | Co robi |
|---|---|
| `Building` | na budove, klik otvori jej `Window`, podla tieru ukaze spravny vzhlad a nazov |
| `BuildingWindow` | okno budovy v `VillageUI`, naraz je otvorene len jedno, zatvara sa tlacidlom X alebo Esc |
| `TierUpgrade` | na kazdom okne, ukaze tier a tlacidlo Rebuild / Upgrade |
| `BuildingStatsView` | zaklad pre okna so statistikami, ukaze stlpce Current a Next |
| `BlacksmithStats`, `TownHallStats`, `ShieldmasterStats`, `AlchemistStats` | statistiky danej budovy, kazda cita svoj asset |
| `VillageProgress` | tiery vsetkych budov (`BuildingType`), staticky |
| `DungeonEntrance` | na vstupe do dungeonu, klik nacita `Dungeon Scene` |

### Tiery

Kazda budova ma 4 stavy: Ruin (0), Tier 1, Tier 2, Tier 3. Vsetky zacinaju ako Ruin. Upgrade je zatial zadarmo (tlacidlo v okne), cena pribudne ked bude zlato.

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

Peniaze su v `Wallet` (staticky): `Gold`, `Add(x)`, `TrySpend(x)`, event `Changed`. Zatial je to dummy zostatok, zacina na 100 a po zastaveni Play modu sa resetuje. Ked bude zlato, pridavat ho cez `Wallet.Add` (napr. z dropov alebo v `On Run Ended`) a casino bude fungovat bez zmeny.

Klikanie ide cez `EventSystem` a `Physics2DRaycaster` na kamere (projekt ma len novy Input System, `OnMouseDown` nefunguje). Nova klikatelna vec potrebuje `Collider2D` a `IPointerClickHandler`.

`Dungeon` ma v `Return Scene` nastavenu `Village`, takze UP v dungeone vrati hraca do dediny.

## Assety

- postavy, oblecenie, mece - balik Cozy People
- slime - balik Cozy Farm
- skeleton je prefarbeny char1
- fireball je zatial len cerveny kruh
- miestnosti a schody v dungeone su zatial len farebne stvorce (`Art/Dungeon/Square.png`)
- health bary su zatial obycajne obdlzniky (`Art/Placeholders/pixel.png`), pismo nie je pixelove

Baliky su kupene, licencia dovoluje ich pouzit a upravit.
