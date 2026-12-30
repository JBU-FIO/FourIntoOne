# 코드 요약

이 문서는 프로젝트에서 **직접 작성한 C# 스크립트만** 정리합니다. Unity 기본 템플릿이 제공한 `Assets/TutorialInfo/*`(Readme.cs, ReadmeEditor.cs)와 패키지 코드는 포함하지 않습니다.

`AI_CODING_RULES.md` 1번 규칙에 따라, 코드를 수정하면 이 문서도 함께 갱신합니다.

## Assets/Scripts/Core

### Singleton.cs
- **경로**: `Assets/Scripts/Core/Singleton.cs`
- **역할**: 씬 전환 간 유지되는 매니저용 제네릭 싱글톤 베이스 클래스(`DontDestroyOnLoad`).
- **주요 클래스**: `Singleton<T>` (abstract MonoBehaviour, `[NoAutoStaticsCleanup]`)
- **public 메서드**: 없음 (static 프로퍼티 `Instance`만 제공)
- **이벤트**: 없음
- **필요 컴포넌트**: 없음 (상속 전용 베이스 클래스)

### GameEnums.cs
- **경로**: `Assets/Scripts/Core/GameEnums.cs`
- **역할**: 게임 전역에서 쓰는 enum 모음.
- **주요 타입**: `GameState`(Boot/MainMenu/Overworld/Battle/Result), `BattleState`(Preparing/TurnInProgress/Victory/Defeat), `TeamType`(Party/Enemy), `ActionType`(Attack/Skill/Item/Defend/Flee)
- **public 메서드**: 없음
- **이벤트**: 없음
- **필요 컴포넌트**: 없음

## Assets/Scripts/Data

### CharacterTableData.cs
- **경로**: `Assets/Scripts/Data/CharacterTableData.cs`
- **역할**: `Character.csv`(규칙 11 데이터 테이블)로부터 생성되는 테이블 전용 ScriptableObject. `CharacterTableImporter`가 값을 채우며, Inspector에서 직접 고치면 다음 임포트 때 덮어써짐.
- **주요 클래스**: `CharacterTableData` (ScriptableObject)
- **public 메서드**: `ApplyRow(string id, string nameKey, int maxHp, int maxMp, int attack, int defense, int speed)`
- **public 프로퍼티**: `Id`, `NameKey`, `MaxHp`, `MaxMp`, `Attack`, `Defense`, `Speed` (모두 읽기 전용)
- **이벤트**: 없음
- **필요 컴포넌트**: 없음 (ScriptableObject 에셋, `Assets/Data/Generated/Character/<id>.asset`로 생성됨)

## Assets/Scripts/Battle

### UnitStats.cs
- **경로**: `Assets/Scripts/Battle/UnitStats.cs`
- **역할**: 유닛 기본 스탯 데이터. `[CreateAssetMenu]`로 생성하는 ScriptableObject(`FourIntoOne/Unit Stats`).
- **주요 클래스**: `UnitStats` (ScriptableObject) — 필드: `unitName`, `maxHp`, `maxMp`, `attack`, `defense`, `speed`
- **public 메서드**: 없음
- **이벤트**: 없음
- **필요 컴포넌트**: 없음 (ScriptableObject 에셋)

### BattleUnit.cs
- **경로**: `Assets/Scripts/Battle/BattleUnit.cs`
- **역할**: 전투 중인 유닛 1체의 런타임 상태(현재 HP/MP, 팀, 생존 여부) 보관.
- **주요 클래스**: `BattleUnit` (MonoBehaviour)
- **public 메서드**: `Initialize(UnitStats stats, TeamType team)`, `TakeDamage(int rawDamage) : int`, `Heal(int amount)`
- **public 프로퍼티**: `Team`, `UnitName`, `MaxHp`, `MaxMp`, `Attack`, `Defense`, `Speed`, `CurrentHp`, `CurrentMp`, `IsAlive`
- **이벤트**: 없음
- **필요 컴포넌트**: `[SerializeField] UnitStats baseStats` (프리팹에 비어 있어도 `Initialize`로 런타임 할당됨)

