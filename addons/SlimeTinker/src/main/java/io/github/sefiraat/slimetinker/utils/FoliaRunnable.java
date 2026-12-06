package io.github.sefiraat.slimetinker.utils;

import io.papermc.paper.threadedregions.scheduler.ScheduledTask;
import org.bukkit.Bukkit;
import org.bukkit.Location;
import org.bukkit.entity.Entity;
import org.bukkit.plugin.Plugin;

import java.util.function.Consumer;

/**
 * servidor-mine (Folia): substitui o BukkitRunnable. Mesmo uso (run/cancel), mas cada agendamento diz onde roda:
 * sem ancora = regiao global (nao mexer em blocos/entidades), com Location = regiao do local, com Entity =
 * scheduler da entidade (segue ela entre regioes e para se ela sumir). Folia exige atraso de pelo menos 1 tick.
 */
public abstract class FoliaRunnable implements Runnable {

    private volatile ScheduledTask task;
    private volatile boolean cancelled;

    private Consumer<ScheduledTask> body() {
        return t -> {
            if (cancelled) {
                t.cancel();
                return;
            }
            run();
        };
    }

    public void runTaskTimer(Plugin plugin, long delay, long period) {
        task = Bukkit.getGlobalRegionScheduler().runAtFixedRate(plugin, body(), Math.max(1, delay), Math.max(1, period));
    }

    public void runTaskLater(Plugin plugin, long delay) {
        task = Bukkit.getGlobalRegionScheduler().runDelayed(plugin, body(), Math.max(1, delay));
    }

    public void runTaskTimer(Plugin plugin, Location location, long delay, long period) {
        task = Bukkit.getRegionScheduler().runAtFixedRate(plugin, location, body(), Math.max(1, delay), Math.max(1, period));
    }

    public void runTaskLater(Plugin plugin, Location location, long delay) {
        task = Bukkit.getRegionScheduler().runDelayed(plugin, location, body(), Math.max(1, delay));
    }

    public void runTaskTimer(Plugin plugin, Entity entity, long delay, long period) {
        task = entity.getScheduler().runAtFixedRate(plugin, body(), null, Math.max(1, delay), Math.max(1, period));
    }

    public void runTaskLater(Plugin plugin, Entity entity, long delay) {
        task = entity.getScheduler().runDelayed(plugin, body(), null, Math.max(1, delay));
    }

    public void cancel() {
        cancelled = true;
        ScheduledTask current = task;
        if (current != null) {
            current.cancel();
        }
    }

    public boolean isCancelled() {
        return cancelled;
    }
}