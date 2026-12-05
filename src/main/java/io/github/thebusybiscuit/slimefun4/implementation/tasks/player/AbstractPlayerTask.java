package io.github.thebusybiscuit.slimefun4.implementation.tasks.player;

import javax.annotation.Nonnull;

import org.bukkit.entity.Player;

import io.papermc.paper.threadedregions.scheduler.ScheduledTask;

import io.github.thebusybiscuit.slimefun4.implementation.Slimefun;

abstract class AbstractPlayerTask implements Runnable {

    protected final Player p;
    private ScheduledTask task;

    AbstractPlayerTask(@Nonnull Player p) {
        this.p = p;
    }

    // Folia: runs on the player's own scheduler, which follows them across regions.
    // Entity schedulers need delays of at least 1 tick.
    public void schedule(long delay) {
        task = p.getScheduler().runDelayed(Slimefun.instance(), t -> run(), null, Math.max(1, delay));
    }

    public void scheduleRepeating(long delay, long interval) {
        task = p.getScheduler().runAtFixedRate(Slimefun.instance(), t -> run(), null, Math.max(1, delay), Math.max(1, interval));
    }

    @Override
    public final void run() {
        if (isValid()) {
            executeTask();
        }
    }

    /**
     * This method cancels this {@link AbstractPlayerTask}.
     */
    public final void cancel() {
        if (task != null) {
            task.cancel();
        }
    }

    /**
     * This method checks if this {@link AbstractPlayerTask} should be continued or cancelled.
     * It will also cancel this {@link AbstractPlayerTask} if it became invalid.
     * 
     * @return Whether this {@link AbstractPlayerTask} is still valid
     */
    protected boolean isValid() {
        if (!p.isOnline() || !p.isValid() || p.isDead() || !p.isSneaking()) {
            cancel();
            return false;
        }

        return true;
    }

    protected abstract void executeTask();
}
