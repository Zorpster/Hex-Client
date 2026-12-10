using System;
using MelonLoader;
using UnityEngine;

namespace ZenithClient;

public class ZenithMod : MelonMod
{
    private Main? main;

    public override void OnInitializeMelon()
    {
        main = new Main();
        main.Start();
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        main?.SceneInitialized(buildIndex, sceneName);
    }

    public override void OnUpdate()
    {
        main?.Update();
    }

    public override void OnGUI()
    {
        main?.Gui();
    }

    public override void OnDeinitializeMelon()
    {
        main?.Stop();
        main = null;
    }
}
