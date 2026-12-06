package com.github.drakescraft_labs.mobcapturer.utils;

import org.bukkit.Bukkit;

/**
 * servidor-mine: substitui o da GuizhanLib (so isso era usado dela).
 * Le "1.21.11" ou "26.3" do servidor; versoes 26+ contam como mais novas que qualquer 1.x.
 */
public final class MinecraftVersionUtil {

    private MinecraftVersionUtil() {}

    public static boolean isAtLeast(int minor) {
        return isAtLeast(minor, 0);
    }

    public static boolean isAtLeast(int minor, int patch) {
        String[] parts = Bukkit.getMinecraftVersion().split("\\.");
        int major = Integer.parseInt(parts[0]);
        if (major > 1) {
            return true;
        }
        int serverMinor = parts.length > 1 ? Integer.parseInt(parts[1]) : 0;
        int serverPatch = parts.length > 2 ? Integer.parseInt(parts[2]) : 0;
        return serverMinor > minor || (serverMinor == minor && serverPatch >= patch);
    }
}