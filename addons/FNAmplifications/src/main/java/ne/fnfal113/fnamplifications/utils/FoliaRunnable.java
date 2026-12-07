package ne.fnfal113.fnamplifications.utils;

import io.papermc.paper.threadedregions.scheduler.ScheduledTask;
import org.bukkit.entity.Entity;
import org.bukkit.plugin.Plugin;

/**
 * servidor-mine (Folia): substitui o BukkitRunnable nas tarefas do addon. Mesmo uso (run/cancel), mas o
 * timer roda no scheduler de uma entidade "ancora" (segue a entidade entre regioes e para se ela sumir).
 */
public abstract class FoliaRunnable implements Runnable {

    private volatile ScheduledTask task;
    private volatile boolean cancelled;

    public FoliaRunnable runTaskTimer(Plugin plugin, Entity anchor, long delay, long period) {
        task = anchor.getScheduler().runAtFixedRate(plugin, t -> {
            if (cancelled) {
                t.cancel();
                return;
            }
            run();
        }, null, Math.max(1, delay), Math.max(1, period));
        return this;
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