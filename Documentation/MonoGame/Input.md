# Input design proposal

Status is proposed. New types and policies below need review before implementation.

## Goals

- Keep action definitions serializable and put evaluation in InputService.
- Support keyboard, mouse, and gamepads through named actions.
- Preserve device identity. Games decide player assignment.
- Start with one evaluated map accepting all devices.
- Support manually requested physical-position translation between QWERTY and Dvorak.
- Begin with button, scalar, and Vector2 values.

## Serialized definitions

Each binding describes one alternative input for an action. A composite gives individual controls explicit roles.

```mermaid
classDiagram
    direction TB
    class ActionMap {
        string Name
        ActionDefinition[] Actions
    }
    class ActionDefinition {
        string Name
        ControlType ControlType
        ActionBinding[] Bindings
    }
    class ActionBinding {
        string Identifier
        BindingShape Shape
        ControlReference[] Controls
        ActionProcessor[] Processors
        ActionInteraction Interaction
    }
    class ControlReference {
        DeviceKind DeviceKind
        string ControlIdentifier
        ControlRole Role
    }
    class ActionProcessor {
        ProcessorType Type
        Parameters Parameters
    }
    class ActionInteraction {
        InteractionType Type
        float DurationSeconds
        int RequiredPressCount
    }
    ActionMap "1" *-- "0..*" ActionDefinition
    ActionDefinition "1" *-- "1..*" ActionBinding
    ActionBinding "1" *-- "1..*" ControlReference
    ActionBinding "1" *-- "0..*" ActionProcessor
    ActionBinding "1" *-- "0..1" ActionInteraction
```

`Parameters` is a placeholder for processor-specific configuration. Names describe proposed responsibilities rather than final C# contracts. An absent interaction allows continuous value evaluation.

| Binding shape | Roles | Example |
|---|---|---|
| Single control | Value | Left stick, trigger, key, mouse position |
| Axis composite | Negative, Positive | A and D produce a scalar |
| Vector composite | Up, Down, Left, Right | WASD produces a Vector2 |

Move has separate WASD, left-stick, and D-pad bindings. Each produces a candidate vector. Validation checks required roles and compatibility with the action's value type. This proposal replaces the current parallel device arrays with controls that have explicit roles.

## Runtime ownership

Definitions can be shared. Each evaluated map instance owns its enabled status, action values, and interaction state. InputService evaluates and updates these objects.

```mermaid
classDiagram
    direction TB
    class InputService {
        Update(elapsedTime, isFocused)
        FindAction(identifier)
    }
    class InputSnapshot {
        KeyboardContext Keyboard
        MouseContext Mouse
        GamePadContexts GamePads
    }
    class ActionMapState {
        bool Enabled
        DeviceSelection Devices
    }
    class ActionState {
        InputValue CurrentValue
        InputValue PreviousValue
        ActionPhase Phase
        DeviceIdentity SourceDevice
    }
    class BindingState {
        float HeldSeconds
        int PressCount
        float InteractionElapsedSeconds
    }
    InputService "1" *-- "1" InputSnapshot
    InputService "1" *-- "0..*" ActionMapState
    ActionMapState "1" *-- "0..*" ActionState
    ActionState "1" *-- "0..*" BindingState
```

Each ActionMapState references an ActionMap definition, each ActionState references an ActionDefinition, and each BindingState references an ActionBinding plus its source device. These references connect the two diagrams.

InputValue represents a button, scalar, or Vector2. Its C# representation remains undecided. An action handle exposes typed reads and phase information.

The proposed interaction scope is per binding and device. A hold on controller two therefore starts its own timer even if controller one was holding the same control. The action combines eligible results afterward. Combined results may need several contributing device identities.

## Evaluation sequence

1. Poll devices once per input update and preserve the last current snapshot as previous.
2. Evaluate enabled maps against the snapshot.
3. Read and compose each binding's raw value.
4. Apply its processors in order.
5. Advance its interaction using the processed value and supplied elapsed time.
6. Select the action result and update its value and phase.
7. Publish consistent results for game code to read.

Processors and interactions initially belong to bindings. This makes stick dead zones and independent hold timers explicit. Action-wide processing remains a later decision. Keep evaluation on the game thread initially. Publish immutable results if another thread needs them later.

## Settings and layouts

Keep defaults separate from saved overrides. Resolve action and binding identifiers into effective definitions when loading or rebinding. A missing override uses the default. An explicit unbind disables the binding.

Translate a source key to its row and column, then find the target key at that position. Translate each keyboard control in a composite. Preserve mouse and gamepad controls. Validate a proposed conversion before applying it and report missing positions.

| QWERTY | Position | Dvorak |
|---|---|---|
| W | 1, 2 | OemComma |
| A | 2, 1 | A |
| S | 2, 2 | O |
| D | 2, 3 | E |

Map JSON `col` explicitly to LayoutKey.Column or use consistent names. Verify that the MonoGame backend reports the expected translated keys on each test layout.

## Open decisions

- Simultaneous bindings could select greatest magnitude, latest activity, or combine values. Greatest magnitude is proposed. Define deterministic ties.
- Opposite digital directions cancel and keyboard diagonals normalize in the proposed Move behavior.
- Decide whether a successful hold performs once until release or repeats.
- Start with one interaction per binding. Define alternatives versus sequences before supporting several.
- Specify cancellation and reactivation behavior for focus loss, map disable, and device disconnection.
- Decide whether overrides replace entire bindings or individual fields.

## First checkpoints

1. Test released, pressed, held, and released snapshots for one key.
2. Describe Move with WASD and left-stick bindings and a simultaneous-input policy.
3. Evaluate those bindings into a Vector2 action state.
4. Describe Confirm with a three-second hold and test early release and completion using supplied elapsed time.
5. Save an override and distinguish resetting from unbinding.
6. Translate QWERTY to Dvorak and back. Test missing positions and duplicate entries.
