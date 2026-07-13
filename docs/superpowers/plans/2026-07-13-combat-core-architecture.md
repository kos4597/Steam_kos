# Combat Core Architecture Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the reusable core architecture from `docs/superpowers/specs/2026-07-13-combat-core-architecture-design.md`: a shared FSM used by both Player and Enemy, a hand-rolled Behavior Tree for enemy decision-making, a common `ActorBase`/`IInputActor` actor layer, and an Animator-abstraction hook — proven end-to-end with one representative state pair on each side (Player: Idle/Move, Enemy: Idle/Chase).

**Architecture:** `Core` is a Unity-independent C# assembly holding `IState`/`StateMachine<TOwner>` (FSM) and `Node`/`Sequence`/`Selector`/`ActionNode`/`ConditionNode` (BT), both fully unit-testable in EditMode without any GameObject. `Actor` sits on top of `Core` and defines `ActorBase` (a `MonoBehaviour` holding health, damage/death handling, and the `IAnimationDriver`) plus `IInputActor` (a small interface for actors that accept input). `Player` and `Enemy` each define a small state-context interface (`IPlayerStateContext` / `IEnemyStateContext`) — implemented by `ActorPlayer : ActorBase, IPlayerStateContext, IInputActor` and `ActorMonster : ActorBase, IEnemyStateContext` respectively — so the actual state-transition logic is tested against a fake context instead of a real `Animator`/`GameObject`. The enemy adds an `EnemyBrain` (BT) layer on top of its `StateMachine` — the BT decides *what* to do, the FSM executes it and drives animation, exactly as decided in the design doc.

Only Idle/Move (Player) and Idle/Chase (Enemy) are implemented here. The remaining states named in the design doc (Jump, Fall, Dodge, Dash, Attack, SkillState, HitState, DeadState, ranged-enemy Attack) all follow the identical pattern shown here but depend on physics/collision/input wiring and art that don't exist in this project yet — stubbing them now would just be empty classes with no real behavior to verify. They belong in a follow-up plan once movement/combat feel work starts. The `BattleManager` actor registry/input-routing layer (`BaseManagement`, `ActorManagement`, `InputManagement`) sketched during design review is also out of scope here — it's needed once the wave system has to track how many enemies are alive, so it belongs with that follow-up spec.

**Tech Stack:** Unity 6000.0.27f1, C# (no MonoBehaviour dependency in `Core`), Unity Test Framework (NUnit) in EditMode, verified via `Unity.exe -runTests -batchmode`.

**Test execution note:** Unity's batchmode Editor takes real time to boot/compile (30s–2min per invocation with an existing `Library/`). To keep this practical, each task batches all of that unit's tests into one file and runs Unity once for RED, once for GREEN — not once per individual test.

**Branch note:** Implementing directly on `master` (solo portfolio project) — confirmed with the user.

---

## Task 1: Assembly Definitions

**Files:**
- Create: `Assets/Scripts/Core/Core.asmdef`
- Create: `Assets/Scripts/Actor/Actor.asmdef`
- Create: `Assets/Scripts/Player/Player.asmdef`
- Create: `Assets/Scripts/Enemy/Enemy.asmdef`
- Create: `Assets/Tests/EditMode/EditModeTests.asmdef`

- [ ] **Step 1: Create `Assets/Scripts/Core/Core.asmdef`**

