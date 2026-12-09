## Contribution Policy

Contributions are welcome. But randomizers do involve a lot of interdependent parts, so there's always the possibility I'd have to reject a change that doesn't fit well with the rest of the project, so if you're not sure please talk to me about your change before investing significant effort. In particular, if it's a feature you'd like to see enabled by default (opt-out rather than opt-in), the bar will be pretty high.

Many [open issues](https://github.com/IxrecsRandomizers/NineSolsArchipelagoRandomizer/issues) are for known bugs I can't fix or features that I would be happy to see implemented. These are safe bets to pick up.

## Running From Source

### Prerequisites

In addition to the prerequisites from [Installation](README.md#installation):

- Make sure you have a `git` or Github client
- Install [Visual Studio Community](https://visualstudio.microsoft.com/vs/community/)

### Building and Running the 9S Mod

- Uninstall the randomizer in r2modman if it's already installed. For development, we want to "hot reload" the randomizer mod via BepinExScriptEngine, and trying to load a second copy of an already loaded mod breaks everything.
- Now `git clone` this repository
- Inside your local clone, open `ArchipelagoRandomizer.sln` with Visual Studio. Simply double-clicking it should work.
- In Visual Studio, open the `ArchipelagoRandomizer.csproj` project file. In the Solution Explorer sidebar, the project file is displayed just below the "Solution" file with no file extension.
	- Edit all the references to my Users/ folder to reference yours instead.
	- Make sure `ProfileDir` in particular is pointing to the correct folder for the r2modman profile you want to develop with.
- Tell Visual Studio to build the solution. Click "Build" then "Build Solution", or press Ctrl+Shift+B.
- An `ArchipelagoRandomizer.dll` file should appear in `$(ProfileDir)/BepInEx/scripts`
- In r2modman, install BepinExScriptEngine, and click the big blue "Start modded" button as usual.
- Once the game is running, press F6. This tells the BepInEx Script Engine to hot reload all mods in the current r2modman profile's `/BepInEx/scripts` folder. In the console window, you should see logs like:
```
[Info   :Script Engine] Loading plugins from <your profile folder>\BepInEx\scripts\ArchipelagoRandomizer.dll
[Info   :Script Engine] Loading ArchipelagoRandomizer
<any other mods you've set up for hot reloading>
[Message:Script Engine] Reloaded all plugins!
```
- Keep in mind that hot reloading throws out a lot of state, particularly the Archipelago server connection. Depending on what I'm testing, sometimes I can just Ctrl+Shift+B in Visual Studio and F6 in the middle of gameplay to test small changes. Other times I need to quit to the main menu, F6 there, and reload the save I was testing on to e.g. re-establish the AP connection, but that's still significantly faster than closing and relaunching the whole game.

### The .apworld file

- `git clone` my Archipelago fork at https://github.com/IxrecsRandomizers/Archipelago
- If you haven't done Archipelago world development before and don't have strong opinions about which toolchain to use, then follow the recommendations in Archipelago's own documentation, starting at https://github.com/ArchipelagoMW/Archipelago/blob/main/docs/running%20from%20source.md .
  - Don't skip [using PyCharm for test running](https://github.com/ArchipelagoMW/Archipelago/blob/main/docs/tests.md#running-tests). We have a lot of world tests.
  - [This part]( https://github.com/ArchipelagoMW/Archipelago/blob/main/docs/apworld%20specification.md#build-apworlds-launcher-component) covers actually building the .apworld file. Do not manually zip the folder.

## Release Process

In the unlikely event that someone else has to take over 9S AP rando releases for me, these are the steps I follow every time I release a new version. Obviously some of these steps could be automated, but many of them fundamentally can't be, and many are valuable ways of double-checking that I haven't forgotten something critical before committing to a release.

- source/git updates:
	- check/update the "world_version" string in the .apworld's archipelago.json manifest
	- check/update the mod repo's submodule (`git submodule update --remote`)
	- check/update the mod repo's version numbers in:
		- The project/.csproj file
		- The runtime version check in ConnectionAndPopup.cs
		- `thunderstore/thunderstore.toml`
	- check that both repos are clean, on the latest commit on their default branches (both local and remote)
	- open [our Github Releases page](https://github.com/Ixrec/NineSolsArchipelagoRandomizer/releases) and click on "Draft a new release"
	- write release notes

- build the .apworld:
	- in PyCharm, run the unittests one last time
	- run AP's "Build APWorlds" tool, which should automatically open the build folder when it's done
	- attach `build/apworlds/nine_sols.apworld` to the github release

- build the mod:
	- in Visual Studio, run "Clean Solution"
	- in your NineSolsArchipelagoRandomizer clone, open your favorite terminal/cli and run `dotnet publish`
	- open `thunderstore/build/` and find the new mod build you just made
	- attach the new mod build to the github release

- create the example .yaml:
	- if nothing about the .yaml/generation options has changed since the last release, simply attach the example `Nine.Sols.yaml` in the mod repo to the github release
	- if something did change, then update `Nine.Sols.yaml` in the mod repo accordingly
		- depending on what changed, it may be helpful to run "Generate Template Options" in the AP Launcher to get a fresh template .yaml

- point of no return / actually releasing:
	- create and push a `releases/X.Y.Z` branch in the mod repo
	- create and push an `ns_releases/X.Y.Z` branch in the AP fork
	- double-check that the github release has all 3 files attached (.apworld, mod .zip, example .yaml)
	- open https://thunderstore.io/package/create/ and drag the new mod build onto it
		- enter Team: Ixrec, Communities: Nine Sols, Categories: Mods
	- click "Submit" on Thunderstore and "Publish release" on the github release
		- It's been a long time since we had Thunderstore incorrectly reject the mod, but if that happens the Thunderstore Discord server has a channel to ask for manual review.

- Discord updates:
	- in the "Archipelago" server's "Nine Sols" channel (https://discord.com/channels/731205301247803413/1532480133946937605), update the pinned messages; typically this means pinning a message about the new release, and unpinning a message about the previous release
	- forward a message about the new release to #apworld-news (you'll want to add a `# Nine Sols vX.Y.Z` header at forwarding time, then delete it afterwards for the pin)
	- also forward a message about the new release to the 9S Modding server's `#mods`'s Archipelago Randomizer thread (typically the same message without the header)
