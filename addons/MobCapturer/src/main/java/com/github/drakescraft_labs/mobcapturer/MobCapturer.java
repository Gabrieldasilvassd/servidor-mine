package com.github.drakescraft_labs.mobcapturer;
import javax.annotation.Nonnull;
import org.bukkit.plugin.java.JavaPlugin;

import com.github.drakescraft_labs.mobcapturer.listeners.MobCaptureListener;
import com.github.drakescraft_labs.mobcapturer.listeners.PelletListener;
import com.github.drakescraft_labs.mobcapturer.setup.Registry;
import com.github.drakescraft_labs.mobcapturer.setup.Setup;
import io.github.thebusybiscuit.slimefun4.api.SlimefunAddon;
import io.github.thebusybiscuit.slimefun4.libraries.dough.config.Config;

/**
 * MobCapturer Slimefun addon
 *
 * @author TheBusyBiscuit
 * @author ybw0014
 */
public class MobCapturer extends JavaPlugin implements SlimefunAddon {

    private static MobCapturer instance;

    private Registry registry;

    @Nonnull
    public static MobCapturer getInstance() {
        return instance;
    }

    private static void setInstance(@Nonnull MobCapturer plugin) {
        instance = plugin;
    }

    @Nonnull
    public static Registry getRegistry() {
        return getInstance().registry;
    }

    @Override
    public void onEnable() {
        setInstance(this);

        Config cfg = new Config(this);

        registry = new Registry(cfg);

        Setup.setup();

        // listeners
        new PelletListener(this);
        new MobCaptureListener(this);
    }

    @Override
    @Nonnull
    public String getBugTrackerURL() {
        return "https://github.com/Slimefun-Addon-Community/MobCapturer/issues";
    }

    @Override
    @Nonnull
    public JavaPlugin getJavaPlugin() {
        return this;
    }
}
