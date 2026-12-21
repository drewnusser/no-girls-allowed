# Codemagic setup: No Girls Allowed iOS releases

Unity Personal can't be activated on CI, so Unity never runs on Codemagic. Same flow as Outdoor Kitchen Kit:

1. **Your PC:** Unity exports the Xcode project (`Tools > iOS > Export Xcode Project for Codemagic` → `build/ios-xcode`).
2. **Your PC:** [`tools/ios-release.ps1`](../tools/ios-release.ps1) (also `Tools > iOS > Release Export to Codemagic`)
   zips the export, uploads it as a GitHub release (no 100 MB file limit there) and pushes an `ios-export-*` tag.
3. **Codemagic:** that tag starts [`codemagic.yaml`](../codemagic.yaml), which downloads the export, stamps the
   build number, runs `pod install`, signs, builds the `.ipa` and uploads it to TestFlight.

The version shown on the App Store is **Player Settings > Version** (now 3.2.2). Codemagic sets the build number.

## One-time setup

### Your PC
- Unity 6000.6.7f1 with **iOS Build Support** (installed).
- GitHub CLI signed in to the account that owns `drewnusser/no-girls-allowed` (`gh auth status`).

### Codemagic (Trick-Bow team)
1. **App**: Add application > GitHub > `drewnusser/no-girls-allowed`. If it isn't listed, give the
   Codemagic GitHub App access to the repo (GitHub > Settings > Applications > Codemagic > Configure).
2. **App Store Connect API key**: in App Store Connect > Users and Access > Integrations > Team Keys, create a key
   with the App Manager role. Add it in Codemagic > Team settings > Team integrations > Developer Portal, named
   exactly **`Trick-Bow App Store Connect`** (`codemagic.yaml` refers to that name).
3. **Certificate**: Team settings > codemagic.yaml settings > Code signing identities > iOS certificates >
   Generate certificate (Apple Distribution). Save the `.p12` and its password somewhere safe.
4. **Provisioning profile**: create an App Store profile for `com.TrickBow.NoGirlsAllowed` in the Apple
   Developer portal using that certificate, then Code signing identities > iOS provisioning profiles > Fetch profiles.
5. `APP_STORE_APPLE_ID` in `codemagic.yaml` is set (851116021). The build number is one above the highest build on
   TestFlight or the App Store (build 7 was live at the move to Codemagic), or Codemagic's build counter + 7 if that lookup fails.

No Unity license or variable group is needed.

## Each release
1. Bump **Player Settings > Version** if needed (it must be higher than the version live on the App Store).
2. Commit and push to GitHub. The script refuses an unpushed commit, because Codemagic reads
   `codemagic.yaml` from the tagged commit.
3. In Unity: **Tools > iOS > Export Xcode Project for Codemagic**, then **Release to Codemagic** in the dialog.
   The first export switches the editor to iOS and reimports assets, which takes a while.
4. Watch the build in Codemagic. When it finishes, the build is in TestFlight (after Apple's processing).
   Submit it for review from App Store Connect.

The script keeps the newest 3 export releases on GitHub and deletes older ones with their tags.

Note: the repo is public, so the export releases (the compiled game as an Xcode project) are publicly downloadable.
