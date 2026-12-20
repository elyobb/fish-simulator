# Aquarium feeding repair

## Open or apply

For a separate test, extract the full archive and add the folder containing Assets, Packages and ProjectSettings to Unity Hub with Unity 6000.2.9f1. Allow time for reimport. The unused cakeslice dependency has been removed. QuickOutline remains in Assets. The full archive omits local history and generated files. Your original repo retains its history.

For an existing checkout, back up your working folder including untracked files and close Unity. Extract the small patch outside the repo. Copy its three scripts over the same paths in Assets/Scripts and merge or replace the root .gitignore. Use the corrected Packages/manifest.json and Packages/packages-lock.json as well. Leave your .meta files in place. No Inspector rewiring is required for the submitted Game scene.

## Play Mode check

Open Assets/Scenes/Game.unity. Start Play and let health drop for 10 seconds. Click Feed once. Select Tank/Food in the Hierarchy. Its SpriteRenderer should enable and show one of the three sprites above Sand. Watch Fish Sprite move toward it. Click several times while it swims. Only one serving should be active. At arrival the renderer should turn off, health should increase once by 25 percentage points (capped at full), and wandering should resume after a short pause. Repeat while idle and across a growth animation. The animation can temporarily pause swimming. Check Console for errors. Unity Play Mode has not been run in the repair environment.

Food uses the existing scene object, with the prefabs as sprite sources only. Feeding Speed on Fish defaults to 250 world units per second. Adjust Height Above Sand on the TankSpawner referenced by Food (the child, not the second copy on Tank). The value uses tank-local units above the sand collider. The existing default is 0.5. This is stationary food, not a falling animation.

## Clean the original repository

From the existing repository root on dev, review any staged work before continuing. The uploaded checkout has many untracked assets and old deleted paths. Do not discard changes, clean untracked files, or delete .git. In PowerShell or Git Bash run the following one line at a time.

```
git status --short --branch
git diff --cached --stat
git switch -c fix/aquarium-feeding
git rm -r --cached --ignore-unmatch -- Library Temp obj Logs UserSettings .vs .vscode Assembly-CSharp.csproj fish-simulator.sln fish-simulator.slnx
git add -A -- .gitignore Assets Packages ProjectSettings
git ls-files -- Library
git check-ignore -v Library/test
git diff --cached --stat -- .gitignore Assets Packages ProjectSettings
git diff --cached --name-status -- Assets Packages ProjectSettings
```

The Library listing should be empty. The ignore check should show the matched rule. Thousands of staged Library deletions are expected once. --cached leaves local files alone. Review any removed source paths, third-party redistribution rights, and Assets/_Recovery/0.unity before committing. The recovery scene is preserved in the full archive. Keep your repository private if it contains licensed assets you cannot redistribute.

```
git commit -m "Track Unity source and settings, untrack caches and restore feeding"
git status --short
```

If you want a separate cleanup commit, stage only .gitignore and the cached removals first, commit them, then stage the source. No history rewrite is needed. For a fresh clone test, reopen the project in a separate folder and verify both scenes.

## Layout

The repository root already matches the Unity root. Keep Assets, Packages (including manifest.json and packages-lock.json), ProjectSettings and .gitignore. Keep all asset and folder .meta files. Force Text and Visible Meta Files are already set. Keep local caches, IDE projects and build output out of Git. Assets/Scenes, Scripts, Prefabs, Materials and Audio are reasonable. An optional future convention is Assets/_Project for your own content and Assets/ThirdParty for imported packages. Move files through Unity's Project window and check hard-coded paths. Preserve the hierarchy below Resources used by Resources.Load and recheck Build Profiles after moving scenes.
