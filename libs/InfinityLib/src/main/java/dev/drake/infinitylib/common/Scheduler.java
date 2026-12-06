package dev.drake.infinitylib.common;

import java.util.concurrent.TimeUnit;

import javax.annotation.ParametersAreNonnullByDefault;

import lombok.experimental.UtilityClass;

import org.bukkit.Bukkit;
import org.bukkit.Location;
import org.bukkit.block.Block;
import org.bukkit.entity.Entity;

import dev.drake.infinitylib.core.AbstractAddon;

/**
 * A class for scheduling tasks
 * <p>
 * servidor-mine (Folia): there is no main thread. The methods without a location run on the
 * global region thread (fine for logs, registries, config) and MUST NOT touch blocks or entities;
 * use the {@link Location}/{@link Block}/{@link Entity} overloads for that. "Async" runs on
 * Paper's async scheduler. Folia needs delays of at least 1 tick.
 *
 * @author Mooy1
 */
@UtilityClass
@ParametersAreNonnullByDefault
public final class Scheduler {

    // Global region (no world access)

    public static void run(Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().run(AbstractAddon.instance(), task -> runnable.run());
    }

    public static void run(int delayTicks, Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().runDelayed(AbstractAddon.instance(), task -> runnable.run(), Math.max(1, delayTicks));
    }

    public static void repeat(int intervalTicks, Runnable runnable) {
        repeat(intervalTicks, 1, runnable);
    }

    public static void repeat(int intervalTicks, int delayTicks, Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().runAtFixedRate(AbstractAddon.instance(), task -> runnable.run(), Math.max(1, delayTicks), Math.max(1, intervalTicks));
    }

    // Region that owns a block / location

    public static void run(Location location, Runnable runnable) {
        Bukkit.getRegionScheduler().run(AbstractAddon.instance(), location, task -> runnable.run());
    }

    public static void run(int delayTicks, Location location, Runnable runnable) {
        Bukkit.getRegionScheduler().runDelayed(AbstractAddon.instance(), location, task -> runnable.run(), Math.max(1, delayTicks));
    }

    public static void run(Block block, Runnable runnable) {
        run(block.getLocation(), runnable);
    }

    public static void run(int delayTicks, Block block, Runnable runnable) {
        run(delayTicks, block.getLocation(), runnable);
    }

    // Thread of an entity / player (follows it across regions; skipped if it is removed)

    public static void run(Entity entity, Runnable runnable) {
        run(1, entity, runnable);
    }

    public static void run(int delayTicks, Entity entity, Runnable runnable) {
        entity.getScheduler().runDelayed(AbstractAddon.instance(), task -> runnable.run(), null, Math.max(1, delayTicks));
    }

    public static void repeat(int intervalTicks, Entity entity, Runnable runnable) {
        entity.getScheduler().runAtFixedRate(AbstractAddon.instance(), task -> runnable.run(), null, 1, Math.max(1, intervalTicks));
    }

    // Async (1 tick = 50 ms)

    public static void runAsync(Runnable runnable) {
        Bukkit.getAsyncScheduler().runNow(AbstractAddon.instance(), task -> runnable.run());
    }

    public static void runAsync(int delayTicks, Runnable runnable) {
        Bukkit.getAsyncScheduler().runDelayed(AbstractAddon.instance(), task -> runnable.run(), Math.max(1, delayTicks) * 50L, TimeUnit.MILLISECONDS);
    }

    public static void repeatAsync(int intervalTicks, Runnable runnable) {
        repeatAsync(intervalTicks, 1, runnable);
    }

    public static void repeatAsync(int intervalTicks, int delayTicks, Runnable runnable) {
        Bukkit.getAsyncScheduler().runAtFixedRate(AbstractAddon.instance(), task -> runnable.run(), Math.max(1, delayTicks) * 50L, Math.max(1, intervalTicks) * 50L, TimeUnit.MILLISECONDS);
    }

}
