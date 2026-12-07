package io.github.sefiraat.slimetinker.runnables.event;

import org.bukkit.Material;
import org.bukkit.block.Block;
import io.github.sefiraat.slimetinker.utils.FoliaRunnable;

public class RemoveMagmaBlock extends FoliaRunnable {

    private final Block block;

    public RemoveMagmaBlock(Block block) {
        this.block = block;
    }

    @Override
    public void run() {
        block.setType(Material.LAVA);
    }
}
