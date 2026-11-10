# Hearthdeep

Top-down roguelite v Unity 6000.3 (URP 2D). Co ma hra robit je v GDD.

## Ovladanie

- WASD - pohyb
- lave tlacidlo mysi - utok (sek tam, kam sa hrac pozera)

Testovacia scena je `Assets/Scenes/SampleScene.unity`, je tam hrac a 3 nepriatelia.

## Kde co je

```
Assets/
  Scripts/
    Characters/   pohyb, animacie a vrstvy postavy (pre hraca aj NPC)
    Combat/       zivoty, utoky, strely, mec
    Enemies/      AI nepriatelov
    Player/       ovladanie hraca
  Art/            obrazky (Player, Enemies, Weapons, Wearables, Placeholders)
  Data/
    CharacterParts/   kusy postavy - telo, oblecenie, vlasy, mece
    Weapons/          Sword.asset - tiery meca
  Prefabs/        nepriatelia a fireball
  Shaders/, Materials/   shader na farbenie oblecenia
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

## Boj

- `Health` - zivoty a tim (Player / Enemy). Utok nezrani vlastny tim.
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

## Assety

- postavy, oblecenie, mece - balik Cozy People
- slime - balik Cozy Farm
- skeleton je prefarbeny char1
- fireball je zatial len cerveny kruh

Baliky su kupene, licencia dovoluje ich pouzit a upravit.
