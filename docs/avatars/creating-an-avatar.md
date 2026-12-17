# Creating an avatar

Avatars in Splamei Model Tracking is how you represent yourself. They're needed so people can see you, otherwise nothing would show!

Setting up an avatar is mostly straight-forward but does require some setup. If you don't want to convert your own avatar, you can try find some online that have been pre-converted and setup for you, just make sure to read any licences they may have!

## 1. Setting up Unity

To convert a model into the right format used by Splamei Model Tracking, you need to install the Unity Game Engine.

You'll need to create an account to download Unity Hub and the Unity Editor, plus a Unity licence. Don't worry! Unity has a free 'personal' plan which has more than enough for what we need so you can just use that.

Unity can be downloaded [here](https://unity.com/download) after you sign in to your account. Download the Windows installer and launch it! Follow the steps shown to install Unity Hub.

Once Unity Hub is installed, you're ready to download the editor! Navigate to 'Installs' -> 'Install Editor' -> 'Archive' and set the version dropdown to '2022' and find 'Unity 2022.3 LTS (2022.3.62f2)' and press 'Install'.

> Don't install any version newer then 2022.3.62f2 as it may result in avatars being unable to load in the app! Using this exact version ensures the best possible support with avatars

The download will take some time so be patient. After it's done, Unity is setup and ready!

## 2. Creating the project

Once the Unity Editor is installed, in Unity Hub, go into the 'Projects' page and press 'New project'. Make sure the editor version is '2022.3.62f2' and select the template '3D (Built-in Render Pipeline)'. Finally, name the project whatever you'd like and hit 'Create project'!

The creation of the project will take some time, but once it's finished, you should see the editor window.

## 3. Building your model

Next, import your model into Unity. How you'll do this will vary based on the how the model was made, rigged, and saved. If your model type isn't listed below, you'll need to follow a guide online about how to import it into Unity

### VRM (VRoid) models

Before we begin, download the latest UniVRM package (found [here](https://github.com/vrm-c/UniVRM/releases)). The name should be something like `UniVRM-x.x.x_x.unitypackage`. Here we'll be using `UniVRM-0.131.5_0c9d.unitypackage`

Now in Unity, use the menu to import the package by going 'Package' > 'Import package' > 'Import custom package' and selecting the downloaded package. When a dialog box shows with the file that will be imported, press 'Import'.

Next, let's import your model. You can do this by using the menu bar to go 'VRM0' > 'Import VRM 0.x...' and selecting your VRM model.

> Your VRM model needs to be version 0.x to work correctly with UniVRM. If you're using the newer 1.x version, you'll have to downgrade the model to 0.x first

Save the file somewhere within the `/Assets/` folder or, better yet, a new folder called something like `VRM` to keep things clean.

Now, in Unity's project view, go into the folder where you saved the model and drag the model into the scene hierachy.

Next, in the root of your project in Unity's project view, let's create a new folder to keep our project clean. Call it something like `Export` (right click and go 'Create' > 'Folder') and drag the model from the hiararchy into the folder. Unity will ask about creating a new original prefab or a variant, here, press 'Original Prefab'.

Once the model has been put in the new folder, add the Splamei Model Tracking converter package from GitHub (found [here](https://github.com/splamei/splamei-model-tracking/releases) and is named something like `Splamei.Model.Tracking.Converter.x.x.x.x.zip`). Inside will be a .unitypackage file, extract that and load it into Unity the same way you did with UniVRM.

Finally, open the converter window by pressing in the menu bar 'Splamei Model Tracking' > 'Build Avatar'. Drag the model from the `Export` folder into the prefab section and the converter will do checks to make sure everything is setup correctly. If something fails, you'll need to fix it before building. If everything passes, press the big 'Build the model' button!

The build will take a while as shaders, materials and assets need to be saved and build, but once done, File Explorer should open with the saved avatar which is ready for the main app!