# Actor Feature 컴포지션 구조 설계

- 날짜: 2026-07-16
- 범위: `ActorPlayer`의 이동/공격/애니메이션/FSM/체력 로직을 Feature 단위로 분리하는 구조 설계 (Player 스코프)
- 범위 제외 (후속): `ActorMonster`의 MoveFeature/AttackFeature/AIFeature 도입 (지금은 Chase/Idle+BT만 있고 실제 이동/공격이 없어 이전할 대상이 적음). HitFeature/AnimFeature는 공용 인프라로 Monster도 함께 편입 (기존 API 이름을 유지하는 패스스루라 Monster 코드 변경은 없음).

## 배경

`2026-07-13-combat-core-architecture-design.md`에서 잡은 `ActorBase`(상속) + `StateMachine<TOwner>` 뼈대 위에, HeroKnight 에셋 도입과 함께 이동(점프/코요테타임/롤)·콤보 공격·애니메이션이 전부 `ActorPlayer.cs` 한 파일(약 300줄)에 누적되어 책임이 뒤섞였다. 별도로 검토한 참고 프로젝트(`C:\Resurrection\trunk\Client`)는 `Actor`가 `ActorFeatureBase`를 구현하는 Feature들(`ActorAIFeature`, `ActorMoveFeature`, `ActorAttackFeature`...)을 `Dictionary`로 조립해 쓰는 구조였고, 이 패턴을 Steam_kos에도 도입하기로 했다.

## 검토한 대안

1. **Player+Monster 동시에 전체 Feature화** — Monster는 아직 이동/공격 구현이 없어 옮길 코드가 거의 없고, 스켈레톤만 미리 만들면 나중에 실제 요구사항과 안 맞을 위험이 있음. 기각.
2. **State가 좁은 컨텍스트 인터페이스(`IPlayerStateContext`)를 계속 바라봄** — Feature가 늘어날 때마다 인터페이스에 getter를 계속 추가해야 하고, 참고 프로젝트도 이 방식을 안 씀. 지금 프로젝트엔 아직 EditMode 테스트가 하나도 없어 "테스트를 위한 인터페이스 분리"의 실익이 없음. 기각.
3. **(채택) Player만 먼저 Feature화, State는 Actor를 직접 참조, HitFeature·AnimFeature만 공용 인프라로 승격** — 지금 옮길 코드가 확실히 있는 Player부터 진행. State는 `StateMachine<ActorPlayer>`로 바꿔 `Owner.GetFeature<T>()`로 직접 접근 (참고 프로젝트와 동일 패턴). 체력과 애니메이션은 `ActorMonster`(`IEnemyStateContext.AnimationDriver`, `OnAttackHit`의 `TakeDamage` 호출)가 지금 이 이름 그대로 상속받아 쓰고 있는 기존 계약을 깨지 않기 위해, `ActorBase`에 공용 레지스트리를 얹고 `HitFeature`/`AnimFeature`를 기본으로 등록하되 기존 공개 API 이름(`TakeDamage`/`AnimationDriver`/`CurrentHealth`/`IsDead`)은 패스스루로 유지한다.

## 아키텍처 개요

```
ActorBase (MonoBehaviour, 공용)
  - Dictionary<Type, FeatureBase> 레지스트리 + AddFeature<T>()/GetFeature<T>()
  - virtual SetupFeatures() 기본 구현: HitFeature, AnimFeature 등록
  - Update()/FixedUpdate() 가 등록된 Feature 전체를 순회하며 UpdateFeature/FixedUpdateFeature 호출
  - 방향전환(SpriteRenderer.flipX)은 그대로 ActorBase 소관 (Monster도 쓰는 공용 기능, Feature로 안 뺌)

ActorPlayer : ActorBase, IInputActor
  - SetupFeatures() 오버라이드: base 호출(HitFeature, AnimFeature) + MoveFeature/AttackFeature/AIFeature 추가 등록
  - IInputActor 각 메서드는 해당 Feature로 위임하는 얇은 라우터

ActorMonster : ActorBase  (이번 범위에서 코드 변경 없음, HitFeature/AnimFeature를 자동으로 갖게 됨)
```

