package net.guizhanss.guizhanlib.slimefun.addon;

import java.util.concurrent.TimeUnit;

import javax.annotation.Nonnull;
import javax.annotation.ParametersAreNonnullByDefault;

import com.google.common.base.Preconditions;

import org.bukkit.Bukkit;
import org.bukkit.plugin.Plugin;

/**
 * A class for scheduling tasks.
 * Modified from InfinityLib
 * <p>
 * servidor-mine (Folia): substitui a classe da GuizhanLib 1.8.1 (que usa o BukkitScheduler, recusado
 * pelo Folia). O maven-shade usa esta no lugar da original. Sem local: scheduler global (nao mexer em
 * blocos/entidades daqui); "Async": AsyncScheduler do Paper. Folia exige atraso de pelo menos 1 tick.
 *
 * @author Mooy1
 * @author ybw0014
 */
@ParametersAreNonnullByDefault
public final class Scheduler {

    private final Plugin plugin;

    public Scheduler(@Nonnull Plugin plugin) {
        Preconditions.checkArgument(plugin != null, "Plugin instance cannot be null");
        this.plugin = plugin;
    }

    public void run(@Nonnull Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().run(plugin, task -> runnable.run());
    }

    public void runAsync(@Nonnull Runnable runnable) {
        Bukkit.getAsyncScheduler().runNow(plugin, task -> runnable.run());
    }

    public void run(int delayTicks, @Nonnull Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().runDelayed(plugin, task -> runnable.run(), Math.max(1, delayTicks));
    }

    public void runAsync(int delayTicks, @Nonnull Runnable runnable) {
        Bukkit.getAsyncScheduler().runDelayed(plugin, task -> runnable.run(), Math.max(1, delayTicks) * 50L, TimeUnit.MILLISECONDS);
    }

    public void repeat(int intervalTicks, @Nonnull Runnable runnable) {
        repeat(intervalTicks, 1, runnable);
    }

    public void repeatAsync(int intervalTicks, @Nonnull Runnable runnable) {
        repeatAsync(intervalTicks, 1, runnable);
    }

    public void repeat(int intervalTicks, int delayTicks, @Nonnull Runnable runnable) {
        Bukkit.getGlobalRegionScheduler().runAtFixedRate(plugin, task -> runnable.run(), Math.max(1, delayTicks), Math.max(1, intervalTicks));
    }

    public void repeatAsync(int intervalTicks, int delayTicks, @Nonnull Runnable runnable) {
        Bukkit.getAsyncScheduler().runAtFixedRate(plugin, task -> runnable.run(), Math.max(1, delayTicks) * 50L, Math.max(1, intervalTicks) * 50L, TimeUnit.MILLISECONDS);
    }
}