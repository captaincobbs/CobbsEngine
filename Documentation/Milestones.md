# CobbsEngine milestones

| Milestone | Status | Completion check |
|---|---|---|
| 1. Define the engine lifecycle | In review | Trace host creation through the first loading frame and the transition to gameplay. Trace normal close and required service failure, including who releases each resource. |
| 2. Boot an empty desktop game | Ready to start | Open and close a MonoGame window on the first desktop target. Verify startup and cleanup with diagnostics and exercise partial startup failure in `Engine.Core.Tests`. |
| 3. Build the inventory demo | Proposed | Load item definitions from two modules, spawn them through a debug action, and move and rotate them in one grid. Invalid placement preserves the prior state. |
| 4. Extend inventory rules | Later | Define and verify nested placement restrictions and automatic movement for heavy and floating items. |

## Current checkpoint

- [Lifecycle design](Lifecycle.md) and [boot timeline](boot%20timeline.md) are drafted.
- The timeline now places the first loading frame after `LoadContent()` and gives startup failure an in-window error state.
- `MainGame` receives the prepared `EngineHost` and takes startup error acknowledgment through its shutdown path. Service startup begins during loading, and `GameRuntime` is created after required services are ready.
- First desktop boot check: open a window, draw a loading frame, then switch to a visibly different frame after one test service starts.
- Before enabling parallel startup, trace how a window close requests cancellation and how the host waits for pending startup work before disposal.
- Complete the failure trace with cleanup order and what happens to a dependent of a failed optional service.