## 컴포넌트 설계

### 1. `FeatureBase` (`Assets/Scripts/Actor/FeatureBase.cs`)

```csharp
public abstract class FeatureBase
{
    protected ActorBase Owner { get; }
    protected FeatureBase(ActorBase owner) => Owner = owner;

    public virtual void Init() { }
    public virtual void UpdateFeature(float deltaTime) { }
    public virtual void FixedUpdateFeature(float deltaTime) { }
}
```

`Owner` 타입은 `ActorBase`로 잡되(HitFeature가 Monster에도 붙으므로), Player 전용 Feature들은 생성자에서 `ActorPlayer`로 캐스팅해 보관한다(참고 프로젝트의 `ActorAIFeature`가 `m_OwnerActor`를 로컬 캐싱하는 것과 동일한 방식).

### 2. `ActorBase` 변경

- `Dictionary<Type, FeatureBase> m_features` 추가
- `protected TFeature AddFeature<TFeature>(TFeature feature) where TFeature : FeatureBase` — 등록 후 `feature.Init()` 호출
- `public TFeature GetFeature<TFeature>() where TFeature : FeatureBase` — 없으면 `null` 반환
- `protected virtual void SetupFeatures()` 기본 구현이 `HitFeature`와 `AnimFeature`를 등록 (아래 3, 4번 참고)
- `Awake()`에서 `SetupFeatures()` 호출
- `Update()`/`FixedUpdate()` 신설: `foreach (feature in m_features.Values) feature.UpdateFeature/FixedUpdateFeature(dt)`
- **기존 공개 API는 그대로 유지하되 내부만 Feature로 위임하는 패스스루로 전환**: `CurrentHealth`/`IsDead`/`TakeDamage(int)`/`AnimationDriver`. 이렇게 하는 이유는 `ActorMonster`(`IEnemyStateContext.AnimationDriver`, `OnAttackHit`의 `TakeDamage` 호출)가 지금 이 이름 그대로 상속으로 공짜로 쓰고 있어서, API 이름을 유지해야 **Monster 쪽 파일을 한 줄도 안 건드리고** 내부 구현만 바꿀 수 있기 때문. `Die()`는 각 Feature 내부의 `protected virtual void Die()`로 이전 (외부에서 호출되는 API가 아니므로 패스스루 불필요).
- `m_maxHealth`/`m_animator`/`m_spriteRenderer` SerializeField는 그대로 유지 (Inspector 노출용 데이터 소스 — `SetupFeatures()`가 이 필드들을 읽어 Feature 생성자에 넘겨줌)

### 3. `HitFeature` (`Assets/Scripts/Actor/Features/HitFeature.cs`) — 공용

- `ActorBase`에서 그대로 이전: `MaxHealth`, `CurrentHealth`, `IsDead`, `TakeDamage(int)`, `protected virtual void Die()`
- 생성자: `HitFeature(ActorBase owner, int maxHealth)`
- `ActorBase.TakeDamage(int amount) => GetFeature<HitFeature>()?.TakeDamage(amount);` 패스스루 — `ActorPlayer.OnAttackHit()`을 포함해 기존 호출부는 **변경 없음**

### 4. `AnimFeature` (`Assets/Scripts/Actor/Features/AnimFeature.cs`) — 공용

- `ActorBase`에서 `IAnimationDriver` 생성 로직 이전: 생성자 `AnimFeature(ActorBase owner, Animator animator)`가 `AnimatorAnimationDriver` 생성
- `Play(string stateName)` 제공
- `ActorBase.AnimationDriver => GetFeature<AnimFeature>()?.AnimationDriver;` 패스스루 — `IEnemyStateContext.AnimationDriver`(Monster) 및 기존 Player State들의 `Owner.AnimationDriver.Play(...)` 호출부는 **변경 없음**. Player의 새 State 코드도 이 패스스루를 그대로 쓴다 (동일 기능에 접근 경로를 두 개 만들지 않기 위해 — `MoveFeature`/`AttackFeature`처럼 기존에 없던 새 표면만 `GetFeature<T>()`로 직접 접근).

