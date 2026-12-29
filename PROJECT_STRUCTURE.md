# Структура проєкту Shadows of Riralds

Шпаргалка по директоріях Unity-проєкту: де що лежить і куди складати нові файли.

---

## Дерево папок (`Assets/`)

```text
Assets/
├── _Project/                     # Увесь контент проєкту (завжди зверху в Unity)
│   ├── Art/                      # Увесь 3D-візуал і шейдери
│   │   ├── Characters/
│   │   │   ├── Player/           # модель гравця + Animations/
│   │   │   └── Enemies/          # по папці на ворога: Goblin/, Gnome/, Knight/
│   │   │                         # (усередині кожної: .fbx, Animations/, Materials/, Textures/)
│   │   ├── Weapons/              # зброя за типами (по папці на кожну зброю: .fbx + текстури + .mat)
│   │   │   ├── Guns/             # вогнепальна (Gun_M41D, Weapon_Rifle_Tactical, Weapon_SMG_Compact)
│   │   │   ├── Staffs/           # посохи (Weapon_Staff_Arcane, Weapon_Staff_Crimson)
│   │   │   └── Swords/           # мечі (Weapon_Sword_Assassin, Weapon_Sword_Runeblade)
│   │   ├── Environment/          # оточення (розділене за типом файлів)
│   │   │   ├── Models/           # .fbx -> Rooms/, Decor/, Doors/, Shop/
│   │   │   ├── Textures/         # .png -> Rooms/Shared/, Decor/, Doors/, Shop/
│   │   │   └── Materials/        # .mat -> Rooms/, Decor/, Doors/, Shop/
│   │   └── Shared/               # спільні шейдери та VFX (PortalVFX.shader)
│   │
│   ├── Audio/                    # Весь звук
│   │   ├── Music/                # музика рівнів / меню
│   │   ├── SFX/                  # постріли, кроки, удари, двері, UI
│   │   └── Mixers/               # AudioMixer-и
│   │
│   ├── Data/                     # ScriptableObjects (баланс і конфіги)
│   │   ├── Weapons/              # характеристики зброї (WeaponData .asset)
│   │   └── Enemies/              # характеристики ворогів
│   │
│   ├── Editor/                   # Тільки Editor-інструменти (у фінальний білд не потрапляють)
│   │                             # SetupDecorMaterials.cs (меню Tools -> Environment / Weapons)
│   ├── Prefabs/                  # Готові префаби (які НЕ вантажаться через Resources.Load)
│   │   ├── Player/               # префаб гравця
│   │   ├── Enemies/              # enemy, gnom, Knight
│   │   ├── Combat/               # кулі, снаряди, спели (Bullet.prefab)
│   │   └── Environment/          # ворота, спавнери, декор, магазин (Gates, Spawner)
│   │
│   ├── Scenes/                   # Усі сцени гри (SampleScene.unity, Test.unity)
│   │
│   ├── Scripts/                  # Весь C# код, розбитий за системами
│   │   ├── Player/               # керування гравцем, камера
│   │   ├── Enemies/              # AI ворогів, спавнери
│   │   ├── Weapons/              # стрільба, зброя, дані зброї
│   │   ├── Level/                # генератор кімнат, двері, портали, тригери
│   │   └── UI/                   # HUD, меню, інвентар, магазин
│   │
│   └── UI/                       # 2D-графіка та шрифти інтерфейсу
│       ├── Sprites/              # іконки, приціли, HUD-спрайти
│       └── Fonts/                # шрифти
│
├── Resources/
│   └── Prefabs/                  # ТІЛЬКИ кімнати (Room*_test, Room1_1) для Resources.Load!
│                                 # Більше НІЧОГО сюди не класти (усе звідси примусово йде в білд).
│
└── Settings/                     # Системні налаштування Unity (URP, Volume, InputSystem)
```

---

## Швидка таблиця: що куди складати

| Що додається | Куди класти |
| :--- | :--- |
| Новий **ворог** (модель + анімації + текстури + матеріал) | `Assets/_Project/Art/Characters/Enemies/<Назва>/` |
| Нова **зброя** (меч / посох / пушка) | `Assets/_Project/Art/Weapons/<Swords \| Staffs \| Guns>/<Назва>/` |
| Новий **декор / двері / кімната / магазин** | `.fbx` -> `Assets/_Project/Art/Environment/Models/<Категорія>/`<br>`.png` -> `Assets/_Project/Art/Environment/Textures/<Категорія>/`<br>`.mat` -> `Assets/_Project/Art/Environment/Materials/<Категорія>/` |
| Новий **шейдер** або **VFX** | `Assets/_Project/Art/Shared/` |
| Готовий **префаб** (ворог, куля, декор, двері) | `Assets/_Project/Prefabs/<Категорія>/` |
| Префаб **кімнати для `LevelGenerator`** | `Assets/Resources/Prefabs/` |
| Новий **C# скрипт** | `Assets/_Project/Scripts/<Player \| Enemies \| Weapons \| Level \| UI>/` |
| Скрипт **лише для Unity Editor** (меню, тулзи) | `Assets/_Project/Editor/` |
| **Звук / музика** | `Assets/_Project/Audio/<SFX \| Music \| Mixers>/` |
| **Іконка / спрайт / шрифт** для UI | `Assets/_Project/UI/<Sprites \| Fonts>/` |
| **ScriptableObject** (статси зброї/ворогів) | `Assets/_Project/Data/<Weapons \| Enemies>/` |

---

## 3 золоті правила для команди

1. **У `Resources/` не класти нічого зайвого** — тільки те, що реально завантажується через `Resources.Load(...)` у коді.
2. **Усі файли називати англійською в `PascalCase`** — без кирилиці, зайвих пробілів і суфіксів `(2)` / `backup` (наприклад, `Prop_Wooden_Barrel.fbx`).
3. **У Unity переносити файли тільки всередині Unity Editor** (або парами `файл` + `файл.meta`), щоб не злітали GUID-посилання в префабах і сценах.