## Assets/Scripts/Managers

### GameManager.cs
- **경로**: `Assets/Scripts/Managers/GameManager.cs`
- **역할**: 게임 전체 상태(부팅/메인메뉴/오버월드/전투/결과) 관리, 전투 진입점 제공.
- **주요 클래스**: `GameManager : Singleton<GameManager>`
- **public 메서드**: `ChangeState(GameState newState)`, `StartBattle(List<UnitStats> partyData, List<UnitStats> enemyData)`, `OnBattleFinished(bool victory)`
- **주고받는 이벤트**: 발행 `OnStateChanged(GameState)`. `BattleManager`가 전투 종료 시 `OnBattleFinished`를 직접 호출(이벤트 구독 아님).
- **필요 컴포넌트**: 없음 (싱글톤 전용 오브젝트에 단독 부착)

### BattleManager.cs
- **경로**: `Assets/Scripts/Managers/BattleManager.cs`
- **역할**: 전투 시작 → 턴 진행 → 승패 판정 → 종료 흐름 제어. 적 턴은 랜덤 타겟팅 AI로 자동 처리.
- **주요 클래스**: `BattleManager : Singleton<BattleManager>`
- **public 메서드**: `StartBattle(List<UnitStats> partyData, List<UnitStats> enemyData)`, `ExecuteAttack(BattleUnit actor, BattleUnit target)`
- **주고받는 이벤트**: 발행 `OnActorTurnReady(BattleUnit)`, `OnBattleEnded(bool victory)`. 구독하는 이벤트는 없고, `TurnManager`/`UnitManager`/`UIManager`/`GameManager`를 직접 호출.
- **필요 컴포넌트**: Inspector에 `partySpawnPoints`(`List<Transform>`), `enemySpawnPoints`(`List<Transform>`) 연결 필요. 씬에 `UnitManager`/`TurnManager`/`UIManager`/`GameManager` 싱글톤 존재 필요.

### TurnManager.cs
- **경로**: `Assets/Scripts/Managers/TurnManager.cs`
- **역할**: 속도(Speed) 스탯 내림차순으로 매 라운드 행동 순서를 큐로 구성, 라운드 도중 사망한 유닛은 건너뜀.
- **주요 클래스**: `TurnManager : Singleton<TurnManager>`
- **public 메서드**: `ResetTurns()`, `AdvanceTurn() : BattleUnit`
- **주고받는 이벤트**: 발행 `OnRoundStart(int roundNumber)`, `OnTurnStart(BattleUnit)`
- **필요 컴포넌트**: 씬에 `UnitManager` 싱글톤 필요 (`AllUnits` 조회용)

### UnitManager.cs
- **경로**: `Assets/Scripts/Managers/UnitManager.cs`
- **역할**: 현재 전투에 참가 중인 파티/적 유닛 스폰, 생존 목록 조회, 전멸 판정.
- **주요 클래스**: `UnitManager : Singleton<UnitManager>`
- **public 메서드**: `SpawnUnit(UnitStats stats, TeamType team, Transform spawnPoint) : BattleUnit`, `GetAliveUnits(TeamType team) : List<BattleUnit>`, `IsTeamWiped(TeamType team) : bool`, `ClearBattle()`
- **주고받는 이벤트**: 없음
- **필요 컴포넌트**: Inspector에 `unitPrefab`(`BattleUnit`) 연결 필요

### UIManager.cs
- **경로**: `Assets/Scripts/Managers/UIManager.cs`
- **역할**: 실제 UI(Canvas 등)가 아직 없어, 전투 흐름이 발행하는 이벤트를 중계만 하는 퍼사드.
- **주요 클래스**: `UIManager : Singleton<UIManager>`
- **public 메서드**: `ShowMessage(string message)`, `RefreshUnitStats(BattleUnit unit)`, `RefreshTurnOrder(List<BattleUnit> order)`, `ToggleActionMenu(bool show)`, `ShowBattleResult(bool victory)`
- **주고받는 이벤트**: 발행 `OnMessage(string)`, `OnUnitStatsChanged(BattleUnit)`, `OnTurnOrderChanged(List<BattleUnit>)`, `OnActionMenuToggled(bool)`, `OnBattleResultShown(bool)`
- **필요 컴포넌트**: 없음 (추후 실제 UI 뷰 스크립트가 위 이벤트들을 구독해야 함)