### 5. `MoveFeature` (Player 전용)

`ActorPlayer.cs`에서 이전할 것: `m_rigidbody`/`m_collisionLayer`/`m_groundSensor`/`m_moveFilter`/`m_castResults`, `m_horizontalVelocity`/`m_verticalVelocity`/`m_wasGrounded`/`m_coyoteTimer`/`m_rollElapsed`/`m_rollCooldownTimer`, `IsGrounded`, `ComputeAxisDelta()`, `Jump()`/`JumpCanceled()`/`Roll()`, `SetMoveInput()`의 이동 관련 분기, `MoveInput` 프로퍼티, `Move(Vector2)`.

- `FixedUpdateFeature()`에서 중력 누적 + `ComputeAxisDelta` 두 축 합산 + `MovePosition` **1회** 호출 (기존 버그 재발 방지 조건 유지)
- `UpdateFeature()`에서 코요테 타이머, 롤 경과시간, 착지/이륙 감지 후 `AIFeature`에 상태 전환 요청

### 6. `AttackFeature` (Player 전용)

`ActorPlayer.cs`에서 이전: `m_attackElapsed`/`m_comboStep`/`m_timeSinceAttackInput`, `Attack()`, `OnAttackHit()`, `OnAttackFinished()`. `PlayerStatSO`의 Attack 관련 스탯 참조.

### 7. `AIFeature` (Player 전용)

- `StateMachine<ActorPlayer> m_stateMachine` 소유 (State의 `Owner`가 `ActorPlayer`를 직접 가리킴 → `Owner.GetFeature<MoveFeature>()`처럼 직접 접근)
- `ChangeState(IState)`, `CurrentState`, `ChangeStateIfNeeded(EActorState, Func<...>)`, `ChangeToMoveOrIdle(Vector2 moveInput)` 이전 (마지막 것은 `MoveFeature`가 착지/이륙/공격종료 시점에 호출)
- Player는 BT 없음 (자동전투 요구사항이 없으므로) — `Selector`/`Sequence` 관련 코드 없음

### 8. State 클래스 변경 (`Assets/Scripts/Player/States/*.cs`)

- `StateMachine<IPlayerStateContext>` → `StateMachine<ActorPlayer>`
- `m_machine.Owner.AnimationDriver.Play(...)` — **변경 없음** (`ActorBase`의 패스스루를 그대로 사용)
- `m_machine.Owner.Move(input)` → `m_machine.Owner.GetFeature<MoveFeature>().Move(input)`
- `IPlayerStateContext.cs` 삭제

## 확장 포인트 (범위 밖)

- `ActorMonster`가 실제 이동/공격을 갖게 되는 시점에 `MoveFeature`/`AttackFeature`/`AIFeature`를 Monster에도 도입 (이때 `AIFeature`는 BT까지 포함하게 될 가능성 높음 — 참고 프로젝트처럼 FSM+BT를 한 Feature가 같이 들고 있는 형태). `HitFeature`/`AnimFeature`는 이미 공용이라 추가 작업 불필요.
- `EActorFeatureFlag` 같은 비트플래그 기반 선택적 조립은 액터 타입이 늘어나기 전까진 도입하지 않음 (지금은 `SetupFeatures()` 오버라이드로 충분)

## 테스트

- 이번 리팩토링은 순수 구조 이동이라 기존에 확인된 동작(이동/점프/롤/콤보공격/피격)이 Unity 에디터에서 그대로 재현되는지 직접 플레이로 확인한다. EditMode 테스트는 여전히 도입하지 않음 (프로젝트 방침).
