# 에셋 출처

## 텍스처 — Poly Haven (CC0, 출처 표기 의무 없음 · 상업 이용 가능)
https://polyhaven.com

`Assets/Resources/Env/` (1K, 색 + 노멀맵)

| 용도 | 에셋 |
|---|---|
| 진흙땅 | brown_mud_02 |
| 마을길 | road_damaged |
| 논흙/흙길 | farm_soil |
| 마른 풀 | withered_grass |
| 기와 | grey_roof_tiles |
| 초가지붕 | reed_roof_03 |
| 함석 | corrugated_iron_02 |
| 회벽 | grey_plaster |
| 흙벽 | clay_plaster |
| 나무판 | dark_wooden_planks |
| 돌담 | stacked_stone_wall |
| 콘크리트 | dirty_concrete |
| 나무껍질 | bark_brown_02 |
| 이끼 바위 | mossy_rock |

## 사운드
모든 효과음(총성, 빗소리, 천둥, 징, UI 등)은 코드로 합성 (`Assets/Scripts/Core/SFX.cs`).

## 좀비 모델 — Quaternius "Animated Zombie" (CC0)
https://quaternius.com/packs/animatedzombie.html

`Assets/Resources/Zombies/ZombieSmooth.fbx`, `ZombieTexture.png`
애니메이션: Idle, Walk, Run, Crawl, Bite

## 실사 망자 — Mixamo (Adobe, 무료 · 게임 내 사용 가능)
https://www.mixamo.com — 사용자 계정으로 내려받음

`Assets/Resources/Mixamo/Romero.dae` (텍스처 4K → 1K JPG로 축소)
동작 (`Mixamo/Anims/`): Zombie Idle(Twitching) · Walking · Run · Attack(Swipe) · Death · Reaction Hit(Stumble Back) · Scream · Crawl

## 소품 모델 — Poly Haven (CC0)
https://polyhaven.com/models — FBX 1K + diffuse/normal 1K (잎사귀는 알파를 합쳐 PNG)

`Assets/Resources/Props/`: ceramic_pot(장독대 옹기) · small_lpg_tank · barrel_03 · plastic_crate_02 · old_military_crate ·
rock_09 · moon_rock_02 · shrub_03 · shrub_sorrel_01 · street_lamp_02 · painted_wooden_bench · stone_fire_pit ·
metal_trash_can · rusted_spade_01 · machete(근접 무기) · stick_grenade(수류탄)

## 1인칭 총 — Poly Haven (CC0)
`Assets/Resources/Props/` service_pistol (권총), bolt_action_rifle_7_62 (저격총, 조준경·감개는 _acc 텍스처)

## 글꼴 — 나눔고딕·나눔명조 (SIL Open Font License, Google Fonts)
`Assets/Resources/Fonts/` — 휴대폰에서 한글이 깨지지 않도록 게임에 포함 (라이선스 전문: OFL-Nanum.txt)

## 총소리 (실제 녹음, CC0)
- **The Free Firearm Sound Library** — Ben Jaszczak, Brian Nelson, Kevin Heras, Matthew Nanney (Still North Media). CC0.
  출처: https://opengameart.org/content/the-free-firearm-sound-library
  → `Assets/Resources/Sounds/Guns/` (한 발씩 잘라 44.1kHz OGG로 변환, 무기마다 음높이 조정은 `Core/SFX.cs` `GunRec`)
- 장전 소리 (CC0, OpenGameArt): gun-reload-sounds, gun-reload-sound-effects (singlebullet, clipload)
  → `Assets/Resources/Sounds/Mech/` (magout·magin·bolt·rack·shellin)

## 총 모델 (CC0)
- **Ultimate Gun Pack — Quaternius** (CC0), OpenGameArt 사본: https://opengameart.org/content/low-poly-guns-pack
- **M4A1 Assault Rifle** (CC0): https://opengameart.org/content/m4a1-assault-rifle
- **Flamethrower PBR** (CC0): https://opengameart.org/content/flamethrower-pbrunity-cc0
  → `Assets/Resources/Guns/<무기id>.txt` (OBJ를 총 공간으로 미리 변환한 텍스트, `Weapons/PackGunModel.cs`가 읽음)
- **Low Poly RPG7** (CC0): https://opengameart.org/content/low-poly-rpg7 → 로켓발사기 (`Guns/rocket.txt`, 기울어진 원본을 주축 정렬)
- 유탄발사기 M79·연발 유탄발사기: Quaternius 산탄총(SawedOff·Shotgun_4)의 총열을 굵게 변형 (`Guns/m79.txt`, `Guns/mgl.txt`)

## 망자 소리 (실제 녹음, CC0 · OpenGameArt)
- Zombies Sound Pack (zombies.zip) — 그르렁·피격·죽음 · https://opengameart.org/content/zombies-sound-pack
- Zombie/Skeleton/Monster Voice Effects — 비명·죽음 · https://opengameart.org/content/zombie-skeleton-monster-voice-effects
- Undead Moans · https://opengameart.org/content/undead-moans
- Zombie Noises and Moans · https://opengameart.org/content/zombie-noises-and-moans
- Zombie Moans 01 (emopreben) · https://opengameart.org/content/zombie-moans-01-by-emopreben
  → `Assets/Resources/Sounds/Zombie/` (growl·hurt·scream·die·moan_N.ogg, 모노 44.1kHz, 앞뒤 무음 자름)

## 발소리 (CC0)
- Different steps on wood, stone, leaves, gravel and mud ([kdd]) · https://opengameart.org/content/different-steps-on-wood-stone-leaves-gravel-and-mud
  → `Assets/Resources/Sounds/Steps/` (mud_1~3·stone_1~2·wood_1~3, 모노·음량 맞춤)

## 괴이의 산 괴물 — Mixamo (Adobe, 무료 · 게임 내 사용 가능)
`Assets/Resources/Monsters/<이름>/` — Mutant · Warrok W Kurniawan · Parasite L Starkie · Skeletonzombie T Avelange · Nightshade J Friedrich · Demon T Wiezzorek
(텍스처 1K JPG로 축소) · 동작: Zombie Idle · Walking · Run · Attack · Death · Reaction Hit · Scream