```json
{
    "name": "Core",
    "rootNamespace": "",
    "references": [],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- [ ] **Step 2: Create `Assets/Scripts/Actor/Actor.asmdef`**

```json
{
    "name": "Actor",
    "rootNamespace": "",
    "references": [
        "Core"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- [ ] **Step 3: Create `Assets/Scripts/Player/Player.asmdef`**

```json
{
    "name": "Player",
    "rootNamespace": "",
    "references": [
        "Core",
        "Actor"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- [ ] **Step 4: Create `Assets/Scripts/Enemy/Enemy.asmdef`**

```json
{
    "name": "Enemy",
    "rootNamespace": "",
    "references": [
        "Core",
        "Actor"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- [ ] **Step 5: Create `Assets/Tests/EditMode/EditModeTests.asmdef`**

```json
{
    "name": "EditModeTests",
    "rootNamespace": "",
    "references": [
        "Core",
        "Actor",
        "Player",
        "Enemy",
        "UnityEngine.TestRunner",
        "UnityEditor.TestRunner"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": true,
    "precompiledReferences": [
        "nunit.framework.dll"
    ],
    "autoReferenced": false,
    "defineConstraints": [
        "UNITY_INCLUDE_TESTS"
    ],
    "versionDefines": [],
    "noEngineReferences": false
}
```

- [ ] **Step 6: Verify the project still compiles cleanly**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: process exits, and `test-run.log` contains no `error CS` lines.

Check:
```bash
grep -c "error CS" "/c/Steam_kos/test-run.log"
```
Expected: `0`

- [ ] **Step 7: Commit**

```bash
git add Assets/Scripts/Core/Core.asmdef Assets/Scripts/Actor/Actor.asmdef Assets/Scripts/Player/Player.asmdef Assets/Scripts/Enemy/Enemy.asmdef Assets/Tests/EditMode/EditModeTests.asmdef
git commit -m "chore: add Core/Actor/Player/Enemy assembly definitions and EditMode test assembly"
```

---

## Task 2: Core FSM (`IState` + `StateMachine<TOwner>`)

**Files:**
- Create: `Assets/Scripts/Core/FSM/IState.cs`
- Create: `Assets/Scripts/Core/FSM/StateMachine.cs`
- Test: `Assets/Tests/EditMode/FSM/StateMachineTests.cs`

- [ ] **Step 1: Create the `IState` contract (declarative, no test needed)**

`Assets/Scripts/Core/FSM/IState.cs`:
```csharp
namespace Core.FSM
{
    public interface IState
    {
        void Enter();
        void Tick();
        void FixedTick();
        void Exit();
    }
}
```

- [ ] **Step 2: Write failing tests for `StateMachine<TOwner>`**

`Assets/Tests/EditMode/FSM/StateMachineTests.cs`:
```csharp
using NUnit.Framework;
using Core.FSM;

namespace Core.Tests.FSM
{
    public class StateMachineTests
    {
        private class SpyState : IState
        {
            public int EnterCount;
            public int TickCount;
            public int FixedTickCount;
            public int ExitCount;

            public void Enter() => EnterCount++;
            public void Tick() => TickCount++;
            public void FixedTick() => FixedTickCount++;
            public void Exit() => ExitCount++;
        }

        [Test]
        public void ChangeState_CallsEnterOnNewState()
        {
            var machine = new StateMachine<object>(new object());
            var state = new SpyState();

            machine.ChangeState(state);

            Assert.AreEqual(1, state.EnterCount);
        }

        [Test]
        public void ChangeState_CallsExitOnPreviousState()
        {
            var machine = new StateMachine<object>(new object());
            var first = new SpyState();
            var second = new SpyState();
            machine.ChangeState(first);

            machine.ChangeState(second);

            Assert.AreEqual(1, first.ExitCount);
            Assert.AreEqual(0, second.ExitCount);
        }

        [Test]
        public void ChangeState_FirstCall_DoesNotThrow()
        {
            var machine = new StateMachine<object>(new object());
            var state = new SpyState();

            Assert.DoesNotThrow(() => machine.ChangeState(state));
        }

        [Test]
        public void Tick_DelegatesToCurrentState()
        {
            var machine = new StateMachine<object>(new object());
            var state = new SpyState();
            machine.ChangeState(state);

            machine.Tick();
            machine.FixedTick();

            Assert.AreEqual(1, state.TickCount);
            Assert.AreEqual(1, state.FixedTickCount);
        }

        [Test]
        public void Tick_WithNoCurrentState_DoesNotThrow()
        {
            var machine = new StateMachine<object>(new object());

            Assert.DoesNotThrow(() => machine.Tick());
        }

        [Test]
        public void Owner_ReturnsConstructorValue()
        {
            var owner = new object();
            var machine = new StateMachine<object>(owner);

            Assert.AreSame(owner, machine.Owner);
        }
    }
}
```

- [ ] **Step 3: Run tests, verify RED (compile failure — `StateMachine` doesn't exist yet)**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `test-run.log` contains `error CS0246` referencing `StateMachine`.

- [ ] **Step 4: Implement `StateMachine<TOwner>`**

`Assets/Scripts/Core/FSM/StateMachine.cs`:
```csharp
namespace Core.FSM
{
    public class StateMachine<TOwner>
    {
        public TOwner Owner { get; }
        public IState CurrentState { get; private set; }

        public StateMachine(TOwner owner)
        {
            Owner = owner;
        }

        public void ChangeState(IState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }

        public void Tick()
        {
            CurrentState?.Tick();
        }

        public void FixedTick()
        {
            CurrentState?.FixedTick();
        }
    }
}
```

- [ ] **Step 5: Run tests, verify GREEN**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

Check:
```bash
grep -o 'result="[A-Za-z]*"' "/c/Steam_kos/TestResults.xml" | head -1
grep -o 'failed="[0-9]*"' "/c/Steam_kos/TestResults.xml" | head -1
```
Expected: `result="Passed"`, `failed="0"`

- [ ] **Step 6: Commit**

```bash
git add Assets/Scripts/Core/FSM Assets/Tests/EditMode/FSM
git commit -m "feat: add generic StateMachine<TOwner> FSM core"
```

---

## Task 3: Core Behavior Tree (`Node`, `Sequence`, `Selector`, `ActionNode`, `ConditionNode`)

**Files:**
- Create: `Assets/Scripts/Core/BT/NodeState.cs`
- Create: `Assets/Scripts/Core/BT/Node.cs`
- Create: `Assets/Scripts/Core/BT/Sequence.cs`
- Create: `Assets/Scripts/Core/BT/Selector.cs`
- Create: `Assets/Scripts/Core/BT/ActionNode.cs`
- Create: `Assets/Scripts/Core/BT/ConditionNode.cs`
- Test: `Assets/Tests/EditMode/BT/SequenceTests.cs`
- Test: `Assets/Tests/EditMode/BT/SelectorTests.cs`
- Test: `Assets/Tests/EditMode/BT/LeafNodeTests.cs`

- [ ] **Step 1: Create `NodeState` enum and `Node` base class (declarative, no test needed)**

`Assets/Scripts/Core/BT/NodeState.cs`:
```csharp
namespace Core.BT
{
    public enum NodeState
    {
        Success,
        Failure,
        Running
    }
}
```

`Assets/Scripts/Core/BT/Node.cs`:
```csharp
namespace Core.BT
{
    public abstract class Node
    {
        public abstract NodeState Evaluate();
    }
}
```

- [ ] **Step 2: Write failing tests for `Sequence`**

`Assets/Tests/EditMode/BT/SequenceTests.cs`:
```csharp
using NUnit.Framework;
using Core.BT;

namespace Core.Tests.BT
{
    public class SequenceTests
    {
        [Test]
        public void Evaluate_AllChildrenSucceed_ReturnsSuccess()
        {
            var sequence = new Sequence(new Node[]
            {
                new ActionNode(() => NodeState.Success),
                new ActionNode(() => NodeState.Success)
            });

            Assert.AreEqual(NodeState.Success, sequence.Evaluate());
        }

        [Test]
        public void Evaluate_ChildFails_ReturnsFailureAndStopsEvaluating()
        {
            var secondCalled = false;
            var sequence = new Sequence(new Node[]
            {
                new ActionNode(() => NodeState.Failure),
                new ActionNode(() => { secondCalled = true; return NodeState.Success; })
            });

            var result = sequence.Evaluate();

            Assert.AreEqual(NodeState.Failure, result);
            Assert.IsFalse(secondCalled);
        }

        [Test]
        public void Evaluate_ChildRunning_ReturnsRunningAndStopsEvaluating()
        {
            var secondCalled = false;
            var sequence = new Sequence(new Node[]
            {
                new ActionNode(() => NodeState.Running),
                new ActionNode(() => { secondCalled = true; return NodeState.Success; })
            });

            var result = sequence.Evaluate();

            Assert.AreEqual(NodeState.Running, result);
            Assert.IsFalse(secondCalled);
        }
    }
}
```

- [ ] **Step 3: Write failing tests for `Selector`**

`Assets/Tests/EditMode/BT/SelectorTests.cs`:
```csharp
using NUnit.Framework;
using Core.BT;

namespace Core.Tests.BT
{
    public class SelectorTests
    {
        [Test]
        public void Evaluate_FirstChildSucceeds_ReturnsSuccessAndStopsEvaluating()
        {
            var secondCalled = false;
            var selector = new Selector(new Node[]
            {
                new ActionNode(() => NodeState.Success),
                new ActionNode(() => { secondCalled = true; return NodeState.Success; })
            });

            var result = selector.Evaluate();

            Assert.AreEqual(NodeState.Success, result);
            Assert.IsFalse(secondCalled);
        }

        [Test]
        public void Evaluate_FirstChildFails_TriesNextChild()
        {
            var selector = new Selector(new Node[]
            {
                new ActionNode(() => NodeState.Failure),
                new ActionNode(() => NodeState.Success)
            });

            Assert.AreEqual(NodeState.Success, selector.Evaluate());
        }

        [Test]
        public void Evaluate_AllChildrenFail_ReturnsFailure()
        {
            var selector = new Selector(new Node[]
            {
                new ActionNode(() => NodeState.Failure),
                new ActionNode(() => NodeState.Failure)
            });

            Assert.AreEqual(NodeState.Failure, selector.Evaluate());
        }

        [Test]
        public void Evaluate_ChildRunning_ReturnsRunningAndStopsEvaluating()
        {
            var secondCalled = false;
            var selector = new Selector(new Node[]
            {
                new ActionNode(() => NodeState.Running),
                new ActionNode(() => { secondCalled = true; return NodeState.Success; })
            });

            var result = selector.Evaluate();

            Assert.AreEqual(NodeState.Running, result);
            Assert.IsFalse(secondCalled);
        }
    }
}
```

- [ ] **Step 4: Write failing tests for `ActionNode` and `ConditionNode`**

`Assets/Tests/EditMode/BT/LeafNodeTests.cs`:
```csharp
using NUnit.Framework;
using Core.BT;

namespace Core.Tests.BT
{
    public class ActionNodeTests
    {
        [Test]
        public void Evaluate_ReturnsResultOfDelegate()
        {
            var node = new ActionNode(() => NodeState.Running);

            Assert.AreEqual(NodeState.Running, node.Evaluate());
        }
    }

    public class ConditionNodeTests
    {
        [Test]
        public void Evaluate_ConditionTrue_ReturnsSuccess()
        {
            var node = new ConditionNode(() => true);

            Assert.AreEqual(NodeState.Success, node.Evaluate());
        }

        [Test]
        public void Evaluate_ConditionFalse_ReturnsFailure()
        {
            var node = new ConditionNode(() => false);

            Assert.AreEqual(NodeState.Failure, node.Evaluate());
        }
    }
}
```

- [ ] **Step 5: Run tests, verify RED (compile failure — `Sequence`/`Selector`/`ActionNode`/`ConditionNode` don't exist yet)**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `test-run.log` contains `error CS0246` referencing `Sequence`, `Selector`, `ActionNode`, and `ConditionNode`.

- [ ] **Step 6: Implement `Sequence`, `Selector`, `ActionNode`, `ConditionNode`**

`Assets/Scripts/Core/BT/Sequence.cs`:
```csharp
using System.Collections.Generic;

namespace Core.BT
{
    public class Sequence : Node
    {
        private readonly IReadOnlyList<Node> m_children;

        public Sequence(IReadOnlyList<Node> children)
        {
            m_children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (var child in m_children)
            {
                var result = child.Evaluate();
                if (result != NodeState.Success)
                {
                    return result;
                }
            }

            return NodeState.Success;
        }
    }
}
```

`Assets/Scripts/Core/BT/Selector.cs`:
```csharp
using System.Collections.Generic;

namespace Core.BT
{
    public class Selector : Node
    {
        private readonly IReadOnlyList<Node> m_children;

        public Selector(IReadOnlyList<Node> children)
        {
            m_children = children;
        }

        public override NodeState Evaluate()
        {
            foreach (var child in m_children)
            {
                var result = child.Evaluate();
                if (result != NodeState.Failure)
                {
                    return result;
                }
            }

            return NodeState.Failure;
        }
    }
}
```

`Assets/Scripts/Core/BT/ActionNode.cs`:
```csharp
using System;

namespace Core.BT
{
    public class ActionNode : Node
    {
        private readonly Func<NodeState> m_action;

        public ActionNode(Func<NodeState> action)
        {
            m_action = action;
        }

        public override NodeState Evaluate()
        {
            return m_action();
        }
    }
}
```

`Assets/Scripts/Core/BT/ConditionNode.cs`:
```csharp
using System;

namespace Core.BT
{
    public class ConditionNode : Node
    {
        private readonly Func<bool> m_condition;

        public ConditionNode(Func<bool> condition)
        {
            m_condition = condition;
        }

        public override NodeState Evaluate()
        {
            return m_condition() ? NodeState.Success : NodeState.Failure;
        }
    }
}
```

- [ ] **Step 7: Run tests, verify GREEN**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 8: Commit**

```bash
git add Assets/Scripts/Core/BT Assets/Tests/EditMode/BT
git commit -m "feat: add hand-rolled Behavior Tree core (Sequence/Selector/ActionNode/ConditionNode)"
```

---

## Task 4: Animation Driver Abstraction

**Files:**
- Create: `Assets/Scripts/Core/Animation/IAnimationDriver.cs`
- Create: `Assets/Scripts/Core/Animation/AnimatorAnimationDriver.cs`

No dedicated unit test for `AnimatorAnimationDriver`: it's a one-line delegation to `UnityEngine.Animator.Play`, and there's no Animator Controller asset in the project yet to exercise meaningfully in EditMode. The interface (`IAnimationDriver`) is what makes Actor/Player/Enemy state logic testable — it gets faked in later tasks' tests instead.

- [ ] **Step 1: Create `IAnimationDriver`**

`Assets/Scripts/Core/Animation/IAnimationDriver.cs`:
```csharp
namespace Core.Animation
{
    public interface IAnimationDriver
    {
        void Play(string stateName);
    }
}
```

- [ ] **Step 2: Create `AnimatorAnimationDriver`**

`Assets/Scripts/Core/Animation/AnimatorAnimationDriver.cs`:
```csharp
using UnityEngine;

namespace Core.Animation
{
    public class AnimatorAnimationDriver : IAnimationDriver
    {
        private readonly Animator m_animator;

        public AnimatorAnimationDriver(Animator animator)
        {
            m_animator = animator;
        }

        public void Play(string stateName)
        {
            m_animator.Play(stateName);
        }
    }
}
```

- [ ] **Step 3: Verify the project still compiles and existing tests still pass**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 4: Commit**

```bash
git add Assets/Scripts/Core/Animation
git commit -m "feat: add IAnimationDriver abstraction over UnityEngine.Animator"
```

---

## Task 5: Actor Base Layer (`ActorBase` + `IInputActor`)

**Files:**
- Create: `Assets/Scripts/Actor/ActorBase.cs`
- Create: `Assets/Scripts/Actor/IInputActor.cs`
- Test: `Assets/Tests/EditMode/Actor/ActorBaseTests.cs`

`ActorBase` is a `MonoBehaviour`, so its lifecycle (`Awake`) only runs when a component is actually added to a `GameObject` — Unity invokes `Awake` immediately when `AddComponent<T>()` is called, even outside Play Mode, so EditMode tests can exercise it directly without a full Play Mode session.

- [ ] **Step 1: Create `IInputActor` (declarative, no test needed)**

`Assets/Scripts/Actor/IInputActor.cs`:
```csharp
using UnityEngine;

namespace Actor
{
    public interface IInputActor
    {
        void SetMoveInput(Vector2 input);
    }
}
```

- [ ] **Step 2: Write failing tests for `ActorBase`**

`Assets/Tests/EditMode/Actor/ActorBaseTests.cs`:
```csharp
using NUnit.Framework;
using UnityEngine;
using Actor;

namespace Actor.Tests
{
    public class ActorBaseTests
    {
        private class TestActor : ActorBase
        {
            public int DieCallCount;

            protected override void Die()
            {
                DieCallCount++;
            }
        }

        [Test]
        public void Awake_SetsCurrentHealthToMaxHealth()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();

            Assert.AreEqual(actor.MaxHealth, actor.CurrentHealth);
        }

        [Test]
        public void TakeDamage_ReducesCurrentHealth()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();
            var expected = actor.MaxHealth - 30;

            actor.TakeDamage(30);

            Assert.AreEqual(expected, actor.CurrentHealth);
        }

        [Test]
        public void TakeDamage_CannotReduceBelowZero()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();

            actor.TakeDamage(actor.MaxHealth + 1000);

            Assert.AreEqual(0, actor.CurrentHealth);
        }

        [Test]
        public void TakeDamage_HealthReachesZero_CallsDieOnce()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();

            actor.TakeDamage(actor.MaxHealth);

            Assert.AreEqual(1, actor.DieCallCount);
        }

        [Test]
        public void TakeDamage_AfterDeath_DoesNotCallDieAgain()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();
            actor.TakeDamage(actor.MaxHealth);

            actor.TakeDamage(10);

            Assert.AreEqual(1, actor.DieCallCount);
        }

        [Test]
        public void IsDead_ReturnsTrueWhenHealthIsZero()
        {
            var actor = new GameObject(nameof(TestActor)).AddComponent<TestActor>();

            actor.TakeDamage(actor.MaxHealth);

            Assert.IsTrue(actor.IsDead);
        }
    }
}
```

- [ ] **Step 3: Run tests, verify RED (compile failure — `ActorBase` doesn't exist yet)**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `test-run.log` contains `error CS0246` referencing `ActorBase`.

- [ ] **Step 4: Implement `ActorBase`**

`Assets/Scripts/Actor/ActorBase.cs`:
```csharp
using Core.Animation;
using UnityEngine;

namespace Actor
{
    public abstract class ActorBase : MonoBehaviour
    {
        [SerializeField] private Animator m_animator;
        [SerializeField] private int m_maxHealth = 100;

        public int MaxHealth => m_maxHealth;
        public int CurrentHealth { get; private set; }
        public bool IsDead => CurrentHealth <= 0;
        public IAnimationDriver AnimationDriver { get; private set; }

        protected virtual void Awake()
        {
            AnimationDriver = new AnimatorAnimationDriver(m_animator);
            CurrentHealth = m_maxHealth;
        }

        public void TakeDamage(int amount)
        {
            if (IsDead)
            {
                return;
            }

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

            if (IsDead)
            {
                Die();
            }
        }

        protected virtual void Die() { }
    }
}
```

- [ ] **Step 5: Run tests, verify GREEN**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 6: Commit**

```bash
git add Assets/Scripts/Actor/ActorBase.cs Assets/Scripts/Actor/IInputActor.cs Assets/Tests/EditMode/Actor
git commit -m "feat: add ActorBase (health/damage/death, AnimationDriver) and IInputActor"
```

---

## Task 6: Player States (Idle/Move)

**Files:**
- Create: `Assets/Scripts/Player/IPlayerStateContext.cs`
- Create: `Assets/Scripts/Player/States/IdleState.cs`
- Create: `Assets/Scripts/Player/States/MoveState.cs`
- Test: `Assets/Tests/EditMode/Player/PlayerStateTests.cs`

- [ ] **Step 1: Create `IPlayerStateContext` (declarative, no test needed)**

`Assets/Scripts/Player/IPlayerStateContext.cs`:
```csharp
using Core.Animation;
using UnityEngine;

namespace Player
{
    public interface IPlayerStateContext
    {
        Vector2 MoveInput { get; }
        IAnimationDriver AnimationDriver { get; }
    }
}
```

- [ ] **Step 2: Write failing tests for `IdleState` and `MoveState`**

`Assets/Tests/EditMode/Player/PlayerStateTests.cs`:
```csharp
using NUnit.Framework;
using Core.Animation;
using Core.FSM;
using Player;
using Player.States;
using UnityEngine;

namespace Player.Tests.States
{
    public class PlayerStateTests
    {
        private class SpyAnimationDriver : IAnimationDriver
        {
            public string LastStateName;
            public void Play(string stateName) => LastStateName = stateName;
        }

        private class FakePlayerContext : IPlayerStateContext
        {
            public Vector2 MoveInput { get; set; }
            public IAnimationDriver AnimationDriver { get; } = new SpyAnimationDriver();
        }

        [Test]
        public void IdleState_Enter_PlaysIdleAnimation()
        {
            var context = new FakePlayerContext();
            var machine = new StateMachine<IPlayerStateContext>(context);

            machine.ChangeState(new IdleState(machine));

            Assert.AreEqual("Idle", ((SpyAnimationDriver)context.AnimationDriver).LastStateName);
        }

        [Test]
        public void IdleState_Tick_WithMoveInput_TransitionsToMoveState()
        {
            var context = new FakePlayerContext { MoveInput = Vector2.zero };
            var machine = new StateMachine<IPlayerStateContext>(context);
            machine.ChangeState(new IdleState(machine));

            context.MoveInput = Vector2.right;
            machine.Tick();

            Assert.IsInstanceOf<MoveState>(machine.CurrentState);
        }

        [Test]
        public void MoveState_Enter_PlaysMoveAnimation()
        {
            var context = new FakePlayerContext();
            var machine = new StateMachine<IPlayerStateContext>(context);

            machine.ChangeState(new MoveState(machine));

            Assert.AreEqual("Move", ((SpyAnimationDriver)context.AnimationDriver).LastStateName);
        }

        [Test]
        public void MoveState_Tick_WithoutMoveInput_TransitionsToIdleState()
        {
            var context = new FakePlayerContext { MoveInput = Vector2.right };
            var machine = new StateMachine<IPlayerStateContext>(context);
            machine.ChangeState(new MoveState(machine));

            context.MoveInput = Vector2.zero;
            machine.Tick();

            Assert.IsInstanceOf<IdleState>(machine.CurrentState);
        }
    }
}
```

- [ ] **Step 3: Run tests, verify RED (compile failure — `IdleState`/`MoveState` don't exist yet)**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `test-run.log` contains `error CS0246` referencing `IdleState` and `MoveState`.

- [ ] **Step 4: Implement `IdleState` and `MoveState`**

`Assets/Scripts/Player/States/IdleState.cs`:
```csharp
using Core.FSM;

namespace Player.States
{
    public class IdleState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public IdleState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_machine.Owner.AnimationDriver.Play("Idle");
        }

        public void Tick()
        {
            if (m_machine.Owner.MoveInput.sqrMagnitude > 0f)
            {
                m_machine.ChangeState(new MoveState(m_machine));
            }
        }

        public void FixedTick() { }

        public void Exit() { }
    }
}
```

`Assets/Scripts/Player/States/MoveState.cs`:
```csharp
using Core.FSM;

namespace Player.States
{
    public class MoveState : IState
    {
        private readonly StateMachine<IPlayerStateContext> m_machine;

        public MoveState(StateMachine<IPlayerStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_machine.Owner.AnimationDriver.Play("Move");
        }

        public void Tick()
        {
            if (m_machine.Owner.MoveInput.sqrMagnitude <= 0f)
            {
                m_machine.ChangeState(new IdleState(m_machine));
            }
        }

        public void FixedTick() { }

        public void Exit() { }
    }
}
```

- [ ] **Step 5: Run tests, verify GREEN**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 6: Commit**

```bash
git add Assets/Scripts/Player/IPlayerStateContext.cs Assets/Scripts/Player/States Assets/Tests/EditMode/Player
git commit -m "feat: add Player Idle/Move states driven by shared FSM"
```

---

## Task 7: ActorPlayer Wiring

**Files:**
- Create: `Assets/Scripts/Player/ActorPlayer.cs`

This is thin `MonoBehaviour` wiring with no branching logic of its own (all decisions live in the already-tested states), so it isn't unit tested here. Actual New Input System wiring (reading `InputSystem_Actions.inputactions` and calling `SetMoveInput`) and attaching a real `Animator`/Animator Controller happen in the next plan once movement/input work starts — this step only proves the FSM boots and ticks correctly inside a `MonoBehaviour` lifecycle, on top of `ActorBase`.

- [ ] **Step 1: Create `ActorPlayer`**

`Assets/Scripts/Player/ActorPlayer.cs`:
```csharp
using Actor;
using Core.FSM;
using Player.States;
using UnityEngine;

namespace Player
{
    public class ActorPlayer : ActorBase, IPlayerStateContext, IInputActor
    {
        public Vector2 MoveInput { get; private set; }

        private StateMachine<IPlayerStateContext> m_stateMachine;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IPlayerStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));
        }

        private void Update()
        {
            m_stateMachine.Tick();
        }

        private void FixedUpdate()
        {
            m_stateMachine.FixedTick();
        }

        public void SetMoveInput(Vector2 input)
        {
            MoveInput = input;
        }
    }
}
```

- [ ] **Step 2: Verify the project still compiles and existing tests still pass**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 3: Commit**

```bash
git add Assets/Scripts/Player/ActorPlayer.cs
git commit -m "feat: wire ActorPlayer (ActorBase + Player state machine + IInputActor)"
```

---

## Task 8: Enemy States + Behavior Tree (Idle/Chase)

**Files:**
- Create: `Assets/Scripts/Enemy/IEnemyStateContext.cs`
- Create: `Assets/Scripts/Enemy/States/IdleState.cs`
- Create: `Assets/Scripts/Enemy/States/ChaseState.cs`
- Create: `Assets/Scripts/Enemy/EnemyBrain.cs`
- Test: `Assets/Tests/EditMode/Enemy/EnemyStateTests.cs`
- Test: `Assets/Tests/EditMode/Enemy/EnemyBrainTests.cs`

- [ ] **Step 1: Create `IEnemyStateContext` (declarative, no test needed)**

`Assets/Scripts/Enemy/IEnemyStateContext.cs`:
```csharp
using Core.Animation;

namespace Enemy
{
    public interface IEnemyStateContext
    {
        float DistanceToPlayer { get; }
        IAnimationDriver AnimationDriver { get; }
    }
}
```

- [ ] **Step 2: Write failing tests for `IdleState`/`ChaseState` animation hookup**

`Assets/Tests/EditMode/Enemy/EnemyStateTests.cs`:
```csharp
using NUnit.Framework;
using Core.Animation;
using Core.FSM;
using Enemy;
using Enemy.States;

namespace Enemy.Tests.States
{
    public class EnemyStateTests
    {
        private class SpyAnimationDriver : IAnimationDriver
        {
            public string LastStateName;
            public void Play(string stateName) => LastStateName = stateName;
        }

        private class FakeEnemyContext : IEnemyStateContext
        {
            public float DistanceToPlayer { get; set; }
            public IAnimationDriver AnimationDriver { get; } = new SpyAnimationDriver();
        }

        [Test]
        public void IdleState_Enter_PlaysIdleAnimation()
        {
            var context = new FakeEnemyContext();
            var machine = new StateMachine<IEnemyStateContext>(context);

            machine.ChangeState(new IdleState(machine));

            Assert.AreEqual("Idle", ((SpyAnimationDriver)context.AnimationDriver).LastStateName);
        }

        [Test]
        public void ChaseState_Enter_PlaysChaseAnimation()
        {
            var context = new FakeEnemyContext();
            var machine = new StateMachine<IEnemyStateContext>(context);

            machine.ChangeState(new ChaseState(machine));

            Assert.AreEqual("Chase", ((SpyAnimationDriver)context.AnimationDriver).LastStateName);
        }
    }
}
```

- [ ] **Step 3: Write failing tests for `EnemyBrain`**

`Assets/Tests/EditMode/Enemy/EnemyBrainTests.cs`:
```csharp
using NUnit.Framework;
using Core.Animation;
using Core.FSM;
using Enemy;
using Enemy.States;

namespace Enemy.Tests
{
    public class EnemyBrainTests
    {
        private class SpyAnimationDriver : IAnimationDriver
        {
            public void Play(string stateName) { }
        }

        private class FakeEnemyContext : IEnemyStateContext
        {
            public float DistanceToPlayer { get; set; }
            public IAnimationDriver AnimationDriver { get; } = new SpyAnimationDriver();
        }

        [Test]
        public void Tick_PlayerWithinRange_TransitionsToChaseState()
        {
            var context = new FakeEnemyContext { DistanceToPlayer = 3f };
            var machine = new StateMachine<IEnemyStateContext>(context);
            machine.ChangeState(new IdleState(machine));
            var brain = new EnemyBrain(machine);

            brain.Tick();

            Assert.IsInstanceOf<ChaseState>(machine.CurrentState);
        }

        [Test]
        public void Tick_PlayerOutOfRange_StaysInIdleState()
        {
            var context = new FakeEnemyContext { DistanceToPlayer = 10f };
            var machine = new StateMachine<IEnemyStateContext>(context);
            machine.ChangeState(new IdleState(machine));
            var brain = new EnemyBrain(machine);

            brain.Tick();

            Assert.IsInstanceOf<IdleState>(machine.CurrentState);
        }

        [Test]
        public void Tick_AlreadyChasing_DoesNotReenterChaseState()
        {
            var context = new FakeEnemyContext { DistanceToPlayer = 3f };
            var machine = new StateMachine<IEnemyStateContext>(context);
            machine.ChangeState(new IdleState(machine));
            var brain = new EnemyBrain(machine);
            brain.Tick();
            var chaseStateInstance = machine.CurrentState;

            brain.Tick();

            Assert.AreSame(chaseStateInstance, machine.CurrentState);
        }
    }
}
```

- [ ] **Step 4: Run tests, verify RED (compile failure — `IdleState`/`ChaseState`/`EnemyBrain` don't exist yet)**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `test-run.log` contains `error CS0246` referencing `IdleState`, `ChaseState`, and `EnemyBrain`.

- [ ] **Step 5: Implement `IdleState`, `ChaseState`, `EnemyBrain`**

`Assets/Scripts/Enemy/States/IdleState.cs`:
```csharp
using Core.FSM;

namespace Enemy.States
{
    public class IdleState : IState
    {
        private readonly StateMachine<IEnemyStateContext> m_machine;

        public IdleState(StateMachine<IEnemyStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_machine.Owner.AnimationDriver.Play("Idle");
        }

        public void Tick() { }

        public void FixedTick() { }

        public void Exit() { }
    }
}
```

`Assets/Scripts/Enemy/States/ChaseState.cs`:
```csharp
using Core.FSM;

namespace Enemy.States
{
    public class ChaseState : IState
    {
        private readonly StateMachine<IEnemyStateContext> m_machine;

        public ChaseState(StateMachine<IEnemyStateContext> machine)
        {
            m_machine = machine;
        }

        public void Enter()
        {
            m_machine.Owner.AnimationDriver.Play("Chase");
        }

        public void Tick() { }

        public void FixedTick() { }

        public void Exit() { }
    }
}
```

`Assets/Scripts/Enemy/EnemyBrain.cs`:
```csharp
using System;
using Core.BT;
using Core.FSM;
using Enemy.States;

namespace Enemy
{
    public class EnemyBrain
    {
        private const float DetectionRange = 5f;

        private readonly Node m_root;

        public EnemyBrain(StateMachine<IEnemyStateContext> stateMachine)
        {
            m_root = new Selector(new Node[]
            {
                new Sequence(new Node[]
                {
                    new ConditionNode(() => stateMachine.Owner.DistanceToPlayer <= DetectionRange),
                    new ActionNode(() => ChangeStateIfNeeded<ChaseState>(stateMachine, () => new ChaseState(stateMachine)))
                }),
                new ActionNode(() => ChangeStateIfNeeded<IdleState>(stateMachine, () => new IdleState(stateMachine)))
            });
        }

        public void Tick()
        {
            m_root.Evaluate();
        }

        private static NodeState ChangeStateIfNeeded<TState>(StateMachine<IEnemyStateContext> machine, Func<IState> factory)
            where TState : IState
        {
            if (!(machine.CurrentState is TState))
            {
                machine.ChangeState(factory());
            }

            return NodeState.Success;
        }
    }
}
```

- [ ] **Step 6: Run tests, verify GREEN**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 7: Commit**

```bash
git add Assets/Scripts/Enemy/IEnemyStateContext.cs Assets/Scripts/Enemy/States Assets/Scripts/Enemy/EnemyBrain.cs Assets/Tests/EditMode/Enemy
git commit -m "feat: add Enemy Idle/Chase states with BT decision layer over shared FSM"
```

---

## Task 9: ActorMonster Wiring

**Files:**
- Create: `Assets/Scripts/Enemy/ActorMonster.cs`

Same rationale as Task 7: thin `MonoBehaviour` wiring, no new branching logic, not unit tested. Assigning `m_player` and a real `Animator` in a scene happens once there's an actual player prefab to point at.

- [ ] **Step 1: Create `ActorMonster`**

`Assets/Scripts/Enemy/ActorMonster.cs`:
```csharp
using Actor;
using Core.FSM;
using Enemy.States;
using UnityEngine;

namespace Enemy
{
    public class ActorMonster : ActorBase, IEnemyStateContext
    {
        [SerializeField] private Transform m_player;

        public float DistanceToPlayer =>
            m_player == null ? float.MaxValue : Vector3.Distance(transform.position, m_player.position);

        private StateMachine<IEnemyStateContext> m_stateMachine;
        private EnemyBrain m_brain;

        protected override void Awake()
        {
            base.Awake();
            m_stateMachine = new StateMachine<IEnemyStateContext>(this);
            m_stateMachine.ChangeState(new IdleState(m_stateMachine));
            m_brain = new EnemyBrain(m_stateMachine);
        }

        private void Update()
        {
            m_brain.Tick();
            m_stateMachine.Tick();
        }

        private void FixedUpdate()
        {
            m_stateMachine.FixedTick();
        }
    }
}
```

- [ ] **Step 2: Verify the project still compiles and all tests still pass**

Run:
```bash
"/c/Program Files/Unity 6000.0.27f1/Editor/Unity.exe" -runTests -batchmode -projectPath "/c/Steam_kos" -testResults "/c/Steam_kos/TestResults.xml" -testPlatform EditMode -logFile "/c/Steam_kos/test-run.log" -quit
```
Expected: `TestResults.xml` root element has `result="Passed"` and `failed="0"`.

- [ ] **Step 3: Commit**

```bash
git add Assets/Scripts/Enemy/ActorMonster.cs
git commit -m "feat: wire ActorMonster (ActorBase + Enemy BT+FSM hybrid)"
```

---

## Task 10: Document the New Layout and Push

**Files:**
- Modify: `CLAUDE.md`

- [ ] **Step 1: Update the "Working in this codebase" section of `CLAUDE.md`**

Append this paragraph after the existing "Scripts live under `Assets/Scripts/`..." bullet:

```markdown
- As of the combat core architecture work, `Assets/Scripts/` is split into four assemblies: `Core` (`Assets/Scripts/Core/`, no MonoBehaviour dependency — `FSM/` for `IState`/`StateMachine<TOwner>`, `BT/` for the hand-rolled Behavior Tree, `Animation/` for the `IAnimationDriver` abstraction), `Actor` (`Assets/Scripts/Actor/` — `ActorBase` holding health/damage/death and the `IAnimationDriver`, plus `IInputActor` for input-capable actors), `Player` (`Assets/Scripts/Player/` — `ActorPlayer : ActorBase, IPlayerStateContext, IInputActor`), and `Enemy` (`Assets/Scripts/Enemy/` — `ActorMonster : ActorBase, IEnemyStateContext`), each `.asmdef` referencing the ones below it (`Player`/`Enemy` → `Actor` → `Core`). EditMode tests live under `Assets/Tests/EditMode/` in the `EditModeTests` assembly and run via `Unity.exe -runTests -batchmode -projectPath . -testResults <path> -testPlatform EditMode -quit`. Player/Enemy each expose a small `I*StateContext` interface implemented by their `Actor*` `MonoBehaviour`, so state-transition logic is tested against a fake context rather than a real `Animator`/`GameObject`. See `docs/superpowers/specs/2026-07-13-combat-core-architecture-design.md` for the full design.
```

- [ ] **Step 2: Commit**

```bash
git add CLAUDE.md
git commit -m "docs: document Core/Actor/Player/Enemy assembly layout and EditMode test setup"
```

- [ ] **Step 3: Push to GitHub**

```bash
git push origin master
```
Expected: push succeeds with no rejected refs.

- [ ] **Step 4: Verify the remote is up to date**

```bash
git log origin/master -1 --oneline
git log HEAD -1 --oneline
```
Expected: both commands print the same commit hash.
