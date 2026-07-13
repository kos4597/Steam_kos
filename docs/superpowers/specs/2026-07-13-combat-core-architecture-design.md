# 전투 프로토타입 핵심 아키텍처 설계

- 날짜: 2026-07-13
- 범위: 플레이어 State 구조, 적 BT+FSM 하이브리드 구조, 애니메이션 연동 방식 (핵심 뼈대만)
- 범위 제외 (후속 설계): 구체적인 스킬 종류, 웨이브 밸런싱, 적 개별 패턴, 타격 연출(스크린 셰이크 등) 세부 구현

## 배경

과제는 2D 핵 앤 슬래시 스타일 전투 프로토타입 제작이며, 필수 요소로 플레이어 이동/점프/회피/공격/스킬(2종 이상), 적 AI 2종(근접 돌진형, 원거리 투사체형), 웨이브 시스템(5~7 웨이브)이 요구된다. 현재 프로젝트에는 `SceneController`/`BattleManager` 골격만 있고 플레이어·적·전투 로직은 없다. 이 문서는 이후 모든 전투 관련 서브시스템이 얹힐 핵심 아키텍처를 정의한다.

## 검토한 대안

1. **BT 리프에서 적의 애니메이션/이동까지 직접 처리** — 트리가 비대해지고 애니메이션 트리거가 여러 리프에 흩어져 유지보수가 어려움. 기각.
2. **플레이어도 BT로 구현** — 입력이 명확한 이산 액션이라 BT의 우선순위/조건 분기가 불필요한 복잡도를 추가함. State 패턴이 더 적합하여 기각.
3. **(채택) BT(의사결정) + FSM(실행/애니메이션) 하이브리드, Player/Enemy가 공통 State 인프라 공유** — 의사결정과 실행/애니메이션을 분리해 각각 단순하게 유지하고, 코드 중복을 최소화. 과제 범위(적 2종, 패턴 1~2개) 대비 과설계도 아님.

## 아키텍처 개요

```
Player: Input -> PlayerController -> PlayerStateMachine (State 전이 자체 결정)
Enemy:  EnemyBrain(BT, 매 틱 평가) -> "지금 뭘 할지" 결정 -> EnemyStateMachine.ChangeState<T>()
Player/Enemy 공통: StateMachine<TOwner> 인프라, State.Enter()에서 Animator 트리거
```

BT는 순수하게 "무엇을 할지" 결정만 하고, 실제 이동/공격 실행과 애니메이션 트리거는 Player와 동일한 FSM 인프라를 재사용하는 EnemyStateMachine이 담당한다.

## 컴포넌트 설계

### 1. 공통 State Machine 인프라 (`Assets/Scripts/Core/FSM/`)

- `IState` 인터페이스: `Enter()`, `Tick()`, `FixedTick()`, `Exit()`
- `StateMachine<TOwner>`: 제네릭 클래스. 현재 상태 보관, `ChangeState<T>()` 제공, `Tick()`/`FixedTick()`을 현재 상태에 위임
- MonoBehaviour에 의존하지 않는 순수 C# 클래스로 작성 — EditMode 테스트로 전이 로직을 독립적으로 검증 가능하게 함
- Player와 Enemy 모두 이 위에서 구현하여 코드 중복 없이 공유

### 2. Actor 공통 계층 (`Assets/Scripts/Actor/`)

사용자가 제안한 구조를 반영: `ActorPlayer`/`ActorMonster`가 각각 `PlayerController`/`EnemyController` 역할을 겸하되, 공통 부모 `ActorBase`를 상속한다.

- `ActorBase` (`MonoBehaviour`, abstract): 체력(`CurrentHealth`/`MaxHealth`), 피격 처리(`TakeDamage(int)`)와 사망 처리(`protected virtual Die()`), `IAnimationDriver AnimationDriver` 프로퍼티를 보유. Player/Enemy가 공통으로 필요한 데이터·행동만 여기 둔다 — FSM/BT 관련 상태는 각 서브클래스가 소유(아래 참고).
- `IInputActor` 인터페이스: `SetMoveInput(Vector2)`. 입력을 받을 수 있는 Actor에만 추가로 상속시킨다 (현재는 `ActorPlayer`만; 추후 디버그용으로 입력 가능한 Monster를 만들 수도 있다는 확장성 확보).
- `ActorPlayer : ActorBase, IPlayerStateContext, IInputActor` — `PlayerController`를 대체.
- `ActorMonster : ActorBase, IEnemyStateContext` — `EnemyController`를 대체.
- `IPlayerStateContext`/`IEnemyStateContext`는 기존 설계 그대로 유지: FSM 상태 클래스가 필요로 하는 최소 정보만 노출하는 작은 인터페이스. `AnimationDriver`는 `ActorBase`가 이미 구현하므로 서브클래스는 별도 구현 없이 상속만으로 인터페이스를 만족한다. `MoveInput`(Player), `DistanceToPlayer`(Monster) 등 서로 다른 멤버만 각 서브클래스가 추가로 구현.
- 별도 `Actor.asmdef`로 분리하여 `Core`만 참조하고, `Player`/`Enemy` 어셈블리가 `Actor`를 참조하는 구조.

