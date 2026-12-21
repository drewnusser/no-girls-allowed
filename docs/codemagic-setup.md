# Codemagic setup: No Girls Allowed iOS releases

The build is defined in [`codemagic.yaml`](../codemagic.yaml). Unity exports the Xcode project through
`CIBuild.BuildIOS` ([Assets/Editor/CIBuild.cs](../Assets/Editor/CIBuild.cs)), which sets the version
(`APP_VERSION`) and build number (latest TestFlight build + 1) at build time.

## 1. Commit and push the Unity 6 upgrade
Codemagic builds only what's on GitHub (github.com/drewnusser/no-girls-allowed). Commit the upgraded project (ProjectVersion.txt should read
`6000.6.7f1`), along with `codemagic.yaml` and `Assets/Editor/CIBuild.cs`, and push.

## 2. Connect the repository
Codemagic > **Add application** > **GitHub** > authorize > pick `drewnusser/no-girls-allowed`.
Project type: **Unity**. Codemagic finds `codemagic.yaml` in the repo root.

## 3. App Store Connect API key
1. In [App Store Connect](https://appstoreconnect.apple.com) > **Users and Access** > **Integrations** >
   **App Store Connect API** > **Team Keys**, generate a key with the **App Manager** role.
   Download the `.p8` file (you can download it only once) and note the **Issuer ID** and **Key ID**.
2. In Codemagic > **Team settings** > **Team integrations** > **Developer Portal** > **Manage keys**, add the key.
   Name it exactly **`Trick-Bow App Store Connect`**, because the YAML refers to it by that name.

## 4. Signing certificate
Codemagic > **Team settings** > **codemagic.yaml settings** > **Code signing identities**:
- **iOS certificates**: generate a new **Apple Distribution** certificate with the API key above
  (or upload an existing `.p12`).
- **iOS provisioning profiles**: fetch the **App Store** profile for `com.TrickBow.NoGirlsAllowed`
  (create it in the Apple Developer portal first if it expired while the membership was lapsed).

## 5. Unity license
Codemagic > the app > **Environment variables**, group **`unity_credentials`**, all marked *Secret*:
- `UNITY_EMAIL`, `UNITY_PASSWORD`: the Unity ID that owns the license
- `UNITY_SERIAL`: the license serial

Serial activation needs a paid Unity seat (Pro or Enterprise). A Personal license has no serial, so it
can't be activated this way. The workflow returns the seat at the end of each build.

## 6. Fill in the App Store Apple ID
App Store Connect > the app > **App Information** > **Apple ID** (a number like 1234567890).
Replace `APP_STORE_APPLE_ID: 0000000000` in `codemagic.yaml`.

## 7. Release
1. Set `APP_VERSION` in `codemagic.yaml` (now `3.2.2`). It must be higher than the version live on the App Store.
2. Commit, then tag and push:
   ```
   git tag v3.2.2
   git push origin v3.2.2
   ```
   You can also start the **iOS – App Store / TestFlight** workflow by hand in Codemagic.
3. The build uploads to TestFlight. Submit for review from App Store Connect, or set
   `submit_to_app_store: true` once you trust the pipeline.

The free plan includes 500 build minutes a month on M2 Macs. The first build is slow, because Unity
6000.6.7f1 may need installing and the Library cache is empty.
