package io.github.sefiraat.slimetinker.runnables.event;

import org.bukkit.entity.Wolf;
import io.github.sefiraat.slimetinker.utils.FoliaRunnable;

public class RemoveWolf extends FoliaRunnable {

    private final Wolf wolf;

    public RemoveWolf(Wolf wolf) {
        this.wolf = wolf;
    }

    @Override
    public void run() {
        wolf.remove();
        this.cancel();
    }
}