### SoundManager.cs
- **경로**: `Assets/Scripts/Managers/SoundManager.cs`
- **역할**: BGM/SFX 재생.
- **주요 클래스**: `SoundManager : Singleton<SoundManager>`
- **public 메서드**: `PlayBgm(AudioClip clip, float volume = 1f)`, `StopBgm()`, `PlaySfx(AudioClip clip, float volume = 1f)`
- **주고받는 이벤트**: 없음
- **필요 컴포넌트**: `AudioSource` 2개(`bgmSource`, `sfxSource`) — 비어 있으면 `Awake`에서 자동 추가됨

### InputManager.cs
- **경로**: `Assets/Scripts/Managers/InputManager.cs`
- **역할**: `InputSystem_Actions` 에셋의 "UI" 액션맵(Navigate/Submit/Cancel/Point/Click)을 이벤트로 중계.
- **주요 클래스**: `InputManager : Singleton<InputManager>`
- **public 메서드**: 없음 (public 프로퍼티 `InputEnabled` 제공)
- **주고받는 이벤트**: 발행 `OnNavigate(Vector2)`, `OnSubmit()`, `OnCancel()`, `OnPoint(Vector2)`, `OnClick()`
- **필요 컴포넌트**: Inspector에 `inputActions`(`InputActionAsset`, `Assets/InputSystem_Actions.inputactions`) 연결 필요

## Assets/Editor

### BattleSceneSetup.cs
- **경로**: `Assets/Editor/BattleSceneSetup.cs`
- **역할**: `SampleScene`에 매니저 오브젝트·스폰 포인트·`BattleUnit` 프리팹을 한 번에 세팅하는 에디터 전용 도구. 이미 세팅된 항목은 건너뛰어 여러 번 실행해도 안전함(idempotent).
- **주요 클래스**: `BattleSceneSetup` (static, Editor 전용)
- **public 메서드**: `Run()` — 메뉴 `FourIntoOne/Setup/Create Battle Scene Managers`에서 실행
- **주고받는 이벤트**: 없음
- **필요 컴포넌트**: 없음 (에디터 메뉴로 실행, 런타임 빌드에는 포함되지 않음)

## Assets/Editor/DataImport

### CharacterTableImporter.cs
- **경로**: `Assets/Editor/DataImport/CharacterTableImporter.cs`
- **역할**: `Assets/Data/Tables/Character.csv`를 읽어 `Assets/Data/Generated/Character/`의 `CharacterTableData` 에셋으로 변환하는 규칙 11 데이터 임포터(에디터 전용). CSV가 바뀌면 `OnPostprocessAllAssets`로 자동 재임포트되고, 메뉴로도 수동 실행 가능. id로 행을 찾아 기존 에셋을 갱신하며(삭제 후 재생성 아님), 테이블에서 사라진 id는 경고만 남기고 자동 삭제하지 않음. 필수 열 누락/빈 값/숫자 형식 오류/ID 중복이 있으면 콘솔에 파일·행·열을 남기고 전체 임포트를 건너뜀(기존 값 유지).
- **주요 클래스**: `CharacterTableImporter : AssetPostprocessor` (static)
- **public 메서드**: `ReimportAll()` — 메뉴 `Tools/Data/Reimport All`에서 실행
- **주고받는 이벤트**: 없음
- **필요 컴포넌트**: 없음 (에디터 전용, `CharacterTableData` 타입과 `Assets/Data/Tables/Character.csv`에 의존)

## 제외한 파일

- `Assets/TutorialInfo/Readme.cs`, `Assets/TutorialInfo/Editor/ReadmeEditor.cs` — Unity 기본 템플릿이 생성한 코드로 직접 작성하지 않았으므로 제외.