### 3. Player (`Assets/Scripts/Player/States/`)

- `PlayerStateMachine : StateMachine<IPlayerStateContext>`, owner는 `ActorPlayer`
- 상태: `IdleState`, `MoveState`, `JumpState`, `FallState`, `DodgeState`, `DashState`, `AttackState`, `SkillState`(추상, 스킬별로 상속 확장), `HitState`, `DeadState`
- New Input System 이벤트를 `ActorPlayer`(`IInputActor.SetMoveInput`)가 수신 → 현재 상태에 전달 → 각 상태가 자기 조건에 따라 `ChangeState()` 호출 (전형적인 GoF State 패턴, 전이 로직은 상태 자신이 소유)
- 각 상태 `Enter()`에서 `AnimationDriver.Play()` 호출

### 4. Enemy (`Assets/Scripts/Enemy/`)

- **BT 레이어** (`Assets/Scripts/Enemy/BT/` → 공용 `Core/BT/`로 통합, 직접 구현, 외부 에셋 미사용): `Node`(Success/Failure/Running 반환) 추상 클래스, `Selector`/`Sequence` composite, `Leaf`(delegate 기반 `ActionNode(Func<NodeState>)` 권장 — 재사용성 높음), `Condition` 노드. 각 적 프리팹은 코드에서 트리를 조합.
- **FSM 레이어** (`Assets/Scripts/Enemy/States/`): `EnemyStateMachine : StateMachine<IEnemyStateContext>`, owner는 `ActorMonster`. 상태: `IdleState`, `ChaseState`, `AttackState`(근접/원거리 각각 하위 클래스), `HitState`, `DeadState`. Player와 동일한 `IState`/`StateMachine<T>` 인프라 재사용.
- BT 리프 노드는 직접 애니메이션/이동을 처리하지 않고 `stateMachine.ChangeState(new ChaseState(...))` 같은 식으로 하위 FSM에 지시만 내린다. BT는 매 틱(또는 일정 주기) 평가되어 "지금 상태가 맞는지" 재확인한다.

### 5. 애니메이션 연동

- Unity Animator Controller를 그대로 사용한다. 전이/블렌딩은 Animator 책임, 게임플레이 State는 진입 시 `Animator.Play(hash)` 또는 트리거만 쏜다.
- 히트박스 활성화 등 프레임 단위 타이밍은 Animation Event로 연결한다 (State 코드에서 직접 프레임 카운팅하지 않음).

## 확장 포인트 (이번 설계 범위 밖, 후속 설계에서 다룸)

- 스킬 2종 이상: `SkillState` 상속으로 추가
- 피격/스태거: `HitState`로 자연스럽게 편입되며, 스크린 셰이크 등 연출은 상태 진입 시 이벤트 발행(`Action`/C# event) 정도로만 훅을 남겨둔다
- 웨이브 시스템: `BattleManager`가 웨이브 진행과 Enemy 스폰/카운트를 관장 (이번 설계 범위 밖)
- Actor 레지스트리/입력 라우팅 계층: `BattleManager`가 `BaseManagement`를 상속하는 `ActorManagement`(`Dictionary<string, ActorBase>`로 씬의 모든 Actor 추적), `InputManagement`(현재 `IInputActor` 보유) 등 하위 매니지먼트 목록을 관리하는 구조. 웨이브 시스템이 "지금 살아있는 적이 몇인지" 추적해야 할 때 필요해지므로 웨이브 시스템 설계와 함께 다룬다 (이번 설계 범위 밖)

## 테스트

- `IState`/`StateMachine<T>`, BT `Node`/`Selector`/`Sequence`가 MonoBehaviour에 의존하지 않으므로 EditMode 테스트로 전이 조건과 BT 평가 결과를 독립적으로 검증할 수 있다 (`com.unity.test-framework` 이미 설치됨, 실제 테스트 어셈블리는 아직 없음 — 이후 스킬/적별 서브시스템 구현 시 asmdef와 함께 추가).
- `ActorBase`는 `MonoBehaviour`라서 순수 C# 단위 테스트는 못 하지만, EditMode 테스트에서 `GameObject.AddComponent<T>()`로 인스턴스를 만들어 `TakeDamage`/사망 처리 같은 로직은 검증할 수 있다.
