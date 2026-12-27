Engine.CreateHost gets launch args, platform data, and monogame data

Engine.CreateHost:
- Parse launch args, return non-consumed launch args so that game has its chance to consume them
- Start the settings manager, load settings
- Interpret launch args + settings, and adjust how enginehost is initialized accordingly
- Create the engine environment (static struct containing information about the current platform, run mode, backend) that anything may access
- Initialize diagnostics (uses settings)
- ServiceManager scans for services in all solution assemblies, reference to current ServiceManager given to Service class for shorthand access.
  ServiceManager discards registered services that aren't valid for the current environment, choosing top priority service registration for each registered interface, then creates tiers based on that.
- Create new EngineHost with all managers, settings, engine environment, and unclaimed launch args

EngineHost.InitializeAsync
- Initialize Diagnostics (it was buffering / mirroring buffers to console until now, this sets up the output log file)
- Return

Create new MainGame: EngineGame from EngineHost, Game.Run():
- Call game constructor, initialize monogame, feed services monogame data as needed
- Game.Run is called
- Load UI engine
- game.LoadContent() is called, Monogame's content manager is now available for interacting with content
- Load / Create Loading screen, on first frame after LoadContent(), display it
- Initialize all services from service manager
- All service initializations are run as async Tasks, each tier is run at the same time, reporting their progress to EngineHost
- Game loop is running normally, services are being initialized asynchronously. As their progress is updated, the EngineHost adds each weighted local progress to a "total progress", and this total progress is displayed on the loading screen each update/draw call
- If something fails while this things are loading, the game transitions to an error screen, prompting the user to press okay. Once the user hits okay, the game shuts down and Diagnostics outputs an error log.
- The ErrorScreen is owned by the MainGame, during the initialization phase, if the EngineHost fails, it takes the error information, creates an impromptu screen for the error with an "okay" button. The button press calls MainGame.Shutdown(), which starts disposing the Game, EngineHost, and any initialized services in reverse order. Stop boot process here.
- Otherwise, create GameRuntime from initialized EngineHost:
	- Gameruntime (eventually) calls EngineHost.Update/Draw with MainGame.Update/Draw()
	- GameRuntime handles updating all the "background stuff" that the game uses to interact with the engine, serves as a "middleman" to access clean engine functionality
- GameRuntime is attached to EngineGame
- MainGame loads the initial "scene"
- Begin gameplay